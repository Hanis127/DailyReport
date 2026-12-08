namespace DailyReport.Api.Contracts;

/// <summary>
/// App-owned manual report entry corresponding to the legacy
/// Ruční_zadání sheet. This record must never be persisted to ACTIN.
/// </summary>
public sealed record ManualEntryRecord
{
    public required Guid Id { get; init; }
    public required DateOnly ReportDate { get; init; }
    public required string Workplace { get; init; }
    public decimal? TargetOkPieces { get; init; }
    public decimal? ShiftCount { get; init; }
    public decimal? ProducedPieces { get; init; }
    public decimal? Rejects { get; init; }
    public decimal? Badmark { get; init; }
    public required string CreatedBy { get; init; }
    public required DateTimeOffset CreatedAt { get; init; }
    public required string UpdatedBy { get; init; }
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>Optimistic concurrency token; incremented on every accepted update.</summary>
    public required long Revision { get; init; }
}
