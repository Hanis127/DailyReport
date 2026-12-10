using System.Data;
using DailyReport.Api.Contracts;
using Microsoft.Data.SqlClient;

namespace DailyReport.Api.Data;

/// <summary>Transactional note storage in the separately owned DailyReport database.</summary>
public sealed class SqlCellNoteStore(IConfiguration configuration) : ICellNoteStore
{
    private const string ConnectionStringKey = "DailyReportDb:ConnectionString";

    public async Task<IReadOnlyList<CellNote>> ListMonthAsync(int year, int month, CancellationToken cancellationToken = default)
    {
        await using var connection = await OpenConnectionAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = SelectColumns + " WHERE ReportYear = @year AND ReportMonth = @month ORDER BY ReportDate, WorkplaceKey, FieldKey, ScopeKey;";
        command.Parameters.Add("@year", SqlDbType.SmallInt).Value = year;
        command.Parameters.Add("@month", SqlDbType.TinyInt).Value = month;
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        var notes = new List<CellNote>();
        while (await reader.ReadAsync(cancellationToken)) notes.Add(ReadNote(reader));
        return notes;
    }

    public async Task<CellNote?> FindAsync(CellNoteAddress address, CancellationToken cancellationToken = default)
    {
        await using var connection = await OpenConnectionAsync(cancellationToken);
        await using var command = CreateAddressSelect(connection, null, address, false);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken) ? ReadNote(reader) : null;
    }

    public async Task<CellNoteSaveResult> SaveAsync(SaveCellNoteRequest request, string actor, CancellationToken cancellationToken = default)
    {
        var validationError = CellNoteValidator.Validate(request.Address, request.Text, request.ExpectedRevision);
        if (validationError is not null) return CellNoteSaveResult.Invalid(validationError);
        if (string.IsNullOrWhiteSpace(actor) || actor.Length > 256)
            return CellNoteSaveResult.Invalid("Authenticated actor is required and must be at most 256 characters.");

        await using var connection = await OpenConnectionAsync(cancellationToken);
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        var current = await ReadAddressForUpdateAsync(connection, transaction, request.Address, cancellationToken);

        if (request.ExpectedRevision is null && current is not null)
        {
            await transaction.RollbackAsync(cancellationToken);
            return CellNoteSaveResult.Conflict(current);
        }
        if (request.ExpectedRevision is not null && (current is null || current.Revision != request.ExpectedRevision.Value))
        {
            await transaction.RollbackAsync(cancellationToken);
            return current is null
                ? CellNoteSaveResult.Invalid("Note no longer exists. Reload the report before saving.")
                : CellNoteSaveResult.Conflict(current);
        }

        var now = DateTimeOffset.UtcNow;
        var note = new CellNote(
            current?.NoteId ?? Guid.NewGuid(), request.Address, request.Text.Trim(),
            current is null ? 1 : checked(current.Revision + 1),
            current?.CreatedBy ?? actor, current?.CreatedAtUtc ?? now, actor, now);

        if (current is null) await InsertNoteAsync(connection, transaction, note, cancellationToken);
        else await UpdateNoteAsync(connection, transaction, note, cancellationToken);
        await InsertAuditAsync(connection, transaction, current, note, actor, cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return CellNoteSaveResult.Success(note);
    }

    public async Task<CellNoteDeleteResult> DeleteAsync(CellNoteAddress address, long expectedRevision, string actor, CancellationToken cancellationToken = default)
    {
        if (address is null || address.ReportYear is < 2000 or > 2100 || address.ReportMonth is < 1 or > 12 ||
            (address.ReportDate is { } date && (date.Year != address.ReportYear || date.Month != address.ReportMonth)) ||
            (address.ReportDate is null && string.IsNullOrWhiteSpace(address.ScopeKey)) ||
            address.WorkplaceKey is { Length: > 120 } || string.IsNullOrWhiteSpace(address.FieldKey) || expectedRevision < 1)
            return new(false, null, "A valid note address and revision are required.");
        if (string.IsNullOrWhiteSpace(actor) || actor.Length > 256)
            return new(false, null, "Authenticated actor is required.");

        await using var connection = await OpenConnectionAsync(cancellationToken);
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        var current = await ReadAddressForUpdateAsync(connection, transaction, address, cancellationToken);
        if (current is null)
        {
            await transaction.RollbackAsync(cancellationToken);
            return CellNoteDeleteResult.Missing();
        }
        if (current.Revision != expectedRevision)
        {
            await transaction.RollbackAsync(cancellationToken);
            return CellNoteDeleteResult.Conflict(current);
        }
        await using (var command = connection.CreateCommand())
        {
            command.Transaction = transaction;
            command.CommandText = "DELETE dbo.CellNote WHERE NoteId = @id AND Revision = @revision;";
            command.Parameters.Add("@id", SqlDbType.UniqueIdentifier).Value = current.NoteId;
            command.Parameters.Add("@revision", SqlDbType.BigInt).Value = current.Revision;
            if (await command.ExecuteNonQueryAsync(cancellationToken) != 1)
                throw new DBConcurrencyException("Cell note changed while the delete transaction was active.");
        }
        await using (var audit = connection.CreateCommand())
        {
            audit.Transaction = transaction;
            audit.CommandText = "INSERT dbo.CellNoteAudit (NoteId, Operation, PreviousRevision, NewRevision, PreviousText, NewText, Actor, OccurredUtc) VALUES (@id, N'Deleted', @previousRevision, @newRevision, @previousText, N'', @actor, @occurredUtc);";
            audit.Parameters.Add("@id", SqlDbType.UniqueIdentifier).Value = current.NoteId;
            audit.Parameters.Add("@previousRevision", SqlDbType.BigInt).Value = current.Revision;
            audit.Parameters.Add("@newRevision", SqlDbType.BigInt).Value = current.Revision;
            audit.Parameters.Add("@previousText", SqlDbType.NVarChar, 4000).Value = current.Text;
            audit.Parameters.Add("@actor", SqlDbType.NVarChar, 256).Value = actor;
            audit.Parameters.Add("@occurredUtc", SqlDbType.DateTime2).Value = DateTime.UtcNow;
            await audit.ExecuteNonQueryAsync(cancellationToken);
        }
        await transaction.CommitAsync(cancellationToken);
        return CellNoteDeleteResult.Success();
    }

    private async Task<SqlConnection> OpenConnectionAsync(CancellationToken cancellationToken)
    {
        var connectionString = configuration[ConnectionStringKey];
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("DailyReport application database is not configured. Set DailyReportDb:ConnectionString.");
        var builder = new SqlConnectionStringBuilder(connectionString);
        if (!string.Equals(builder.InitialCatalog, "DailyReport", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("DailyReport application connection must target only the dedicated DailyReport database.");
        var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        return connection;
    }

    private const string SelectColumns = "SELECT NoteId, ReportYear, ReportMonth, ReportDate, WorkplaceKey, FieldKey, ScopeKey, NoteText, Revision, CreatedBy, CreatedUtc, UpdatedBy, UpdatedUtc FROM dbo.CellNote";

    private static SqlCommand CreateAddressSelect(SqlConnection connection, SqlTransaction? transaction, CellNoteAddress address, bool lockRows)
    {
        var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = SelectColumns + (lockRows ? " WITH (UPDLOCK, HOLDLOCK)" : "") + " WHERE ReportYear = @year AND ReportMonth = @month AND ((ReportDate = @date) OR (ReportDate IS NULL AND @date IS NULL)) AND ((WorkplaceKey = @workplace) OR (WorkplaceKey IS NULL AND @workplace IS NULL)) AND FieldKey = @field AND ((ScopeKey = @scope) OR (ScopeKey IS NULL AND @scope IS NULL));";
        AddAddressParameters(command, address);
        return command;
    }

    private static void AddAddressParameters(SqlCommand command, CellNoteAddress address)
    {
        command.Parameters.Add("@year", SqlDbType.SmallInt).Value = address.ReportYear;
        command.Parameters.Add("@month", SqlDbType.TinyInt).Value = address.ReportMonth;
        command.Parameters.Add("@date", SqlDbType.Date).Value = address.ReportDate?.ToDateTime(TimeOnly.MinValue) is { } date ? date : DBNull.Value;
        command.Parameters.Add("@workplace", SqlDbType.NVarChar, 120).Value = (object?)address.WorkplaceKey ?? DBNull.Value;
        command.Parameters.Add("@field", SqlDbType.NVarChar, 40).Value = address.FieldKey;
        command.Parameters.Add("@scope", SqlDbType.NVarChar, 120).Value = (object?)address.ScopeKey ?? DBNull.Value;
    }

    private static async Task<CellNote?> ReadAddressForUpdateAsync(SqlConnection connection, SqlTransaction transaction, CellNoteAddress address, CancellationToken cancellationToken)
    {
        await using var command = CreateAddressSelect(connection, transaction, address, true);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken) ? ReadNote(reader) : null;
    }

    private static CellNote ReadNote(SqlDataReader reader)
    {
        var date = reader.IsDBNull(3) ? (DateOnly?)null : DateOnly.FromDateTime(reader.GetDateTime(3));
        var address = new CellNoteAddress(reader.GetInt16(1), reader.GetByte(2), date,
            reader.IsDBNull(4) ? null : reader.GetString(4), reader.GetString(5),
            reader.IsDBNull(6) ? null : reader.GetString(6));
        return new CellNote(reader.GetGuid(0), address, reader.GetString(7), reader.GetInt64(8),
            reader.GetString(9), Utc(reader.GetDateTime(10)), reader.GetString(11), Utc(reader.GetDateTime(12)));
    }

    private static DateTimeOffset Utc(DateTime value) => new(DateTime.SpecifyKind(value, DateTimeKind.Utc));

    private static async Task InsertNoteAsync(SqlConnection connection, SqlTransaction transaction, CellNote note, CancellationToken cancellationToken)
    {
        await using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = "INSERT dbo.CellNote (NoteId, ReportYear, ReportMonth, ReportDate, WorkplaceKey, FieldKey, ScopeKey, NoteText, Revision, CreatedBy, CreatedUtc, UpdatedBy, UpdatedUtc) VALUES (@id, @year, @month, @date, @workplace, @field, @scope, @text, @revision, @createdBy, @createdUtc, @updatedBy, @updatedUtc);";
        AddNoteParameters(command, note);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private static async Task UpdateNoteAsync(SqlConnection connection, SqlTransaction transaction, CellNote note, CancellationToken cancellationToken)
    {
        await using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = "UPDATE dbo.CellNote SET NoteText = @text, Revision = @revision, UpdatedBy = @updatedBy, UpdatedUtc = @updatedUtc WHERE NoteId = @id AND Revision = @expectedRevision;";
        AddNoteParameters(command, note);
        command.Parameters.Add("@expectedRevision", SqlDbType.BigInt).Value = note.Revision - 1;
        if (await command.ExecuteNonQueryAsync(cancellationToken) != 1)
            throw new DBConcurrencyException("Cell note changed while the save transaction was active.");
    }

    private static void AddNoteParameters(SqlCommand command, CellNote note)
    {
        command.Parameters.Add("@id", SqlDbType.UniqueIdentifier).Value = note.NoteId;
        AddAddressParameters(command, note.Address);
        command.Parameters.Add("@text", SqlDbType.NVarChar, 4000).Value = note.Text;
        command.Parameters.Add("@revision", SqlDbType.BigInt).Value = note.Revision;
        command.Parameters.Add("@createdBy", SqlDbType.NVarChar, 256).Value = note.CreatedBy;
        command.Parameters.Add("@createdUtc", SqlDbType.DateTime2).Value = note.CreatedAtUtc.UtcDateTime;
        command.Parameters.Add("@updatedBy", SqlDbType.NVarChar, 256).Value = note.UpdatedBy;
        command.Parameters.Add("@updatedUtc", SqlDbType.DateTime2).Value = note.UpdatedAtUtc.UtcDateTime;
    }

    private static async Task InsertAuditAsync(SqlConnection connection, SqlTransaction transaction, CellNote? previous, CellNote next, string actor, CancellationToken cancellationToken)
    {
        await using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = "INSERT dbo.CellNoteAudit (NoteId, Operation, PreviousRevision, NewRevision, PreviousText, NewText, Actor, OccurredUtc) VALUES (@id, @operation, @previousRevision, @newRevision, @previousText, @newText, @actor, @occurredUtc);";
        command.Parameters.Add("@id", SqlDbType.UniqueIdentifier).Value = next.NoteId;
        command.Parameters.Add("@operation", SqlDbType.NVarChar, 12).Value = previous is null ? "Created" : "Updated";
        command.Parameters.Add("@previousRevision", SqlDbType.BigInt).Value = previous is null ? DBNull.Value : previous.Revision;
        command.Parameters.Add("@newRevision", SqlDbType.BigInt).Value = next.Revision;
        command.Parameters.Add("@previousText", SqlDbType.NVarChar, 4000).Value = (object?)previous?.Text ?? DBNull.Value;
        command.Parameters.Add("@newText", SqlDbType.NVarChar, 4000).Value = next.Text;
        command.Parameters.Add("@actor", SqlDbType.NVarChar, 256).Value = actor;
        command.Parameters.Add("@occurredUtc", SqlDbType.DateTime2).Value = next.UpdatedAtUtc.UtcDateTime;
        await command.ExecuteNonQueryAsync(cancellationToken);
    }
}
