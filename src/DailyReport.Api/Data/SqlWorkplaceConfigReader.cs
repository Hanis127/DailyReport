using System.Data;
using Microsoft.Data.SqlClient;
using DailyReport.Api.Contracts;

namespace DailyReport.Api.Data;

/// <summary>
/// Reads time-valid Workplace visibility, division, and ordering from the app-owned
/// DailyReport database. This adapter has no MES connection and no write operations.
/// </summary>
public sealed class SqlWorkplaceConfigReader(IConfiguration configuration) : IWorkplaceConfigReader
{
    private const string ConnectionStringKey = "DailyReportDb:ConnectionString";

    public async Task<IReadOnlyList<WorkplaceConfigEntry>> ReadMonthAsync(
        int year, int month, CancellationToken cancellationToken = default)
    {
        if (year is < 2000 or > 2100 || month is < 1 or > 12)
            throw new ArgumentOutOfRangeException(nameof(month), "Invalid report period.");

        var connectionString = configuration[ConnectionStringKey];
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException($"Missing configuration '{ConnectionStringKey}'.");

        var builder = new SqlConnectionStringBuilder(connectionString);
        if (!string.Equals(builder.InitialCatalog, "DailyReport", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Workplace configuration must use the dedicated DailyReport database.");

        var reportDate = new DateTime(year, month, 1);
        await using var connection = new SqlConnection(builder.ConnectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT c.WorkplaceName, h.DivisionName, h.DivisionOrder, h.WorkplaceOrder
            FROM dbo.WorkplaceConfig AS c
            INNER JOIN dbo.WorkplaceDivisionHistory AS h
                ON h.WorkplaceId = c.WorkplaceId
            WHERE c.IsEnabled = 1
              AND c.VisibleFrom <= @reportDate
              AND (c.VisibleTo IS NULL OR c.VisibleTo >= @reportDate)
              AND h.ValidFrom <= @reportDate
              AND (h.ValidTo IS NULL OR h.ValidTo >= @reportDate)
            ORDER BY h.DivisionOrder, h.WorkplaceOrder, c.WorkplaceName;
            """;
        command.Parameters.Add("@reportDate", SqlDbType.Date).Value = reportDate;

        var entries = new List<WorkplaceConfigEntry>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            entries.Add(new WorkplaceConfigEntry
            {
                WorkplaceName = reader.GetString(0),
                DivisionName = reader.IsDBNull(1) ? null : reader.GetString(1),
                DivisionOrder = reader.GetInt32(2),
                WorkplaceOrder = reader.GetInt32(3)
            });
        }

        return entries;
    }
}
