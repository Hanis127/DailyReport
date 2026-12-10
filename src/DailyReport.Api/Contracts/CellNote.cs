namespace DailyReport.Api.Contracts;

/// <summary>Stable semantic address for a report cell; never a visual row/column index.</summary>
public sealed record CellNoteAddress(
    int ReportYear,
    int ReportMonth,
    DateOnly? ReportDate,
    string? WorkplaceKey,
    string FieldKey,
    string? ScopeKey = null);

/// <summary>Persisted note stored exclusively in the DailyReport application database.</summary>
public sealed record CellNote(
    Guid NoteId,
    CellNoteAddress Address,
    string Text,
    long Revision,
    string CreatedBy,
    DateTimeOffset CreatedAtUtc,
    string UpdatedBy,
    DateTimeOffset UpdatedAtUtc);

public sealed record SaveCellNoteRequest(
    CellNoteAddress Address,
    string Text,
    long? ExpectedRevision);

public sealed record DeleteCellNoteRequest(CellNoteAddress Address, long ExpectedRevision);

public sealed record CellNoteAudit(
    long AuditId,
    Guid NoteId,
    string Operation,
    long? PreviousRevision,
    long NewRevision,
    string? PreviousText,
    string NewText,
    string Actor,
    DateTimeOffset OccurredAtUtc);

public static class CellNoteValidator
{
    public const int MaximumTextLength = 4000;

    private static readonly HashSet<string> SupportedFields = new(StringComparer.Ordinal)
    {
        "targetOutput", "shifts", "partmasters", "mesOutput", "difference",
        "scrap", "scrapPercent", "badmark", "grossOee", "netOee",
        "grossA", "netA", "grossQ", "netQ", "grossR", "netR", "yield"
    };

    public static string? Validate(CellNoteAddress? address, string? text, long? expectedRevision)
    {
        if (address is null) return "Cell address is required.";
        if (address.ReportYear is < 2000 or > 2100 || address.ReportMonth is < 1 or > 12)
            return "Report year or month is outside the supported range.";
        if (address.ReportDate is { } date && (date.Year != address.ReportYear || date.Month != address.ReportMonth))
            return "Cell date must belong to the selected report month.";
        if (address.ReportDate is null && string.IsNullOrWhiteSpace(address.ScopeKey))
            return "A summary cell requires a scope key.";
        if (address.WorkplaceKey is { Length: > 120 }) return "Workplace key is too long.";
        if (address.FieldKey is null || !SupportedFields.Contains(address.FieldKey))
            return "Unsupported report field.";
        if (text is null || string.IsNullOrWhiteSpace(text)) return "Note text is required.";
        if (text.Length > MaximumTextLength) return $"Note text must be at most {MaximumTextLength} characters.";
        if (expectedRevision is < 1) return "Expected revision must be positive.";
        return null;
    }
}
