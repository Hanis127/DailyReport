namespace DailyReport.Api.Data;

public sealed record ImportedWorkbook(string FileName, DateTime ImportedAtUtc, IReadOnlyList<ImportedWorkbookSheet> Sheets, byte[] OriginalBytes);

public sealed record ImportedWorkbookSheet(
    string Name,
    IReadOnlyList<IReadOnlyList<string?>> Rows,
    IReadOnlyList<IReadOnlyList<ImportedCellStyle?>> Styles,
    IReadOnlyList<double?> ColumnWidths,
    int? HeaderRowIndex);

public sealed record ImportedCellStyle(
    string? Background,
    string? Foreground,
    bool Bold,
    bool Italic,
    bool Center,
    bool WrapText,
    string? NumberFormat);

public sealed class ImportedWorkbookStore
{
    private ImportedWorkbook? _current;

    public ImportedWorkbook? Current => Volatile.Read(ref _current);

    public void Replace(ImportedWorkbook workbook) => Volatile.Write(ref _current, workbook);
}
