using ClosedXML.Excel;
using DailyReport.Api.Contracts;

namespace DailyReport.Api.Api;

/// <summary>
/// Builds a complete month workbook from the read-only MES report projection
/// and app-owned manual entries. This exporter never connects to SQL itself.
/// </summary>
public static class ReportWorkbookExporter
{
    private static readonly string[] DailyHeaders =
    [
        "Workplace", "Target OK pcs", "Sh.", "Part No.", "MES OK pcs.",
        "Difference OK", "Scrap", "Scrap %", "Badmark", "Target Gross OEE",
        "Gross OEE", "Target Gross Q", "Gross Q", "Target Gross R", "Gross R",
        "Target Gross A", "Gross A"
    ];

    private static readonly double[] DailyColumnWidths =
    [
        24.86, 11.29, 4.14, 51.43, 10.14, 10.71, 7.71, 8.29, 11.14,
        11.14, 11.14, 11.14, 11.14, 11.14, 8.43, 8.43, 9.71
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

    private sealed record KpiTarget(string Workplace, decimal? TargetOee, decimal? GrossOee, decimal? TargetQ, decimal? GrossQ, decimal? TargetR, decimal? GrossR, decimal? TargetA, decimal? GrossA);

    private static readonly KpiTarget[] KpiTargets =
    [
        new("Slitter", 0.1m, 0.0959m, 1m, 1m, 0.5m, 0.5434m, 0.2m, 0.1765m),
        new("Multichamfering machine 1", 0.18m, 0.1558m, 1m, 1m, 0.58m, 0.417m, 0.3103m, 0.3736m),
        new("Multichamfering machine 2", 0.38m, 0.3421m, 1m, 0.9998m, 0.8m, 0.8375m, 0.475m, 0.4086m),
        new("Multichamfering machine 3", 0.38m, 0.3421m, 1m, 0.9994m, 0.8m, 0.8039m, 0.475m, 0.3961m),
        new("Press 1", 0.77m, 0.6981m, 0.9972m, 0.9974m, 0.95m, 0.8884m, 0.8128m, 0.7878m),
        new("Press 2", 0.8m, 0.7199m, 0.9972m, 0.9985m, 0.95m, 0.937m, 0.8445m, 0.7694m),
        new("Press 3", 0.6m, 0.6841m, 0.9972m, 0.9984m, 0.95m, 0.9134m, 0.6333m, 0.7502m),
        new("Press 4", 0.77m, 0.7346m, 0.9972m, 0.9973m, 0.95m, 0.9375m, 0.8128m, 0.7858m),
        new("Press 5", 0.75m, 0.6718m, 0.9972m, 0.9989m, 0.95m, 0.9151m, 0.7917m, 0.7349m),
        new("Bihler 3C", 0.5m, 0.4383m, 0.999m, 0.9986m, 0.8342m, 0.8409m, 0.6m, 0.552m),
        new("Bihler 4D", 0.35m, 0.1648m, 0.999m, 0.9992m, 0.75m, 0.6897m, 0.4672m, 0.2392m),
        new("5B Line", 0.4m, 0.3483m, 0.999m, 0.9985m, 0.9m, 0.8561m, 0.4449m, 0.4032m),
        new("8A Line", 0.4m, 0.4228m, 0.999m, 0.9941m, 0.7m, 0.7463m, 0.572m, 0.5699m),
        new("Chamfering 1", 0.5m, 0.2631m, 0.9995m, 1m, 0.95m, 0.9558m, 0.5266m, 0.2752m),
        new("Chamfering 2", 0.5m, null, 0.9995m, null, 0.95m, null, 0.5266m, null),
        new("Welding", 0.85m, 0.7448m, 0.9995m, 0.998m, 1m, 1.181m, 0.8504m, 0.632m),
        new("Assembly", 0.8m, 0.7649m, 0.9999m, 1m, 0.95m, 1.1568m, 0.8422m, 0.6612m),
        new("Assembly 2", 0.4m, 0.6337m, 0.9999m, 1m, 0.5m, 1.1214m, 0.8m, 0.5651m),
        new("Grooving TW", 0.8m, null, 0.9999m, null, 1m, null, 0.8001m, null),
        new("BG Press 1", 0.69m, 0.238m, 0.9999m, null, 0.95m, 0.238m, 0.7264m, null),
        new("BG CNC 1", 0.69m, 0.238m, 0.9999m, null, 0.95m, 0.238m, 0.7264m, null),
        new("Line 1", 0.68m, 0.677m, 0.99m, 0.9909m, 0.9m, 0.8836m, 0.7632m, 0.7732m),
        new("Line 2", 0.7m, 0.6898m, 0.99m, 0.9909m, 0.9m, 0.8836m, 0.7856m, 0.7926m),
        new("Line 3", 0.62m, 0.5243m, 0.99m, 0.9831m, 0.9m, 0.8371m, 0.6959m, 0.637m),
        new("Line 4", 0.6m, 0.6371m, 0.99m, 0.9894m, 0.9m, 0.8341m, 0.6734m, 0.772m),
        new("Line 6", 0.565m, 0.5274m, 0.99m, 0.9755m, 0.8m, 0.905m, 0.7134m, 0.5975m),
        new("Line 7", 0.62m, 0.6031m, 0.99m, 0.9831m, 0.9m, 0.8371m, 0.6959m, 0.6399m),
        new("InkJet 1", 0.68m, 0.4383m, 0.999m, 0.9986m, 0.9m, 0.841m, 0.7563m, null),
        new("InkJet 2", 0.65m, 0.4383m, 0.999m, 0.9986m, 0.95m, 0.841m, 0.6849m, null),
        new("InkJet 3", 0.65m, 0.4383m, 0.999m, 0.9986m, 0.95m, 0.841m, 0.6849m, null),
        new("InkJet 4", 0.68m, 0.4383m, 0.999m, 0.9986m, 0.9m, 0.841m, 0.7563m, null),
        new("InkJet 5", 0.7m, 0.4383m, 0.999m, 0.9986m, 0.95m, 0.841m, 0.7376m, null),
        new("InkJet 6", 0.68m, 0.4383m, 0.999m, 0.9986m, 0.9m, 0.841m, 0.7563m, null),
        new("InkJet 7", 0.68m, 0.4383m, 0.999m, 0.9986m, 0.95m, 0.841m, 0.7563m, null),
        new("Coating Line 1", 0.38m, null, 0.98m, null, 0.65m, null, 0.5966m, null),
        new("Six-Point", 0.54m, null, 0.999m, null, 0.9m, null, 0.6006m, null),
        new("Plating", 0.7m, 0.4383m, 0.999m, 0.9986m, 1m, 0.841m, 0.7007m, null),
        new("Grading 1", 0.71m, 0.4383m, 0.999m, 0.9986m, 0.9m, 0.8409m, 0.7897m, null),
        new("Grading 2", 0.8m, 0.4383m, 0.999m, 0.9986m, 0.95m, 0.8409m, 0.843m, null),
        new("TFB01", 0.92m, 0.4383m, 0.9993m, 0.9986m, 1m, 0.8409m, 0.9206m, null),
        new("TFB02", 0.92m, 0.4383m, 0.9993m, 0.9986m, 1m, 0.8409m, 0.9206m, null),
        new("TFB03", 0.92m, 0.4383m, 0.9993m, 0.9986m, 1m, 0.8409m, 0.9206m, null),
        new("TFB04", 0.9m, 0.4383m, 0.9993m, 0.9986m, 1m, 0.8409m, 0.9006m, null),
        new("TFB05", 0.9m, 0.4383m, 0.9993m, 0.9986m, 1m, 0.8409m, 0.9006m, null),
        new("TFB06", 0.92m, 0.4383m, 0.9993m, 0.9986m, 1m, 0.8409m, 0.9206m, null),
        new("TFB07", 0.9m, 0.4383m, 0.9993m, 0.9986m, 1m, 0.8409m, 0.9006m, null),
        new("TFB08", 0.8m, 0.4383m, 0.9993m, 0.9986m, 1m, 0.8409m, 0.8006m, null),
        new("TFB09", 0.9m, 0.4383m, 0.9993m, 0.9986m, 1m, 0.8409m, 0.9006m, null),
        new("TFB10", 0.9m, 0.4383m, 0.9993m, 0.9986m, 1m, 0.8409m, 0.9006m, null)
    ];

    private static readonly Dictionary<string, KpiTarget> TargetByWorkplace =
        KpiTargets.ToDictionary(target => target.Workplace, StringComparer.OrdinalIgnoreCase);

    public static byte[] Create(
        int year,
        int month,
        IReadOnlyList<MesDailyReportRow> mesRows,
        IReadOnlyList<ManualEntry> manualEntries,
        IReadOnlyList<CellNote> cellNotes,
        IReadOnlyList<WorkplaceConfigEntry> workplaceConfig)
    {
        using var workbook = new XLWorkbook();
        var manualByDate = manualEntries
            .Where(entry => entry.Workplace.Equals("100% Check", StringComparison.OrdinalIgnoreCase))
            .ToDictionary(entry => entry.ReportDate);

        var daysInMonth = DateTime.DaysInMonth(year, month);

        for (var day = 1; day <= daysInMonth; day++)
        {
            var date = new DateOnly(year, month, day);
            var sheet = workbook.Worksheets.Add(date.ToString("dd.MM.yyyy"));
            WriteDailySheet(sheet, date, mesRows, manualByDate.GetValueOrDefault(date), workplaceConfig);
            AddDailyCellNotes(sheet, date, cellNotes, workplaceConfig);
        }

        var monthlySheet = workbook.Worksheets.Add("Měsíční");
        WriteMonthlySheet(monthlySheet, mesRows, manualEntries, workplaceConfig);
        AddMonthlyCellNotes(monthlySheet, cellNotes);
        WriteManualSheet(workbook.Worksheets.Add("Ruční_zadání"), manualEntries);
        WriteDataSheet(workbook.Worksheets.Add("Data"), mesRows);
        WriteTargetsSheet(workbook.Worksheets.Add("nové_targety"), workplaceConfig);

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    private static void WriteDivisionHeader(IXLWorksheet sheet, int rowIndex, string divisionName, int columns)
    {
        WriteValues(sheet, rowIndex, [divisionName]);
        var range = sheet.Range(rowIndex, 1, rowIndex, columns);
        range.Style.Font.Bold = true;
        range.Style.Font.Italic = true;
        range.Style.Fill.BackgroundColor = XLColor.FromHtml("#d7dce4");
        range.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
        range.Style.Border.TopBorder = XLBorderStyleValues.Medium;
        range.Style.Border.BottomBorder = XLBorderStyleValues.Thin;
    }

    private static void WriteDailySheet(IXLWorksheet sheet, DateOnly date,
        IReadOnlyList<MesDailyReportRow> mesRows, ManualEntry? manual,
        IReadOnlyList<WorkplaceConfigEntry> workplaceConfig)
    {
        if (date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday)
            sheet.TabColor = XLColor.FromHtml("#2874bd");

        sheet.Cell(1, 1).Value = date.ToDateTime(TimeOnly.MinValue);
        sheet.Cell(1, 1).Style.DateFormat.Format = "dd.mm.yyyy";
        sheet.Cell(1, 1).Style.Font.Bold = true;
        WriteHeader(sheet, DailyHeaders, 2);
        var dayRows = mesRows.Where(row => row.PlanDate == date)
            .GroupBy(row => row.UnitName, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(group => group.Key, group => group.First(), StringComparer.OrdinalIgnoreCase);
        var rowIndex = 3;
        decimal targetTotal = 0m;
        decimal outputTotal = 0m;

        string? lastDivision = null;
        foreach (var config in workplaceConfig)
        {
            var workplace = config.WorkplaceName;
            if (!string.IsNullOrWhiteSpace(config.DivisionName) && config.DivisionName != lastDivision)
            {
                WriteDivisionHeader(sheet, rowIndex++, config.DivisionName, DailyHeaders.Length);
                lastDivision = config.DivisionName;
            }
            dayRows.TryGetValue(workplace, out var mes);
            TargetByWorkplace.TryGetValue(workplace, out var targets);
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
                : (decimal?)null;

            object?[] values =
            [
                workplace, target, shifts, part, output, difference, scrap, scrapPercent, badmark,
                targets?.TargetOee, mes?.GrossOee,
                targets?.TargetQ, mes?.Q,
                targets?.TargetR, mes?.R,
                targets?.TargetA, mes?.GrossA
            ];
            targetTotal += target ?? 0m;
            outputTotal += output ?? 0m;
            WriteValues(sheet, rowIndex, values);
            ApplyDailyRowFormatting(sheet, rowIndex, workplace, mes, manual, target, output, scrap, targets);
            rowIndex++;
        }

        WriteValues(sheet, rowIndex, ["Total", targetTotal, null, null, outputTotal]);
        var totalRow = sheet.Range(rowIndex, 1, rowIndex, DailyHeaders.Length);
        totalRow.Style.Font.Bold = true;
        totalRow.Style.Fill.BackgroundColor = XLColor.FromHtml("#e9eef5");
        sheet.Cell(rowIndex, 1).Style.Fill.BackgroundColor = XLColor.FromHtml("#fce4d6");
        rowIndex++;

        FormatBody(sheet, rowIndex - 1, DailyHeaders.Length, startRow: 2);
        ApplyDailyTableBorders(sheet, rowIndex - 1, rowIndex - 1);
        sheet.Range(1, 1, 1, DailyHeaders.Length).Style.Border.BottomBorder = XLBorderStyleValues.Medium;
        // Difference OK and Scrap % intentionally keep one decimal place.
        sheet.Column(6).Style.NumberFormat.Format = "0.0%";
        sheet.Column(8).Style.NumberFormat.Format = "0.0%";

        // Target/Gross OEE, Q, R and A use two decimal places.
        for (var column = 10; column <= 17; column++)
            sheet.Column(column).Style.NumberFormat.Format = "0.00%";
        ApplyDailyColumnWidths(sheet);
        WriteLegend(sheet, rowIndex + 1, DailyHeaders.Length);
        sheet.SheetView.FreezeRows(2);
    }

    private static void WriteMonthlySheet(IXLWorksheet sheet,
        IReadOnlyList<MesDailyReportRow> mesRows, IReadOnlyList<ManualEntry> manualEntries,
        IReadOnlyList<WorkplaceConfigEntry> workplaceConfig)
    {
        sheet.TabColor = XLColor.FromHtml("#ed7d31");
        WriteHeader(sheet, MonthlyHeaders, 1);

        var groupedRows = mesRows
            .Where(row => workplaceConfig.Any(item => item.WorkplaceName.Equals(row.UnitName, StringComparison.OrdinalIgnoreCase)))
            .GroupBy(row => row.UnitName, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(group => group.Key, group => group.ToArray(), StringComparer.OrdinalIgnoreCase);
        var manual = manualEntries
            .Where(entry => entry.Workplace.Equals("100% Check", StringComparison.OrdinalIgnoreCase))
            .ToArray();

        var rowIndex = 2;
        decimal totalOutput = 0m;
        decimal totalScrap = 0m;
        decimal totalBadmark = 0m;

        string? lastDivision = null;
        decimal divisionTarget = 0m;
        decimal divisionOutput = 0m;
        foreach (var config in workplaceConfig)
        {
            var workplace = config.WorkplaceName;
            if (!string.IsNullOrWhiteSpace(config.DivisionName) && config.DivisionName != lastDivision)
            {
                if (!string.IsNullOrWhiteSpace(lastDivision))
                {
                    WriteValues(sheet, rowIndex++, [lastDivision + " Total", divisionTarget, null, divisionOutput]);
                }
                lastDivision = config.DivisionName;
                divisionTarget = 0m;
                divisionOutput = 0m;
                WriteDivisionHeader(sheet, rowIndex++, config.DivisionName, MonthlyHeaders.Length);
            }
            if (workplace.Equals("100% Check", StringComparison.OrdinalIgnoreCase))
            {
                if (manual.Length == 0)
                    continue;

                var target = manual.Sum(entry => entry.TargetOkPieces ?? 0m);
                var shifts = manual.Sum(entry => entry.ShiftCount ?? 0m);
                var output = manual.Sum(entry => entry.ProducedPieces ?? 0m);
                var scrap = manual.Sum(entry => entry.Rejects ?? 0m);
                var badmark = manual.Sum(entry => entry.Badmark ?? 0m);
                var difference = target > 0 ? output / target : 0m;
                var scrapPercent = output + scrap > 0 ? scrap / (output + scrap) : 0m;
                WriteValues(sheet, rowIndex, [
                    workplace, target, shifts, output, difference,
                    scrap, scrapPercent, badmark, null
                ]);
                ApplyMonthlyThresholdFills(sheet, rowIndex, difference, scrapPercent);
                sheet.Range(rowIndex, 1, rowIndex, MonthlyHeaders.Length).Style.Fill.BackgroundColor = XLColor.FromHtml("#ead7ef");
                sheet.Cell(rowIndex, 1).Style.Fill.BackgroundColor = XLColor.FromHtml("#fce4d6");
                totalOutput += output;
                totalScrap += scrap;
                totalBadmark += badmark;
                divisionTarget += target;
                divisionOutput += output;
                rowIndex++;
                continue;
            }

            if (!groupedRows.TryGetValue(workplace, out var rows) || rows.Length == 0)
            {
                WriteValues(sheet, rowIndex, [
                    workplace, null, null, "Není naplánována směna v MES", null, null, null, null, null
                ]);
                var missingRow = sheet.Range(rowIndex, 1, rowIndex, MonthlyHeaders.Length);
                missingRow.Style.Fill.BackgroundColor = workplace.Equals("BG Press 1", StringComparison.OrdinalIgnoreCase)
                    ? XLColor.FromHtml("#c6e4f5")
                    : XLColor.FromHtml("#d9d9d9");
                sheet.Cell(rowIndex, 1).Style.Fill.BackgroundColor = XLColor.FromHtml("#fce4d6");
                rowIndex++;
                continue;
            }

            var targetPcs = rows.Sum(row => row.ShiftsTarget ?? 0m);
            var shiftsCount = rows.Sum(row => row.ShiftsCount ?? 0m);
            var scrapPcs = rows.Sum(row => row.TotalRejected ?? 0m);
            var okPcs = rows.Sum(row => row.TotalOutput ?? 0m) - scrapPcs;
            var badmarkPcs = rows.Sum(row => row.TotalBadmark ?? 0m);
            var differenceRatio = targetPcs > 0 ? okPcs / targetPcs : 0m;
            var scrapRatio = okPcs + scrapPcs > 0 ? scrapPcs / (okPcs + scrapPcs) : 0m;
            WriteValues(sheet, rowIndex, [
                workplace, targetPcs, shiftsCount, okPcs,
                differenceRatio, scrapPcs, scrapRatio, badmarkPcs, null
            ]);
            ApplyMonthlyThresholdFills(sheet, rowIndex, differenceRatio, scrapRatio);
            sheet.Cell(rowIndex, 1).Style.Fill.BackgroundColor = XLColor.FromHtml("#fce4d6");
            totalOutput += okPcs;
            totalScrap += scrapPcs;
            totalBadmark += badmarkPcs;
            divisionTarget += targetPcs;
            divisionOutput += okPcs;
            rowIndex++;
        }

        if (!string.IsNullOrWhiteSpace(lastDivision))
            WriteValues(sheet, rowIndex++, [lastDivision + " Total", divisionTarget, null, divisionOutput]);

        WriteValues(sheet, rowIndex, [
            "Total", null, null, totalOutput, null, totalScrap, null, totalBadmark,
            totalOutput + totalScrap + totalBadmark
        ]);
        var totalRow = rowIndex;
        var lastDataRow = rowIndex;
        FormatBody(sheet, lastDataRow, MonthlyHeaders.Length, startRow: 1);

        // Fixed monthly widths requested for columns A:I.
        double[] monthlyColumnWidths = [28, 8.43, 8.43, 9.14, 8.43, 8.43, 8.43, 8.43, 8.43];
        for (var column = 1; column <= monthlyColumnWidths.Length; column++)
            sheet.Column(column).Width = monthlyColumnWidths[column - 1];

        // Light-grey internal grid and a strong outer frame around A1:I[Total].
        var table = sheet.Range(1, 1, lastDataRow, MonthlyHeaders.Length);
        table.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
        table.Style.Border.InsideBorderColor = XLColor.FromHtml("#D9D9D9");

        for (var column = 1; column <= MonthlyHeaders.Length; column++)
        {
            var topCell = sheet.Cell(1, column);
            var bottomCell = sheet.Cell(lastDataRow, column);
            topCell.Style.Border.TopBorder = XLBorderStyleValues.Medium;
            topCell.Style.Border.TopBorderColor = XLColor.Black;
            bottomCell.Style.Border.BottomBorder = XLBorderStyleValues.Medium;
            bottomCell.Style.Border.BottomBorderColor = XLColor.Black;
        }
        for (var row = 1; row <= lastDataRow; row++)
        {
            var leftCell = sheet.Cell(row, 1);
            var rightCell = sheet.Cell(row, MonthlyHeaders.Length);
            leftCell.Style.Border.LeftBorder = XLBorderStyleValues.Medium;
            leftCell.Style.Border.LeftBorderColor = XLColor.Black;
            rightCell.Style.Border.RightBorder = XLBorderStyleValues.Medium;
            rightCell.Style.Border.RightBorderColor = XLColor.Black;
        }

        // Workplace divider, matching the daily worksheet.
        var workplaceColumn = sheet.Range(1, 1, lastDataRow, 1);
        workplaceColumn.Style.Border.RightBorder = XLBorderStyleValues.Medium;
        workplaceColumn.Style.Border.RightBorderColor = XLColor.Black;

        // Total has only its own strong outside frame, without internal vertical lines.
        for (var column = 1; column <= MonthlyHeaders.Length; column++)
        {
            var cell = sheet.Cell(totalRow, column);
            cell.Style.Border.LeftBorder = XLBorderStyleValues.None;
            cell.Style.Border.RightBorder = XLBorderStyleValues.None;
            cell.Style.Border.TopBorder = XLBorderStyleValues.None;
            cell.Style.Border.BottomBorder = XLBorderStyleValues.None;
            cell.Style.Font.Bold = true;
            cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#e9eef5");
            cell.Style.Border.TopBorder = XLBorderStyleValues.Medium;
            cell.Style.Border.BottomBorder = XLBorderStyleValues.Medium;
            cell.Style.Border.TopBorderColor = XLColor.Black;
            cell.Style.Border.BottomBorderColor = XLColor.Black;
        }
        sheet.Cell(totalRow, 1).Style.Border.LeftBorder = XLBorderStyleValues.Medium;
        sheet.Cell(totalRow, 1).Style.Border.LeftBorderColor = XLColor.Black;
        sheet.Cell(totalRow, MonthlyHeaders.Length).Style.Border.RightBorder = XLBorderStyleValues.Medium;
        sheet.Cell(totalRow, MonthlyHeaders.Length).Style.Border.RightBorderColor = XLColor.Black;
        sheet.Cell(totalRow, 1).Style.Fill.BackgroundColor = XLColor.FromHtml("#fce4d6");
        sheet.Cell(totalRow, 9).Style.Fill.BackgroundColor = XLColor.FromHtml("#92d050");

        // Yield is a count, not a percentage.
        sheet.Column(5).Style.NumberFormat.Format = "0.00%";
        sheet.Column(7).Style.NumberFormat.Format = "0.00%";
        sheet.Column(9).Style.NumberFormat.Format = "#,##0";

        sheet.SheetView.FreezeRows(1);
    }

    private static void ApplyMonthlyThresholdFills(IXLWorksheet sheet, int row, decimal difference, decimal scrapPercent)
    {
        ApplyThresholdFill(sheet.Cell(row, 5), Math.Abs(difference),
            value => value < 0.8m ? "#f4cccc" : value >= 1m ? "#92d050" : "#00b0f0");
        ApplyThresholdFill(sheet.Cell(row, 7), Math.Abs(scrapPercent),
            value => value > 0.025m ? "#f4cccc" : value <= 0.015m ? "#92d050" : "#00b0f0");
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
            if (entry.Workplace.Equals("100% Check", StringComparison.OrdinalIgnoreCase))
            {
                sheet.Row(row - 1).Style.Fill.BackgroundColor = XLColor.FromHtml("#ead7ef");
                sheet.Cell(row - 1, 2).Style.Fill.BackgroundColor = XLColor.FromHtml("#fce4d6");
            }
        }
        FormatBody(sheet, row - 1, headers.Length);
        sheet.Column(1).Style.NumberFormat.Format = "dd.mm.yyyy";
        sheet.Column(9).Style.NumberFormat.Format = "dd.mm.yyyy hh:mm";
        sheet.Column(11).Style.NumberFormat.Format = "dd.mm.yyyy hh:mm";
        sheet.Columns().AdjustToContents();
        WriteLegend(sheet, row + 1, headers.Length);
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
        for (var column = 9; column <= 14; column++)
            sheet.Column(column).Style.NumberFormat.Format = "0.00%";
        sheet.Column(2).Width = 28;
        sheet.Column(5).Width = 28;
        WriteLegend(sheet, row + 1, DataHeaders.Length);
        sheet.SheetView.FreezeRows(1);
    }

    private static void WriteTargetsSheet(IXLWorksheet sheet, IReadOnlyList<WorkplaceConfigEntry> workplaceConfig)
    {
        string[] headers = ["Line", "Target Gross OEE", "Gross OEE", "Target Gross Q", "Gross Q", "Target Gross R", "Gross R", "Target Gross A", "Gross A"];
        WriteHeader(sheet, headers);
        var row = 2;
        var configuredNames = workplaceConfig.Select(item => item.WorkplaceName).ToHashSet(StringComparer.OrdinalIgnoreCase);
        foreach (var target in KpiTargets.Where(target => configuredNames.Contains(target.Workplace)))
        {
            WriteValues(sheet, row++, [
                target.Workplace, target.TargetOee, target.GrossOee, target.TargetQ,
                target.GrossQ, target.TargetR, target.GrossR, target.TargetA, target.GrossA
            ]);
        }
        FormatBody(sheet, row - 1, headers.Length);
        sheet.Columns().AdjustToContents();
        sheet.Column(1).Width = 30;
        sheet.Range(2, 2, row - 1, headers.Length).Style.NumberFormat.Format = "0.00%";
        WriteLegend(sheet, row + 1, headers.Length);
        sheet.SheetView.FreezeRows(1);
    }

    private static void AddDailyCellNotes(IXLWorksheet sheet, DateOnly date, IReadOnlyList<CellNote> notes, IReadOnlyList<WorkplaceConfigEntry> workplaceConfig)
    {
        var columns = new Dictionary<string, int>(StringComparer.Ordinal)
        {
            ["targetOutput"] = 2, ["shifts"] = 3, ["partmasters"] = 4,
            ["mesOutput"] = 5, ["difference"] = 6, ["scrap"] = 7,
            ["scrapPercent"] = 8, ["badmark"] = 9, ["grossOee"] = 11,
            ["grossQ"] = 13, ["grossR"] = 15, ["grossA"] = 17
        };

        foreach (var note in notes.Where(item => item.Address.ReportDate == date &&
                     !string.IsNullOrWhiteSpace(item.Address.WorkplaceKey)))
        {
            if (!columns.TryGetValue(note.Address.FieldKey, out var column))
                continue;
            var workplaceIndex = workplaceConfig.ToList().FindIndex(item =>
                item.WorkplaceName.Equals(note.Address.WorkplaceKey, StringComparison.OrdinalIgnoreCase));
            if (workplaceIndex < 0)
                continue;

            AddCellComment(sheet.Cell(workplaceIndex + 3, column), note);
        }
    }

    private static void AddMonthlyCellNotes(IXLWorksheet sheet, IReadOnlyList<CellNote> notes)
    {
        var columns = new Dictionary<string, int>(StringComparer.Ordinal)
        {
            ["targetOutput"] = 2, ["shifts"] = 3, ["mesOutput"] = 4,
            ["difference"] = 5, ["scrap"] = 6, ["scrapPercent"] = 7,
            ["badmark"] = 8, ["yield"] = 9
        };

        foreach (var note in notes.Where(item => item.Address.ReportDate is null &&
                     !string.IsNullOrWhiteSpace(item.Address.WorkplaceKey)))
        {
            if (!columns.TryGetValue(note.Address.FieldKey, out var column))
                continue;
            var lastDataRow = sheet.LastRowUsed()?.RowNumber() ?? 1;
            var row = 1;
            while (row <= lastDataRow &&
                   !string.Equals(sheet.Cell(row, 1).GetString(), note.Address.WorkplaceKey,
                       StringComparison.OrdinalIgnoreCase))
                row++;
            if (row <= lastDataRow)
                AddCellComment(sheet.Cell(row, column), note);
        }
    }

    private static void AddCellComment(IXLCell cell, CellNote note)
    {
        var comment = cell.CreateComment();
        comment.Author = note.UpdatedBy;
        comment.AddText(
            $"{note.Text}\n\nCreated by: {note.CreatedBy} ({note.CreatedAtUtc:yyyy-MM-dd HH:mm} UTC)" +
            $"\nLast updated by: {note.UpdatedBy} ({note.UpdatedAtUtc:yyyy-MM-dd HH:mm} UTC)");
    }

    private static void ApplyDailyRowFormatting(
        IXLWorksheet sheet, int rowIndex, string workplace, MesDailyReportRow? mes,
        ManualEntry? manual, decimal? target, decimal? output, decimal? scrap, KpiTarget? targets)
    {
        var row = sheet.Row(rowIndex);
        var isManual = workplace.Equals("100% Check", StringComparison.OrdinalIgnoreCase);
        var isFieldClient = workplace.Equals("BG Press 1", StringComparison.OrdinalIgnoreCase);
        var noMesShift = mes is null && !isManual && !isFieldClient;

        var dailyRow = sheet.Range(rowIndex, 1, rowIndex, DailyHeaders.Length);
        if (isManual)
            dailyRow.Style.Fill.BackgroundColor = XLColor.FromHtml("#ead7ef");
        else if (noMesShift)
            dailyRow.Style.Fill.BackgroundColor = XLColor.FromHtml("#d9d9d9");
        else if (isFieldClient)
            dailyRow.Style.Fill.BackgroundColor = XLColor.FromHtml("#c6e4f5");

        if (noMesShift)
            return;

        sheet.Cell(rowIndex, 1).Style.Fill.BackgroundColor = XLColor.FromHtml("#fce4d6");

        var difference = target is > 0 && output.HasValue ? output.Value / target.Value : (decimal?)null;
        ApplyThresholdFill(sheet.Cell(rowIndex, 6), difference,
            value => value < 0.8m ? "#f4cccc" : value < 1m ? "#00b0f0" : "#92d050");

        var scrapPercent = output.HasValue || scrap.HasValue
            ? (output.GetValueOrDefault() + scrap.GetValueOrDefault()) > 0
                ? scrap.GetValueOrDefault() / (output.GetValueOrDefault() + scrap.GetValueOrDefault())
                : 0m
            : (decimal?)null;
        ApplyThresholdFill(sheet.Cell(rowIndex, 8), scrapPercent,
            value => value > 0.025m ? "#f4cccc" : value <= 0.015m ? "#92d050" : "#00b0f0");

        if (!isManual && mes is not null)
        {
            var grossOee = mes.GrossOee;
            if (grossOee.HasValue && targets?.TargetOee is > 0)
                sheet.Cell(rowIndex, 11).Style.Fill.BackgroundColor = XLColor.FromHtml(
                    grossOee.Value > targets.TargetOee.Value ? "#92d050" :
                    grossOee.Value < targets.TargetOee.Value * 0.9m ? "#f4cccc" : "#00b0f0");

            if (mes.Q is > 1m)
                sheet.Cell(rowIndex, 13).Style.Fill.BackgroundColor = XLColor.FromHtml("#ffc000");
            if (mes.R is > 1m)
                sheet.Cell(rowIndex, 15).Style.Fill.BackgroundColor = XLColor.FromHtml("#ffc000");
        }
    }

    private static void ApplyThresholdFill(IXLCell cell, decimal? value, Func<decimal, string> colorSelector)
    {
        if (value.HasValue)
            cell.Style.Fill.BackgroundColor = XLColor.FromHtml(colorSelector(value.Value));
    }

    private static void WriteLegend(IXLWorksheet sheet, int startRow, int columns)
    {
        // Four-row layout: status swatches on the left and three KPI threshold
        // scales on the right. Keep the existing worksheet column widths intact.
        var firstRow = startRow;
        var lastColumn = Math.Max(columns, 17);

        var statuses = new (string Label, string Color)[]
        {
            ("MES není zapojen - ruční zápis do tabulky", "#ead7ef"),
            ("MES - zapojen - ruční zapisování do FieldClient", "#c6e4f5"),
            ("Není naplánována směna v MES", "#d9d9d9"),
            ("Součet linek", "#fce4d6")
        };

        for (var index = 0; index < statuses.Length; index++)
        {
            var row = firstRow + index;
            var swatch = sheet.Cell(row, 1);
            swatch.Style.Fill.BackgroundColor = XLColor.FromHtml(statuses[index].Color);
            var label = sheet.Range(row, 2, row, 5);
            label.Merge();
            label.FirstCell().Value = statuses[index].Label;
            label.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        }

        var kpiGroups = new (int Column, string[] Values)[]
        {
            (7, new[] { ">= 100%", "> 80%", "< 80%" }),
            (10, new[] { "<=1,5%", "<=2,5%", ">2,5%" }),
            (13, new[] { ">1", "0,9 - 1", "<0,9" })
        };
        var colors = new[] { "#92d050", "#00b0f0", "#f4cccc" };

        foreach (var group in kpiGroups)
        {
            for (var index = 0; index < group.Values.Length; index++)
            {
                var cell = sheet.Cell(firstRow + index, group.Column);
                cell.Value = group.Values[index];
                cell.Style.Fill.BackgroundColor = XLColor.FromHtml(colors[index]);
                cell.Style.Font.Bold = true;
                cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                cell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            }
        }

        var grossOeeMeaning = sheet.Range(firstRow + 3, 13, firstRow + 3, lastColumn);
        grossOeeMeaning.Merge();
        grossOeeMeaning.FirstCell().Value = "Udává míru naplnění target gross OEE";
        grossOeeMeaning.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

        var legendRange = sheet.Range(firstRow, 1, firstRow + 3, lastColumn);
        legendRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        for (var row = firstRow; row < firstRow + 4; row++)
            sheet.Row(row).Height = 18;
    }

    private static void WriteHeader(IXLWorksheet sheet, IReadOnlyList<string> headers, int row = 1)
    {
        for (var column = 0; column < headers.Count; column++)
            sheet.Cell(row, column + 1).Value = headers[column];
        var header = sheet.Range(row, 1, row, headers.Count);
        header.Style.Font.Bold = true;
        header.Style.Font.FontColor = XLColor.White;
        header.Style.Fill.BackgroundColor = XLColor.FromHtml("#1F4E78");
        header.Style.Alignment.WrapText = true;
        header.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        sheet.Row(row).Height = 32;
        sheet.ShowGridLines = false;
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

    private static void ApplyDailyTableBorders(IXLWorksheet sheet, int lastRow, int totalRow)
    {
        if (lastRow < 2) return;

        var table = sheet.Range(2, 1, lastRow, DailyHeaders.Length);
        table.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
        table.Style.Border.InsideBorderColor = XLColor.FromHtml("#D9D9D9");

        // Workplace is framed from the header row down, never around the date cell.
        var workplaceColumn = sheet.Range(2, 1, lastRow, 1);
        workplaceColumn.Style.Border.LeftBorder = XLBorderStyleValues.Medium;
        workplaceColumn.Style.Border.RightBorder = XLBorderStyleValues.Medium;
        workplaceColumn.Style.Border.LeftBorderColor = XLColor.Black;
        workplaceColumn.Style.Border.RightBorderColor = XLColor.Black;

        // The fixed table ends at Q; keep a strong right edge from the date row to Total.
        var lastColumn = sheet.Range(1, DailyHeaders.Length, totalRow, DailyHeaders.Length);
        lastColumn.Style.Border.RightBorder = XLBorderStyleValues.Medium;
        lastColumn.Style.Border.RightBorderColor = XLColor.Black;

        // Clear every cell edge first: range-level InsideBorder=None does not
        // reliably override borders already assigned to individual cells.
        for (var column = 1; column <= DailyHeaders.Length; column++)
        {
            var cell = sheet.Cell(totalRow, column);
            cell.Style.Border.LeftBorder = XLBorderStyleValues.None;
            cell.Style.Border.RightBorder = XLBorderStyleValues.None;
            cell.Style.Border.TopBorder = XLBorderStyleValues.None;
            cell.Style.Border.BottomBorder = XLBorderStyleValues.None;
        }

        // Draw only the four outer edges of the Total row.
        for (var column = 1; column <= DailyHeaders.Length; column++)
        {
            var cell = sheet.Cell(totalRow, column);
            cell.Style.Border.TopBorder = XLBorderStyleValues.Medium;
            cell.Style.Border.BottomBorder = XLBorderStyleValues.Medium;
            cell.Style.Border.TopBorderColor = XLColor.Black;
            cell.Style.Border.BottomBorderColor = XLColor.Black;
        }
        sheet.Cell(totalRow, 1).Style.Border.LeftBorder = XLBorderStyleValues.Medium;
        sheet.Cell(totalRow, 1).Style.Border.LeftBorderColor = XLColor.Black;
        sheet.Cell(totalRow, DailyHeaders.Length).Style.Border.RightBorder = XLBorderStyleValues.Medium;
        sheet.Cell(totalRow, DailyHeaders.Length).Style.Border.RightBorderColor = XLColor.Black;
    }

    private static void ApplyDailyColumnWidths(IXLWorksheet sheet)
    {
        for (var column = 1; column <= DailyColumnWidths.Length; column++)
            sheet.Column(column).Width = DailyColumnWidths[column - 1];
    }

    private static void FormatBody(IXLWorksheet sheet, int lastRow, int columns, int startRow = 1)
    {
        if (lastRow < startRow) return;
        var range = sheet.Range(startRow, 1, lastRow, columns);
        range.Style.Border.BottomBorder = XLBorderStyleValues.Hair;
        sheet.Columns(1, columns).AdjustToContents(10, 36);
    }
}
