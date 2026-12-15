using DailyReport.Api.Contracts;

namespace DailyReport.Api.Data;

/// <summary>Reads report layout only from the DailyReport application database.</summary>
public interface IWorkplaceConfigReader
{
    Task<IReadOnlyList<WorkplaceConfigEntry>> ReadMonthAsync(
        int year, int month, CancellationToken cancellationToken = default);
}
