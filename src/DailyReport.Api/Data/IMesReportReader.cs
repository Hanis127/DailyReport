using DailyReport.Api.Contracts;

namespace DailyReport.Api.Data;

/// <summary>
/// Reads report rows from the approved MES reporting procedure.
/// Implementations must not expose arbitrary SQL or any write operation.
/// </summary>
public interface IMesReportReader
{
    Task<IReadOnlyList<MesDailyReportRow>> ReadMonthAsync(
        int year,
        int month,
        CancellationToken cancellationToken = default);
}
