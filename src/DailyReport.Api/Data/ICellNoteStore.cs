using DailyReport.Api.Contracts;

namespace DailyReport.Api.Data;

/// <summary>Persistence boundary for notes in the DailyReport-owned database only.</summary>
public interface ICellNoteStore
{
    Task<IReadOnlyList<CellNote>> ListMonthAsync(int year, int month, CancellationToken cancellationToken = default);
    Task<CellNote?> FindAsync(CellNoteAddress address, CancellationToken cancellationToken = default);
    Task<CellNoteSaveResult> SaveAsync(SaveCellNoteRequest request, string actor, CancellationToken cancellationToken = default);
    Task<CellNoteDeleteResult> DeleteAsync(CellNoteAddress address, long expectedRevision, string actor, CancellationToken cancellationToken = default);
}

public sealed record CellNoteDeleteResult(bool Deleted, CellNote? CurrentNote, string? Error)
{
    public static CellNoteDeleteResult Success() => new(true, null, null);
    public static CellNoteDeleteResult Conflict(CellNote current) => new(false, current, "Revision conflict.");
    public static CellNoteDeleteResult Missing() => new(false, null, "Note no longer exists.");
}

public sealed record CellNoteSaveResult(bool Saved, CellNote? Note, CellNote? CurrentNote, string? Error)
{
    public static CellNoteSaveResult Success(CellNote note) => new(true, note, null, null);
    public static CellNoteSaveResult Conflict(CellNote current) => new(false, null, current, "Revision conflict. Reload the latest note before saving.");
    public static CellNoteSaveResult Invalid(string error) => new(false, null, null, error);
}
