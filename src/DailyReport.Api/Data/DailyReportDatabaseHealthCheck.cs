using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace DailyReport.Api.Data;

/// <summary>
/// Verifies the configured application database connection without exposing
/// credentials or permitting access to any database other than DailyReport.
/// </summary>
public sealed class DailyReportDatabaseHealthCheck(IConfiguration configuration) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        var connectionString = configuration["DailyReportDb:ConnectionString"];
        if (string.IsNullOrWhiteSpace(connectionString))
            return HealthCheckResult.Unhealthy("Application database connection is not configured.");

        try
        {
            var builder = new SqlConnectionStringBuilder(connectionString);
            if (!string.Equals(builder.InitialCatalog, "DailyReport", StringComparison.OrdinalIgnoreCase))
                return HealthCheckResult.Unhealthy("Application database must be DailyReport.");

            await using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync(cancellationToken);
            await using var command = connection.CreateCommand();
            command.CommandType = CommandType.Text;
            command.CommandText = """
                SELECT CASE
                    WHEN DB_NAME() = N'DailyReport'
                     AND OBJECT_ID(N'dbo.ManualEntry', N'U') IS NOT NULL
                     AND OBJECT_ID(N'dbo.ManualEntryAudit', N'U') IS NOT NULL
                     AND OBJECT_ID(N'dbo.CellNote', N'U') IS NOT NULL
                     AND OBJECT_ID(N'dbo.CellNoteAudit', N'U') IS NOT NULL
                    THEN 1 ELSE 0 END;
                """;
            var schemaReady = Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken));
            return schemaReady == 1
                ? HealthCheckResult.Healthy("DailyReport database connection and required tables are available.")
                : HealthCheckResult.Unhealthy("DailyReport database is reachable, but required application tables are missing.");
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch
        {
            // Do not return connection details, SQL errors, or secrets from a health endpoint.
            return HealthCheckResult.Unhealthy("DailyReport database connection failed.");
        }
    }
}
