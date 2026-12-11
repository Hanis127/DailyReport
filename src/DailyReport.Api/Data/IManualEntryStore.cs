using DailyReport.Api.Contracts;

namespace DailyReport.Api.Data;

/// <summary>
/// Persistence boundary for app-owned manual inputs.
/// Implementations must store entries and audit events only in the
/// DailyReport database, never in the production MES/ACTIN database.
/// </summary>
public interface IManualEntryStore
{
    Task<IReadOnlyList<ManualEntry>> ListMonthAsync(
        int year,
        int month,
        CancellationToken cancellationToken = default);

    Task<ManualEntry?> FindAsync(
        DateOnly reportDate,
        string workplace,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Atomically inserts/updates the entry and appends its audit snapshot.
    /// ExpectedRevision null means create-only; otherwise the current
    /// persisted revision must match or the save must report a conflict.
    /// </summary>
    Task<ManualEntrySaveResult> SaveAsync(
        DateOnly reportDate,
        string workplace,
        SaveManualEntryRequest request,
        string actor,
        CancellationToken cancellationToken = default);
}

public sealed record ManualEntrySaveResult(
    bool Saved,
    ManualEntry? Entry,
    ManualEntry? CurrentEntry,
    string? Error)
{
    public static ManualEntrySaveResult Success(ManualEntry entry) =>
        new(true, entry, null, null);

    public static ManualEntrySaveResult Conflict(ManualEntry current) =>
        new(false, null, current, "Revision conflict. Reload the latest entry before saving.");

    public static ManualEntrySaveResult Invalid(string error) =>
        new(false, null, null, error);
}
