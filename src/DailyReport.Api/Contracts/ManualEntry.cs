namespace DailyReport.Api.Contracts;

/// <summary>
/// App-owned manual input for one date and workplace. This is not an ACTIN
/// entity and must only be persisted in the DailyReport application database.
/// Values correspond to the editable columns on the Excel Ruční_zadání sheet.
/// </summary>
public sealed record ManualEntry
{
    public required DateOnly ReportDate { get; init; }
    public required string Workplace { get; init; }
    public decimal? TargetOkPieces { get; init; }
    public decimal? ShiftCount { get; init; }
    public decimal? ProducedPieces { get; init; }
    public decimal? Rejects { get; init; }
    public decimal? Badmark { get; init; }

    /// <summary>Monotonically increasing version for optimistic concurrency.</summary>
    public long Revision { get; init; }

    public required string CreatedBy { get; init; }
    public required DateTimeOffset CreatedAtUtc { get; init; }
    public required string UpdatedBy { get; init; }
    public required DateTimeOffset UpdatedAtUtc { get; init; }
}
