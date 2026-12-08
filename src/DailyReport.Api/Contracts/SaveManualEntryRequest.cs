namespace DailyReport.Api.Contracts;

/// <summary>Editable fields submitted by the browser; identity is supplied by server auth.</summary>
public sealed record SaveManualEntryRequest
{
    public decimal? TargetOkPieces { get; init; }
    public decimal? ShiftCount { get; init; }
    public decimal? ProducedPieces { get; init; }
    public decimal? Rejects { get; init; }
    public decimal? Badmark { get; init; }

    /// <summary>Revision last read by the client; null means create-only.</summary>
    public long? ExpectedRevision { get; init; }
}
