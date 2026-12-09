# Workbook sheet navigation

The browser report now follows the workbook's sheet-oriented navigation model.

## Sheet strip

The sheet strip is rendered below the report grid, in the familiar position of Excel's worksheet tabs. For the selected calendar month it creates one tab for every calendar date, including days with no MES records, followed by:

- `Měsíční` — monthly workplace summary.
- `Ruční_zadání` — reserved for app-owned manual entry.
- `Data` — read-only rows returned by the approved MES procedure.
- `nové_targety` — reserved for workplace KPI targets.

Saturday and Sunday tabs are highlighted blue. The selected sheet is visually emphasized. The strip scrolls horizontally when the month and auxiliary tabs do not fit.

## Current behavior and boundaries

- Daily tabs show MES rows for the selected date. A date without MES records remains selectable and displays an empty-state message.
- `Měsíční` shows the current provisional monthly aggregation.
- `Data` exposes the MES procedure result for inspection and remains read-only.
- `Ruční_zadání` and `nové_targety` currently explain that their backing app-database workflows are not connected. They do not accept edits yet.
- Target columns and manual-entry values remain blank until their sources and authenticated persistence endpoints are connected.
- This UI change does not add any write path to production ACTIN. Production remains strictly read-only.

## Remaining workbook parity

The sheet navigation is only the navigation layer. Further work is still required for the Excel row groups and subtotal lines (including MP/BG/HB/TB groupings), imported target values, manual-entry persistence, exact KPI formulas/formatting, and workbook export.
