using System.Data;
using System.Text.Json;
using DailyReport.Api.Contracts;
using Microsoft.Data.SqlClient;

namespace DailyReport.Api.Data;

/// <summary>
/// Transactional persistence for DailyReport-owned manual inputs.
/// The connection string must target the dedicated DailyReport database,
/// never the MES/ACTIN source.
/// </summary>
public sealed class SqlManualEntryStore(IConfiguration configuration) : IManualEntryStore
{
    private const string ConnectionStringKey = "DailyReportDb:ConnectionString";

    public async Task<ManualEntry?> FindAsync(
        DateOnly reportDate,
        string workplace,
        CancellationToken cancellationToken = default)
    {
        await using var connection = await OpenConnectionAsync(cancellationToken);
        await using var command = CreateEntrySelect(connection, null, reportDate, workplace);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken)
            ? ReadEntry(reader)
            : null;
    }

    public async Task<IReadOnlyList<ManualEntry>> ListMonthAsync(
        int year,
        int month,
        CancellationToken cancellationToken = default)
    {
        if (year is < 2000 or > 2100 || month is < 1 or > 12)
            throw new ArgumentOutOfRangeException(nameof(month), "Invalid report period.");

        await using var connection = await OpenConnectionAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT ReportDate, Workplace, TargetOkPieces, ShiftCount, ProducedPieces,
                   Rejects, Badmark, Revision, CreatedBy, CreatedUtc, UpdatedBy, UpdatedUtc
            FROM dbo.ManualEntry
            WHERE ReportDate >= @startDate AND ReportDate < @endDate
            ORDER BY ReportDate, Workplace;
            """;
        command.Parameters.Add("@startDate", SqlDbType.Date).Value = new DateTime(year, month, 1);
        command.Parameters.Add("@endDate", SqlDbType.Date).Value = new DateTime(year, month, 1).AddMonths(1);

        var entries = new List<ManualEntry>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
            entries.Add(ReadEntry(reader));
        return entries;
    }

    public async Task<ManualEntrySaveResult> SaveAsync(
        DateOnly reportDate,
        string workplace,
        SaveManualEntryRequest request,
        string actor,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(actor) || actor.Length > 256)
            return ManualEntrySaveResult.Invalid("Authenticated actor is required and must be at most 256 characters.");

        await using var connection = await OpenConnectionAsync(cancellationToken);
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(
            IsolationLevel.Serializable, cancellationToken);

        var current = await ReadEntryForUpdateAsync(
            connection, transaction, reportDate, workplace, cancellationToken);

        if (request.ExpectedRevision is null)
        {
            if (current is not null)
            {
                await transaction.RollbackAsync(cancellationToken);
                return ManualEntrySaveResult.Conflict(current);
            }
        }
        else if (current is null || current.Revision != request.ExpectedRevision.Value)
        {
            await transaction.RollbackAsync(cancellationToken);
            return current is null
                ? ManualEntrySaveResult.Invalid("Entry no longer exists. Reload the report before saving.")
                : ManualEntrySaveResult.Conflict(current);
        }

        var now = DateTimeOffset.UtcNow;
        var revision = current is null ? 1 : checked(current.Revision + 1);
        var entry = new ManualEntry
        {
            ReportDate = reportDate,
            Workplace = workplace,
            TargetOkPieces = request.TargetOkPieces,
            ShiftCount = request.ShiftCount,
            ProducedPieces = request.ProducedPieces,
            Rejects = request.Rejects,
            Badmark = request.Badmark,
            Revision = revision,
            CreatedBy = current?.CreatedBy ?? actor,
            CreatedAtUtc = current?.CreatedAtUtc ?? now,
            UpdatedBy = actor,
            UpdatedAtUtc = now
        };

        if (current is null)
            await InsertEntryAsync(connection, transaction, entry, cancellationToken);
        else
            await UpdateEntryAsync(connection, transaction, entry, cancellationToken);

        await InsertAuditAsync(connection, transaction, current, entry, actor, cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return ManualEntrySaveResult.Success(entry);
    }

    private async Task<SqlConnection> OpenConnectionAsync(CancellationToken cancellationToken)
    {
        var connectionString = configuration[ConnectionStringKey];
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException(
                "DailyReport application database is not configured. Set DailyReportDb:ConnectionString.");

        var builder = new SqlConnectionStringBuilder(connectionString);
        if (!string.Equals(builder.InitialCatalog, "DailyReport", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException(
                "DailyReport application connection must target only the dedicated DailyReport database.");

        var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        return connection;
    }

    private static SqlCommand CreateEntrySelect(
        SqlConnection connection,
        SqlTransaction? transaction,
        DateOnly reportDate,
        string workplace)
    {
        var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = """
            SELECT ReportDate, Workplace, TargetOkPieces, ShiftCount, ProducedPieces,
                   Rejects, Badmark, Revision, CreatedBy, CreatedUtc, UpdatedBy, UpdatedUtc
            FROM dbo.ManualEntry
            WHERE ReportDate = @reportDate AND Workplace = @workplace;
            """;
        command.Parameters.Add("@reportDate", SqlDbType.Date).Value = reportDate.ToDateTime(TimeOnly.MinValue);
        command.Parameters.Add("@workplace", SqlDbType.NVarChar, 120).Value = workplace;
        return command;
    }

    private static async Task<ManualEntry?> ReadEntryForUpdateAsync(
        SqlConnection connection,
        SqlTransaction transaction,
        DateOnly reportDate,
        string workplace,
        CancellationToken cancellationToken)
    {
        await using var command = CreateEntrySelect(connection, transaction, reportDate, workplace);
        command.CommandText = command.CommandText.Replace(
            "FROM dbo.ManualEntry", "FROM dbo.ManualEntry WITH (UPDLOCK, HOLDLOCK)",
            StringComparison.Ordinal);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken) ? ReadEntry(reader) : null;
    }

    private static ManualEntry ReadEntry(SqlDataReader reader) => new()
    {
        ReportDate = DateOnly.FromDateTime(reader.GetDateTime(0)),
        Workplace = reader.GetString(1),
        TargetOkPieces = ReadNullableDecimal(reader, 2),
        ShiftCount = ReadNullableDecimal(reader, 3),
        ProducedPieces = ReadNullableDecimal(reader, 4),
        Rejects = ReadNullableDecimal(reader, 5),
        Badmark = ReadNullableDecimal(reader, 6),
        Revision = reader.GetInt64(7),
        CreatedBy = reader.GetString(8),
        CreatedAtUtc = new DateTimeOffset(DateTime.SpecifyKind(reader.GetDateTime(9), DateTimeKind.Utc)),
        UpdatedBy = reader.GetString(10),
        UpdatedAtUtc = new DateTimeOffset(DateTime.SpecifyKind(reader.GetDateTime(11), DateTimeKind.Utc))
    };

    private static decimal? ReadNullableDecimal(SqlDataReader reader, int ordinal) =>
        reader.IsDBNull(ordinal) ? null : reader.GetDecimal(ordinal);

    private static async Task InsertEntryAsync(
        SqlConnection connection, SqlTransaction transaction, ManualEntry entry,
        CancellationToken cancellationToken)
    {
        await using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = """
            INSERT dbo.ManualEntry
                (ReportDate, Workplace, TargetOkPieces, ShiftCount, ProducedPieces, Rejects, Badmark,
                 Revision, CreatedBy, CreatedUtc, UpdatedBy, UpdatedUtc)
            VALUES
                (@date, @workplace, @target, @shifts, @produced, @rejects, @badmark,
                 @revision, @createdBy, @createdUtc, @updatedBy, @updatedUtc);
            """;
        AddEntryParameters(command, entry);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private static async Task UpdateEntryAsync(
        SqlConnection connection, SqlTransaction transaction, ManualEntry entry,
        CancellationToken cancellationToken)
    {
        await using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = """
            UPDATE dbo.ManualEntry
            SET TargetOkPieces = @target, ShiftCount = @shifts, ProducedPieces = @produced,
                Rejects = @rejects, Badmark = @badmark, Revision = @revision,
                UpdatedBy = @updatedBy, UpdatedUtc = @updatedUtc
            WHERE ReportDate = @date AND Workplace = @workplace;
            """;
        AddEntryParameters(command, entry);
        if (await command.ExecuteNonQueryAsync(cancellationToken) != 1)
            throw new DBConcurrencyException("Manual entry changed while the save transaction was active.");
    }

    private static void AddEntryParameters(SqlCommand command, ManualEntry entry)
    {
        command.Parameters.Add("@date", SqlDbType.Date).Value = entry.ReportDate.ToDateTime(TimeOnly.MinValue);
        command.Parameters.Add("@workplace", SqlDbType.NVarChar, 120).Value = entry.Workplace;
        AddDecimal(command, "@target", entry.TargetOkPieces, 18, 3);
        AddDecimal(command, "@shifts", entry.ShiftCount, 9, 3);
        AddDecimal(command, "@produced", entry.ProducedPieces, 18, 3);
        AddDecimal(command, "@rejects", entry.Rejects, 18, 3);
        AddDecimal(command, "@badmark", entry.Badmark, 18, 3);
        command.Parameters.Add("@revision", SqlDbType.BigInt).Value = entry.Revision;
        command.Parameters.Add("@createdBy", SqlDbType.NVarChar, 256).Value = entry.CreatedBy;
        command.Parameters.Add("@createdUtc", SqlDbType.DateTime2).Value = entry.CreatedAtUtc.UtcDateTime;
        command.Parameters.Add("@updatedBy", SqlDbType.NVarChar, 256).Value = entry.UpdatedBy;
        command.Parameters.Add("@updatedUtc", SqlDbType.DateTime2).Value = entry.UpdatedAtUtc.UtcDateTime;
    }

    private static void AddDecimal(SqlCommand command, string name, decimal? value, byte precision, byte scale)
    {
        var parameter = command.Parameters.Add(name, SqlDbType.Decimal);
        parameter.Precision = precision;
        parameter.Scale = scale;
        parameter.Value = value is null ? DBNull.Value : value.Value;
    }

    private static async Task InsertAuditAsync(
        SqlConnection connection, SqlTransaction transaction, ManualEntry? previous,
        ManualEntry next, string actor, CancellationToken cancellationToken)
    {
        var oldValues = previous is null ? null : new
        {
            previous.TargetOkPieces, previous.ShiftCount, previous.ProducedPieces,
            previous.Rejects, previous.Badmark
        };
        var newValues = new
        {
            next.TargetOkPieces, next.ShiftCount, next.ProducedPieces,
            next.Rejects, next.Badmark
        };

        await using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = """
            INSERT dbo.ManualEntryAudit
                (ReportDate, Workplace, Operation, PreviousRevision, NewRevision,
                 PreviousTargetOkPieces, NewTargetOkPieces, PreviousShiftCount, NewShiftCount,
                 PreviousProducedPieces, NewProducedPieces, PreviousRejects, NewRejects,
                 PreviousBadmark, NewBadmark, Actor, OccurredUtc)
            VALUES
                (@date, @workplace, @operation, @previousRevision, @newRevision,
                 @oldTarget, @newTarget, @oldShifts, @newShifts,
                 @oldProduced, @newProduced, @oldRejects, @newRejects,
                 @oldBadmark, @newBadmark, @actor, @occurredUtc);
            """;
        command.Parameters.Add("@date", SqlDbType.Date).Value = next.ReportDate.ToDateTime(TimeOnly.MinValue);
        command.Parameters.Add("@workplace", SqlDbType.NVarChar, 120).Value = next.Workplace;
        command.Parameters.Add("@operation", SqlDbType.NVarChar, 12).Value = previous is null ? "Created" : "Updated";
        command.Parameters.Add("@previousRevision", SqlDbType.BigInt).Value = previous is null ? DBNull.Value : previous.Revision;
        command.Parameters.Add("@newRevision", SqlDbType.BigInt).Value = next.Revision;
        AddDecimal(command, "@oldTarget", previous?.TargetOkPieces, 18, 3);
        AddDecimal(command, "@newTarget", next.TargetOkPieces, 18, 3);
        AddDecimal(command, "@oldShifts", previous?.ShiftCount, 9, 3);
        AddDecimal(command, "@newShifts", next.ShiftCount, 9, 3);
        AddDecimal(command, "@oldProduced", previous?.ProducedPieces, 18, 3);
        AddDecimal(command, "@newProduced", next.ProducedPieces, 18, 3);
        AddDecimal(command, "@oldRejects", previous?.Rejects, 18, 3);
        AddDecimal(command, "@newRejects", next.Rejects, 18, 3);
        AddDecimal(command, "@oldBadmark", previous?.Badmark, 18, 3);
        AddDecimal(command, "@newBadmark", next.Badmark, 18, 3);
        command.Parameters.Add("@actor", SqlDbType.NVarChar, 256).Value = actor;
        command.Parameters.Add("@occurredUtc", SqlDbType.DateTime2).Value = next.UpdatedAtUtc.UtcDateTime;
        await command.ExecuteNonQueryAsync(cancellationToken);
    }
}
