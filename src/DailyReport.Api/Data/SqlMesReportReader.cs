using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using DailyReport.Api.Contracts;

namespace DailyReport.Api.Data;

/// <summary>
/// Executes only the approved report stored procedure against ACTIN.
/// This class deliberately exposes no SQL text or write methods.
/// The deployment SQL identity must independently be granted EXECUTE on
/// dbo.DailyOeeReport and no production data modification permissions.
/// </summary>
public sealed class SqlMesReportReader(IOptions<MesReportOptions> options) : IMesReportReader
{
    private readonly MesReportOptions _options = options.Value;

    public async Task<IReadOnlyList<MesDailyReportRow>> ReadMonthAsync(
        int year,
        int month,
        CancellationToken cancellationToken = default)
    {
        if (year is < 2000 or > 2100 || month is < 1 or > 12)
            throw new ArgumentOutOfRangeException(nameof(month), "Invalid report period.");

        if (!_options.IsValid(out var configurationError))
            throw new InvalidOperationException(configurationError);

        var start = new DateTime(year, month, 1);
        var end = start.AddMonths(1).AddDays(-1);

        await using var connection = new SqlConnection(_options.ConnectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand(_options.ProcedureName, connection)
        {
            CommandType = CommandType.StoredProcedure,
            CommandTimeout = _options.CommandTimeoutSeconds
        };
        command.Parameters.Add("@calendar_start", SqlDbType.Date).Value = start.Date;
        command.Parameters.Add("@calendar_end", SqlDbType.Date).Value = end.Date;

        var rows = new List<MesDailyReportRow>();
        await using var reader = await command.ExecuteReaderAsync(
            CommandBehavior.SequentialAccess, cancellationToken);

        var columns = Enumerable.Range(0, reader.FieldCount)
            .ToDictionary(reader.GetName, index => index, StringComparer.OrdinalIgnoreCase);

        int Required(string name) => columns.TryGetValue(name, out var index)
            ? index
            : throw new InvalidOperationException(
                $"Approved MES procedure result is missing expected column '{name}'.");

        var planDate = Required("PLAN_DATE");
        var unitName = Required("UNIT_NAME");
        var shiftsTarget = Required("SHIFTS_TARGET");
        var shiftsCount = Required("SHIFTS_COUNT");
        var partmasters = Required("Partmasters");
        var totalOutput = Required("TOTAL_OUTPUT");
        var totalRejected = Required("TOTAL_REJECTED");
        var totalBadmark = Required("TOTAL_BADMARK");
        var grossA = Required("GROSS_A");
        var netA = Required("NET_A");
        var r = Required("R");
        var q = Required("Q");
        var grossOee = Required("GROSS_OEE");
        var netOee = Required("NET_OEE");

        while (await reader.ReadAsync(cancellationToken))
        {
            rows.Add(new MesDailyReportRow
            {
                PlanDate = ReadDate(reader, planDate),
                UnitName = reader.GetString(unitName),
                ShiftsTarget = ReadDecimal(reader, shiftsTarget),
                ShiftsCount = ReadDecimal(reader, shiftsCount),
                Partmasters = ReadString(reader, partmasters),
                TotalOutput = ReadDecimal(reader, totalOutput),
                TotalRejected = ReadDecimal(reader, totalRejected),
                TotalBadmark = ReadDecimal(reader, totalBadmark),
                GrossA = ReadDecimal(reader, grossA),
                NetA = ReadDecimal(reader, netA),
                R = ReadDecimal(reader, r),
                Q = ReadDecimal(reader, q),
                GrossOee = ReadDecimal(reader, grossOee),
                NetOee = ReadDecimal(reader, netOee)
            });
        }

        return rows;
    }

    private static DateOnly ReadDate(SqlDataReader reader, int ordinal)
    {
        if (reader.IsDBNull(ordinal))
            throw new InvalidOperationException("MES report returned a null PLAN_DATE.");

        return reader.GetValue(ordinal) switch
        {
            DateTime value => DateOnly.FromDateTime(value),
            DateOnly value => value,
            _ => DateOnly.Parse(reader.GetValue(ordinal).ToString()!)
        };
    }

    private static decimal? ReadDecimal(SqlDataReader reader, int ordinal) =>
        reader.IsDBNull(ordinal) ? null : Convert.ToDecimal(reader.GetValue(ordinal));

    private static string? ReadString(SqlDataReader reader, int ordinal) =>
        reader.IsDBNull(ordinal) ? null : reader.GetString(ordinal);
}
