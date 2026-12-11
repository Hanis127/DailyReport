# Monthly Excel export

The **Download Excel** action exports the selected report month as one `.xlsx` workbook. It does not depend on importing an older workbook.

The generated workbook contains:
- One daily worksheet for every calendar day in the selected month.
- `Měsíční` with monthly production totals.
- `Ruční_zadání` with every saved manual entry for the month, including the values entered for `100% Check` and their audit attribution metadata.
- `Data` with the raw rows returned by the approved MES report procedure.
- `nové_targety` with the full KPI target reference table used by the report.
- `Legenda` with the row-color meanings used in the report.

Daily worksheets include the 100% Check manual values and the same key row distinctions used by the web report. The workbook uses a formatted header, filters, frozen header rows, and basic number/date formats.

## Data boundaries

MES data is obtained only through the approved read-only `dbo.DailyOeeReport` procedure. Manual entries are read from the separate `DailyReport` application database. The export endpoint performs no database writes and never writes to ACTIN.
