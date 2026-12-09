namespace DailyReport.Api.Data;

public sealed record ImportedWorkbook(string FileName, DateTime ImportedAtUtc, IReadOnlyList<ImportedWorkbookSheet> Sheets);

public sealed record ImportedWorkbookSheet(string Name, IReadOnlyList<IReadOnlyList<string?>> Rows);

public sealed class ImportedWorkbookStore
{
    private ImportedWorkbook? _current;

    public ImportedWorkbook? Current => Volatile.Read(ref _current);

    public void Replace(ImportedWorkbook workbook) => Volatile.Write(ref _current, workbook);
}
