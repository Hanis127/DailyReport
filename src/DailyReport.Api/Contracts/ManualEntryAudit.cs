namespace DailyReport.Api.Contracts;

/// <summary>
/// Immutable audit snapshot of a successful manual-entry change.
/// Store these in the app database in the same transaction as the entry update.
/// Never store or route this record to the production ACTIN database.
/// </summary>
public sealed record ManualEntryAudit
{
    public long AuditId { get; init; }
    public required DateOnly ReportDate { get; init; }
    public required string Workplace { get; init; }
    public required string Action { get; init; }
    public long? PreviousRevision { get; init; }
    public required long NewRevision { get; init; }
    public required string ChangedBy { get; init; }
    public required DateTimeOffset ChangedAtUtc { get; init; }
    public required string ChangedFieldsJson { get; init; }
}
