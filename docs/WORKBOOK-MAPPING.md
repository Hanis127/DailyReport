# Excel workbook mapping (initial)

## Purpose

Record the existing workbook's visible structure and behavior so the web report can preserve the familiar daily/monthly workflow while replacing fragile multi-user Excel editing. This is an initial mapping from details already described during project setup, **not yet a cell-by-cell inspection** of the uploaded sample files. Exact formulas, coordinates, styles, validations, and macros remain to be verified against the workbooks.

## Known monthly workbook structure

Workbook example: `MES Daily Report - únor 2026 (.xlsm)`

| Sheet | Known role | Verification still needed |
|---|---|---|
| Daily tabs | Daily production reporting | Exact tab naming, row order, columns, formulas, merged cells, editable cells |
| `Měsíční` | Monthly summary/report | Summary formula logic, layout, totals and conditional formatting |
| `Data` | Data used by report | Exact source columns, links to SQL/helper data, formulas and refresh behavior |
| `Ruční_zadání` | Manual data entry | Editable fields, validation, ownership, downstream formula references |
| `nové_targety` | Target values | Effective dates, target lookup rules, manual override behavior |

Known daily row/report measures include work centers, target, shifts, output, difference, scrap, badmark and OEE. Their exact positions and calculation semantics have not yet been confirmed.

## Known helper workbook structure

Workbook example: `MES Daily Data - březen 2026 (.xlsx)`

| Sheet | Known role | Verification still needed |
|---|---|---|
| `OEEReport` | SQL procedure report output | Exact table range, refresh/query configuration, column formats |
| `Data` | Data prepared for the monthly workbook | Transformations, formulas, references and refresh sequence |

The helper workbook refreshes `dbo.DailyOeeReport` in SQL Server `DBCZMC01`, database `ACTIN`. The current integration contract is documented in [MES-DATA-CONTRACT.md](MES-DATA-CONTRACT.md).

Known report fields include date, unit, target, shift count, Partmasters, output, rejected, badmark and Gross A / Net A / R / Q metrics. Exact workbook-specific transformations must be checked before being implemented.

## Web app parity goals

- Keep the report recognizable to existing users: daily rows, work-center grouping, targets, actual output, variance, quality/scrap and OEE.
- Separate source MES values from manual entry and any app-calculated presentation.
- Allow concurrent users to enter data without overwriting one another silently.
- Keep a clear saved/saving/error state and show when another user changed a record.
- Export to Excel with a familiar report layout and comparable number/date formats.
- Preserve the workbook's meaning and calculation behavior; do not infer missing formula logic from column labels alone.

## Inspection checklist

- [ ] Open both sample workbooks and inventory every sheet, including hidden sheets.
- [ ] Record used ranges, headers, row labels and merged cells.
- [ ] Identify formula cells vs manual-entry cells; capture formulas and dependencies.
- [ ] Inspect named ranges, tables, data validation, conditional formatting and print settings.
- [ ] Inspect VBA/macros and refresh connections without exposing stored secrets.
- [ ] Trace how SQL procedure output reaches the monthly report.
- [ ] Compare sample dates in Excel against direct procedure output.
- [ ] Define exact export template and parity tests.

## Safety note

Workbook connection strings or embedded SQL credentials are secrets. Do not copy them into documentation, source control, frontend code, logs or exports. Rotate any credential that has been exposed and configure the app with a dedicated least-privilege read-only SQL identity. Production `ACTIN` must never be modified by this application.
