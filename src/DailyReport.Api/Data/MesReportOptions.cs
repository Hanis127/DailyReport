namespace DailyReport.Api.Data;

/// <summary>
/// Configuration for the ACTIN reporting connection.
/// ConnectionString must be supplied by deployment secret configuration,
/// never committed to source control or exposed to the browser.
/// </summary>
public sealed class MesReportOptions
{
    public const string SectionName = "MesReport";

    public string ConnectionString { get; init; } = string.Empty;
    public string ProcedureName { get; init; } = "dbo.DailyOeeReport";
    public int CommandTimeoutSeconds { get; init; } = 60;

    public bool IsValid(out string error)
    {
        if (string.IsNullOrWhiteSpace(ConnectionString))
        {
            error = "MES connection string is not configured.";
            return false;
        }

        // Restrict procedure selection to the known, approved reporting proc.
        if (!string.Equals(ProcedureName, "dbo.DailyOeeReport", StringComparison.Ordinal))
        {
            error = "Only dbo.DailyOeeReport is permitted as the MES data source.";
            return false;
        }

        if (CommandTimeoutSeconds is < 1 or > 300)
        {
            error = "Command timeout must be between 1 and 300 seconds.";
            return false;
        }

        error = string.Empty;
        return true;
    }
}
