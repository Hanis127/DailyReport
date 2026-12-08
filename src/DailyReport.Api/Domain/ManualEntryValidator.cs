using DailyReport.Api.Contracts;

namespace DailyReport.Api.Domain;

/// <summary>
/// Validates Excel-derived manual input rules before persistence.
/// Intentionally independent from SQL and HTTP so it can be unit tested.
/// </summary>
public static class ManualEntryValidator
{
    public static IReadOnlyDictionary<string, string[]> Validate(
        DateOnly reportDate,
        string? workplace,
        SaveManualEntryRequest request)
    {
        var errors = new Dictionary<string, string[]>();

        if (reportDate.Year is < 2000 or > 2100)
            errors["reportDate"] = ["Date must be between years 2000 and 2100."];

        if (string.IsNullOrWhiteSpace(workplace))
            errors["workplace"] = ["Workplace is required."];
        else if (workplace.Length > 120)
            errors["workplace"] = ["Workplace must be at most 120 characters."];

        ValidateNonNegative(request.TargetOkPieces, "targetOkPieces", errors);
        ValidateNonNegative(request.ShiftCount, "shiftCount", errors);
        ValidateNonNegative(request.ProducedPieces, "producedPieces", errors);
        ValidateNonNegative(request.Rejects, "rejects", errors);
        ValidateNonNegative(request.Badmark, "badmark", errors);

        if (request.ShiftCount is > 31)
            errors["shiftCount"] = ["Shift count cannot exceed 31 for one day."];

        if (request.ExpectedRevision is < 0)
            errors["expectedRevision"] = ["Expected revision cannot be negative."];

        return errors;
    }

    private static void ValidateNonNegative(
        decimal? value,
        string field,
        IDictionary<string, string[]> errors)
    {
        if (value is < 0)
            errors[field] = ["Value cannot be negative."];
    }
}
