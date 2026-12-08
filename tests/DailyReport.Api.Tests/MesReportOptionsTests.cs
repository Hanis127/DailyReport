using DailyReport.Api.Data;

namespace DailyReport.Api.Tests;

public sealed class MesReportOptionsTests
{
    private static MesReportOptions ValidOptions() => new()
    {
        ConnectionString = "Server=localhost;Database=ACTIN;Integrated Security=true;TrustServerCertificate=true",
        ProcedureName = "dbo.DailyOeeReport",
        CommandTimeoutSeconds = 60
    };

    [Fact]
    public void ApprovedProcedureAndTimeoutAreAccepted()
    {
        Assert.True(ValidOptions().IsValid(out var error));
        Assert.Equal(string.Empty, error);
    }

    [Fact]
    public void MissingConnectionStringIsRejected()
    {
        var options = new MesReportOptions { ProcedureName = "dbo.DailyOeeReport", CommandTimeoutSeconds = 60 };

        Assert.False(options.IsValid(out var error));
        Assert.Contains("not configured", error);
    }

    [Theory]
    [InlineData("dbo.OtherProcedure")]
    [InlineData("dbo.DailyOeeReport; DELETE FROM dbo.Example")]
    [InlineData("DailyOeeReport")]
    public void AnyProcedureOtherThanExactAllowlistedNameIsRejected(string procedure)
    {
        var options = new MesReportOptions { ConnectionString = "Server=localhost;Database=ACTIN;Integrated Security=true;TrustServerCertificate=true", ProcedureName = procedure, CommandTimeoutSeconds = 60 };

        Assert.False(options.IsValid(out var error));
        Assert.Contains("Only dbo.DailyOeeReport", error);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(301)]
    public void TimeoutOutsideConfiguredBoundsIsRejected(int timeout)
    {
        var options = new MesReportOptions { ConnectionString = "Server=localhost;Database=ACTIN;Integrated Security=true;TrustServerCertificate=true", ProcedureName = "dbo.DailyOeeReport", CommandTimeoutSeconds = timeout };

        Assert.False(options.IsValid(out var error));
        Assert.Contains("between 1 and 300", error);
    }
}
