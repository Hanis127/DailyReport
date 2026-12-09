using DailyReport.Api.Contracts;

namespace DailyReport.Api.Tests;

public sealed class CellNoteValidatorTests
{
    private static CellNoteAddress DailyAddress() => new(2026, 3, new DateOnly(2026, 3, 5), "Slitter", "mesOutput");

    [Fact]
    public void ValidDailyCellNoteIsAccepted()
    {
        Assert.Null(CellNoteValidator.Validate(DailyAddress(), "Check this production dip.", null));
    }

    [Fact]
    public void DateMustBelongToSelectedMonth()
    {
        var address = DailyAddress() with { ReportDate = new DateOnly(2026, 2, 28) };
        Assert.Contains("selected report month", CellNoteValidator.Validate(address, "Note", null));
    }

    [Fact]
    public void SummaryCellRequiresScopeKey()
    {
        var address = DailyAddress() with { ReportDate = null, ScopeKey = null };
        Assert.Contains("scope key", CellNoteValidator.Validate(address, "Note", null));
    }

    [Fact]
    public void UnsupportedFieldIsRejected()
    {
        var address = DailyAddress() with { FieldKey = "arbitrarySqlOrUnknownField" };
        Assert.Contains("Unsupported report field", CellNoteValidator.Validate(address, "Note", null));
    }

    [Fact]
    public void BlankAndOversizedNotesAreRejected()
    {
        Assert.Contains("required", CellNoteValidator.Validate(DailyAddress(), "  ", null));
        Assert.Contains("4000 characters", CellNoteValidator.Validate(DailyAddress(), new string('x', 4001), null));
    }

    [Fact]
    public void NonPositiveExpectedRevisionIsRejected()
    {
        Assert.Contains("positive", CellNoteValidator.Validate(DailyAddress(), "Note", 0));
    }
}
