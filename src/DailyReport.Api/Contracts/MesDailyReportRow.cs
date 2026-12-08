namespace DailyReport.Api.Contracts;

/// <summary>
/// Read-only projection of one row returned by ACTIN.dbo.DailyOeeReport.
/// Names are normalized for the web API; the SQL adapter will map source
/// column names explicitly after validating the procedure metadata.
/// </summary>
public sealed record MesDailyReportRow
{
    public required DateOnly PlanDate { get; init; }
    public required string UnitName { get; init; }
    public decimal? ShiftsTarget { get; init; }
    public decimal? ShiftsCount { get; init; }
    public decimal? Partmasters { get; init; }
    public decimal? TotalOutput { get; init; }
    public decimal? TotalRejected { get; init; }
    public decimal? TotalBadmark { get; init; }
    public decimal? GrossA { get; init; }
    public decimal? NetA { get; init; }
    public decimal? R { get; init; }
    public decimal? Q { get; init; }
    public decimal? GrossOee { get; init; }
    public decimal? NetOee { get; init; }
}
