using ClosedXML.Excel;
using DailyReport.Api.Contracts;

namespace DailyReport.Api.Api;

/// <summary>
/// Builds a complete month workbook from the read-only MES report projection
/// and app-owned manual entries. This exporter never connects to SQL itself.
/// </summary>
public static class ReportWorkbookExporter
{
    private static readonly string[] Workplaces =
    [
        "Slitter", "Multichamfering machine 1", "Multichamfering machine 3",
        "Press 1", "Press 3", "Bihler 3C", "Bihler 4D", "5B Line", "8A Line",
        "Chamfering 1", "Chamfering 2", "Welding", "Assembly", "Assembly 2",
        "BG CNC 1", "BG Press 1", "100% Check"
    ];

    private static readonly string[] DailyHeaders =
    [
        "Workplace", "Target OK pcs", "Sh.", "Part No.", "MES OK pcs.",
        "Difference OK", "Scrap", "Scrap %", "Badmark", "Target Gross OEE",
        "Gross OEE", "Target Gross Q", "Gross Q", "Target Gross R", "Gross R",
        "Target Gross A", "Gross A"
    ];

    private static readonly string[] MonthlyHeaders =
    [
        "Workplace", "Target OK pcs", "Sh.", "MES OK pcs.", "Difference OK",
        "Scrap", "Scrap %", "Badmark", "Yield"
    ];

    private static readonly string[] DataHeaders =
    [
        "Date", "Workplace", "Shift target", "Shifts", "Part No.", "MES OK pcs.",
        "Scrap", "Badmark", "Gross A", "Net A", "R", "Q", "Gross OEE", "Net OEE"
    ];

    private static readonly Dictionary<string, decimal?[]> KpiTargets = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Slitter"] = [0.1m, 1m, 0.5m, 0.2m],
        ["Multichamfering machine 1"] = [0.18m, 1m, 0.58m, 0.3103m],
        ["Multichamfering machine 3"] = [0.38m, 1m, 0.8m, 0.475m],
        ["Press 1"] = [0.77m, 0.9972m, 0.95m, 0.8128m],
        ["Press 3"] = [0.6m, 0.9972m, 0.95m, 0.6333m],
        ["Bihler 3C"] = [0.5m, 0.999m, 0.8342m, 0.6m],
        ["Bihler 4D"] = [0.35m, 0.999m, 0.75m, 0.4672m],
        ["5B Line"] = [0.4m, 0.999m, 0.9m, 0.4449m],
        ["8A Line"] = [0.4m, 0.999m, 0.7m, 0.572m],
        ["Chamfering 1"] = [0.5m, 0.9995m, 0.95m, 0.5266m],
        ["Chamfering 2"] = [0.5m, 0.9995m, 0.95m, 0.5266m],
        ["Welding"] = [0.85m, 0.9995m, 1m, 0.8504m],
        ["Assembly"] = [0.8m, 0.9999m, 0.95m, 0.8422m],
        ["Assembly 2"] = [0.4m, 0.9999m, 0.5m, 0.8m],
        ["BG CNC 1"] = [0.69m, 0.9999m, 0.95m, 0.7264m],
        ["BG Press 1"] = [0.69m, 0.9999m, 0.95m, 0.7264m]
    };

    public static byte[] Create(
        int year,
        int month,
        IReadOnlyList<MesDailyReportRow> mesRows,
        IReadOnlyList<ManualEntry> manualEntries)
    {
        using var workbook = new XLWorkbook();
        var manualByDate = manualEntries
            .Where(entry => entry.Workplace.Equals("100% Check", StringComparison.OrdinalIgnoreCase))
            .ToDictionary(entry => entry.ReportDate);

        var monthStart = new DateOnly(year, month, 1);
        var daysInMonth = DateTime.DaysInMonth(year, month);

        for (var day = 1; day <= daysInMonth; day++)
        {
            var date = new DateOnly(year, month, day);
            var sheet = workbook.Worksheets.Add(date.ToString("dd.MM.yyyy"));
            WriteDailySheet(sheet, date, mesRows, manualByDate.GetValueOrDefault(date));
        }

        WriteMonthlySheet(workbook.Worksheets.Add("Měsíční"), monthStart, mesRows, manualEntries);
        WriteManualSheet(workbook.Worksheets.Add("Ruční_zadání"), manualEntries);
        WriteDataSheet(workbook.Worksheets.Add("Data"), mesRows);
        WriteTargetsSheet(workbook.Worksheets.Add("nové_targety"));

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    private static void WriteDailySheet(IXLWorksheet sheet, DateOnly date,
        IReadOnlyList<MesDailyReportRow> mesRows, ManualEntry? manual)
    {
        WriteHeader(sheet, DailyHeaders);
        var dayRows = mesRows.Where(row => row.PlanDate == date).ToDictionary(row => row.UnitName, StringComparer.OrdinalIgnoreCase);
        var rowIndex = 2;

        foreach (var workplace in Workplaces)
        {
            dayRows.TryGetValue(workplace, out var mes);
            KpiTargets.TryGetValue(workplace, out var targets);
            var target = workplace == "100% Check" ? manual?.TargetOkPieces : mes?.ShiftsTarget;
            var shifts = workplace == "100% Check" ? manual?.ShiftCount : mes?.ShiftsCount;
            var output = workplace == "100% Check" ? manual?.ProducedPieces : mes?.TotalOutput;
            var scrap = workplace == "100% Check" ? manual?.Rejects : mes?.TotalRejected;
            var badmark = workplace == "100% Check" ? manual?.Badmark : mes?.TotalBadmark;
            var part = workplace == "100% Check" ? "Manual data entry" : mes?.Partmasters ?? (mes is null ? "No shift scheduled in MES" : null);
            var difference = target is > 0 && output.HasValue ? output.Value / target.Value : (decimal?)null;
            var scrapPercent = output.HasValue || scrap.HasValue
                ? (output.GetValueOrDefault() + scrap.GetValueOrDefault()) > 0
                    ? scrap.GetValueOrDefault() / (output.GetValueOrDefault() + scrap.GetValueOrDefault())
                    : 0m
                : null;

            object?[] values =
            [
                workplace, target, shifts, part, output, difference, scrap, scrapPercent, badmark,
                targets is null ? null : targets[0], mes?.GrossOee,
                targets is null ? null : targets[1], mes?.Q,
                targets is null ? null : targets[2], mes?.R,
                targets is null ? null : targets[3], mes?.GrossA
            ];
            WriteValues(sheet, rowIndex, values);
            if (workplace == "100% Check")
                sheet.Row(rowIndex).Style.Fill.BackgroundColor = XLColor.FromHtml("#FCE4EC");
            else if (mes is null)
                sheet.Row(rowIndex).Style.Fill.BackgroundColor = XLColor.FromHtml("#E7E6E6");
            else if (workplace == "BG Press 1")
                sheet.Row(rowIndex).Style.Fill.BackgroundColor = XLColor.FromHtml("#DDEBF7");
            rowIndex++;
        }

        FormatBody(sheet, rowIndex - 1, DailyHeaders.Length);
        for (var column = 10; column <= 17; column++)
            sheet.Column(column).Style.NumberFormat.Format = "0.0%";
        sheet.Column(8).Style.NumberFormat.Format = "0.0%";
        sheet.Column(6).Style.NumberFormat.Format = "0.0%";
        sheet.Column(1).Width = 28;
        sheet.Column(4).Width = 28;
        sheet.SheetView.FreezeRows(1);
    }

    private static void WriteMonthlySheet(IXLWorksheet sheet, DateOnly monthStart,
        IReadOnlyList<MesDailyReportRow> mesRows, IReadOnlyList<ManualEntry> manualEntries)
    {
        WriteHeader(sheet, MonthlyHeaders);
        var rowIndex = 2;
        foreach (var group in mesRows.GroupBy(row => row.UnitName, StringComparer.OrdinalIgnoreCase)
                     .OrderBy(group => Array.IndexOf(Workplaces, group.Key) is var index && index >= 0 ? index : 999))
        {
            var output = group.Sum(row => row.TotalOutput ?? 0m);
            var scrap = group.Sum(row => row.TotalRejected ?? 0m);
            WriteValues(sheet, rowIndex++, [
                group.Key, null, group.Sum(row => row.ShiftsCount ?? 0m), output,
                null, scrap, output + scrap > 0 ? scrap / (output + scrap) : null,
                group.Sum(row => row.TotalBadmark ?? 0m), null
            ]);
        }

        var manual = manualEntries.Where(entry => entry.Workplace == "100% Check").ToArray();
        if (manual.Length > 0)
        {
            var output = manual.Sum(entry => entry.ProducedPieces ?? 0m);
            var scrap = manual.Sum(entry => entry.Rejects ?? 0m);
            WriteValues(sheet, rowIndex, [
                "100% Check", manual.Sum(entry => entry.TargetOkPieces ?? 0m),
                manual.Sum(entry => entry.ShiftCount ?? 0m), output, null, scrap,
                output + scrap > 0 ? scrap / (output + scrap) : null,
                manual.Sum(entry => entry.Badmark ?? 0m), null
            ]);
        }
        FormatBody(sheet, rowIndex, MonthlyHeaders.Length);
        sheet.Column(1).Width = 28;
        sheet.SheetView.FreezeRows(1);
    }

    private static void WriteManualSheet(IXLWorksheet sheet, IReadOnlyList<ManualEntry> entries)
    {
        string[] headers = ["Date", "Workplace", "Target OK pcs", "Shifts", "Produced OK pcs", "Scrap", "Badmark", "Created by", "Created at (UTC)", "Updated by", "Updated at (UTC)", "Revision"];
        WriteHeader(sheet, headers);
        var row = 2;
        foreach (var entry in entries.OrderBy(item => item.ReportDate).ThenBy(item => item.Workplace))
        {
            WriteValues(sheet, row++, [
                entry.ReportDate.ToDateTime(TimeOnly.MinValue), entry.Workplace,
                entry.TargetOkPieces, entry.ShiftCount, entry.ProducedPieces, entry.Rejects,
                entry.Badmark, entry.CreatedBy, entry.CreatedAtUtc.UtcDateTime,
                entry.UpdatedBy, entry.UpdatedAtUtc.UtcDateTime, entry.Revision
            ]);
        }
        FormatBody(sheet, row - 1, headers.Length);
        sheet.Column(1).Style.DateFormat.Format = "dd.mm.yyyy";
        sheet.Column(9).Style.DateFormat.Format = "dd.mm.yyyy hh:mm";
        sheet.Column(11).Style.DateFormat.Format = "dd.mm.yyyy hh:mm";
        sheet.Columns().AdjustToContents();
        sheet.SheetView.FreezeRows(1);
    }

    private static void WriteDataSheet(IXLWorksheet sheet, IReadOnlyList<MesDailyReportRow> rows)
    {
        WriteHeader(sheet, DataHeaders);
        var row = 2;
        foreach (var item in rows.OrderBy(item => item.PlanDate).ThenBy(item => item.UnitName))
        {
            WriteValues(sheet, row++, [
                item.PlanDate.ToDateTime(TimeOnly.MinValue), item.UnitName, item.ShiftsTarget,
                item.ShiftsCount, item.Partmasters, item.TotalOutput, item.TotalRejected,
                item.TotalBadmark, item.GrossA, item.NetA, item.R, item.Q, item.GrossOee, item.NetOee
            ]);
        }
        FormatBody(sheet, row - 1, DataHeaders.Length);
        sheet.Column(1).Style.DateFormat.Format = "dd.mm.yyyy";
        sheet.Column(2).Width = 28;
        sheet.Column(5).Width = 28;
        sheet.SheetView.FreezeRows(1);
    }

    private static void WriteTargetsSheet(IXLWorksheet sheet)
    {
        string[] headers = ["Line", "Target Gross OEE", "Target Gross Q", "Target Gross R", "Target Gross A"];
        WriteHeader(sheet, headers);
        var row = 2;
        foreach (var workplace in Workplaces.Where(name => name != "100% Check"))
        {
            KpiTargets.TryGetValue(workplace, out var values);
            WriteValues(sheet, row++, [workplace,
                values is null ? null : values[0], values is null ? null : values[1],
                values is null ? null : values[2], values is null ? null : values[3]]);
        }
        FormatBody(sheet, row - 1, headers.Length);
        sheet.Columns().AdjustToContents();
        sheet.Column(1).Width = 30;
        sheet.Range(2, 2, row - 1, headers.Length).Style.NumberFormat.Format = "0.0%";
        sheet.SheetView.FreezeRows(1);
    }

    private static void WriteHeader(IXLWorksheet sheet, IReadOnlyList<string> headers)
    {
        for (var column = 0; column < headers.Count; column++)
            sheet.Cell(1, column + 1).Value = headers[column];
        var header = sheet.Range(1, 1, 1, headers.Count);
        header.Style.Font.Bold = true;
        header.Style.Font.FontColor = XLColor.White;
        header.Style.Fill.BackgroundColor = XLColor.FromHtml("#1F4E78");
        header.Style.Alignment.WrapText = true;
        header.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        sheet.Row(1).Height = 32;
        sheet.SheetView.ShowGridLines = false;
    }

    private static void WriteValues(IXLWorksheet sheet, int row, IReadOnlyList<object?> values)
    {
        for (var column = 0; column < values.Count; column++)
        {
            var cell = sheet.Cell(row, column + 1);
            var value = values[column];
            if (value is null) continue;
            switch (value)
            {
                case DateTime date: cell.Value = date; break;
                case decimal number: cell.Value = number; break;
                case int number: cell.Value = number; break;
                case long number: cell.Value = number; break;
                case double number: cell.Value = number; break;
                case bool flag: cell.Value = flag; break;
                default: cell.Value = Convert.ToString(value, System.Globalization.CultureInfo.InvariantCulture) ?? ""; break;
            }
        }
    }

    private static void FormatBody(IXLWorksheet sheet, int lastRow, int columns)
    {
        if (lastRow < 2) return;
        var range = sheet.Range(1, 1, lastRow, columns);
        range.Style.Border.BottomBorder = XLBorderStyleValues.Hair;
        range.SetAutoFilter();
        sheet.Columns(1, columns).AdjustToContents(10, 36);
    }
}
