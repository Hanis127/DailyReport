# Monthly Excel export

The **Download Excel** action exports the selected report month as one `.xlsx` workbook. It does not depend on importing an older workbook.

The generated workbook contains:
- One daily worksheet for every calendar day in the selected month.
- `Měsíční` with monthly production totals.
- `Ruční_zadání` with every saved manual entry for the month, including the values entered for `100% Check` and their audit attribution metadata.
- `Data` with the raw rows returned by the approved MES report procedure.
- `nové_targety` with the full KPI target reference table used by the report.

Every worksheet includes the color legend below its data instead of placing it on a separate final sheet. Daily sheets use the same row colors and cell-level KPI thresholds as the web report. Saturday and Sunday worksheets have blue Excel sheet tabs. Saved cell notes are exported as native Excel cell comments on the matching daily or monthly cells, including note text, creator, and last editor/timestamp. The workbook also uses formatted headers, filters, frozen header rows, and number/date formats.

## Data boundaries

MES data is obtained only through the approved read-only `dbo.DailyOeeReport` procedure. Manual entries are read from the separate `DailyReport` application database. The export endpoint performs no database writes and never writes to ACTIN.
