using DailyReport.Api.Contracts;
using DailyReport.Api.Domain;

namespace DailyReport.Api.Tests;

public sealed class ManualEntryValidatorTests
{
    [Fact]
    public void EmptyOptionalValuesAndValidKeyAreAccepted()
    {
        var errors = ManualEntryValidator.Validate(
            new DateOnly(2026, 3, 1),
            "Slitter",
            new SaveManualEntryRequest());

        Assert.Empty(errors);
    }

    [Fact]
    public void NegativeProductionValuesAreRejected()
    {
        var errors = ManualEntryValidator.Validate(
            new DateOnly(2026, 3, 1),
            "Slitter",
            new SaveManualEntryRequest { ProducedPieces = -1, Rejects = -2 });

        Assert.Contains("producedPieces", errors.Keys);
        Assert.Contains("rejects", errors.Keys);
    }

    [Fact]
    public void EmptyOrOversizedWorkplaceIsRejected()
    {
        var empty = ManualEntryValidator.Validate(
            new DateOnly(2026, 3, 1), " ", new SaveManualEntryRequest());
        var oversized = ManualEntryValidator.Validate(
            new DateOnly(2026, 3, 1), new string('x', 121), new SaveManualEntryRequest());

        Assert.Contains("workplace", empty.Keys);
        Assert.Contains("workplace", oversized.Keys);
    }

    [Fact]
    public void ExcessiveShiftCountAndNegativeRevisionAreRejected()
    {
        var errors = ManualEntryValidator.Validate(
            new DateOnly(2026, 3, 1),
            "Slitter",
            new SaveManualEntryRequest { ShiftCount = 32, ExpectedRevision = -1 });

        Assert.Contains("shiftCount", errors.Keys);
        Assert.Contains("expectedRevision", errors.Keys);
    }
}
