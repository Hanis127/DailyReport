namespace DailyReport.Api.Contracts;

public sealed record WorkplaceConfigEntry
{
    public required string WorkplaceName { get; init; }
    public string? DivisionName { get; init; }
    public required int DivisionOrder { get; init; }
    public required int WorkplaceOrder { get; init; }
}
