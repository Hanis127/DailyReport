# Workbook inspection — March 2026 sample

Inspected the uploaded files:

- `MES_Daily_Data_2026_03(1).xlsx`
- `MES_Daily_report_2026_02 - kopie(1).xlsm`

## Important date/name mismatch

The report workbook filename says February 2026, but the inspected daily tabs run from `01.03.2026` through `31.03.2026`; the March data workbook also contains March rows in `OEEReport`. Treat the workbook's actual date cells/sheet names as authoritative and confirm naming convention with the report owner.

## Data workbook: MES_Daily_Data_2026_03

### `OEEReport`

- 777 used rows including header; 15 columns.
- Row 1 headers:
  `PLAN_DATE`, `UNIT_NAME`, `SHIFTS_TARGET`, `SHIFTS_COUNT`, `Partmasters`, `TOTAL_OUTPUT`, `TOTAL_REJECTED`, `TOTAL_BADMARK`, `GROSS_A`, `NET_A`, `R`, `Q`, `GROSS_OEE`, `NET_OEE`, `Sloupec1`.
- Sample data begins on row 2; March 2, 2026 appears in the first records.
- `Sloupec1` is an Excel helper formula using `TEXT(PLAN_DATE,"mmmm")`.

### `Data`

- 7,327 used rows including header; 14 columns.
- Same 14 report fields as `OEEReport`, without the helper `Sloupec1`.
- Sample records begin January 5, 2026 and continue through the populated range.
- Both sheets are visible; no worksheet autofilter was configured in the inspected workbook.

## Report workbook: daily report sheets

- Contains 31 day sheets named `01.03.2026` through `31.03.2026`, plus `Měsíční`, `Ruční_zadání`, `Data`, and `nové_targety`.
- Each daily sheet is 91 rows × 22 columns, with freeze pane `B3`.
- Cell A1 is the report date.
- Main report header is row 2, columns A:Q:
  1. Workplace
  2. Target OK pcs
  3. Sh.
  4. Part No.
  5. MES OK pcs.
  6. Difference OK
  7. Scrap
  8. Scrap %
  9. Badmark
  10. Target Gross OEE
  11. Gross OEE
  12. Target Gross Q
  13. Gross Q
  14. Target Gross R
  15. Gross R
  16. Target Gross A
  17. Gross A
- Additional columns R:V are present in the sheet dimensions; their meaning needs further inspection before reproducing.
- Rows 4 onward list workplace-level entries, with MP summary rows interspersed (e.g. row 3 and row 12).
- Row-level MES lookup formulas use date + workplace as a composite key and look up the `Data` sheet columns A:F.
- Target KPI values are looked up from `nové_targety` by workplace name.

### Daily formulas observed

- Difference OK: `MES OK pcs. / Target OK pcs`, with error fallback 0.
- Scrap %: `Scrap / (Scrap + MES OK pcs.)`, with error fallback 0.
- MES data lookup displays `Není naplanována směna v MES` when no matching row is found.
- Target Gross OEE, Q, R, A are read from `nové_targety`; actual Gross OEE/Q/R/A are derived from the MES data sheet.
- Preserve the exact Excel calculation and display semantics during initial parity work; do not silently substitute new KPI definitions.

## Monthly summary: `Měsíční`

- 62 rows × 9 columns.
- Row 2 headers:
  `Workplace`, `Target OK pcs`, `Sh.`, `MES OK pcs.`, `Difference OK`, `Scrap`, `Scrap %`, `Badmark`, `Yield`.
- Row 3 is MP summary; work centers follow in rows 4 onward.
- Difference OK is computed as MES OK divided by target, with error fallback 0.
- Scrap % is Scrap divided by Scrap + MES OK, with error fallback 0.
- The daily sheet structure and monthly summary need a side-by-side visual parity check during export implementation.

## Manual-entry sheet: `Ruční_zadání`

- 187 rows × 12 columns; autofilter A1:H187; freeze pane A157.
- Row 1 columns A:H:
  `INDEX`, `Datum`, `Linka`, `Cíl`, `Počet směn`, `Vyrobeno`, `Zmetky`, `Badmark`.
- Manual value columns are D:H (target, shift count, produced, rejects, badmark); B/C provide date and line.
- Rows 2:187 contain recurring date/line formulas, plus conditional formulas for the final entries.
- This sheet contains manually entered source values and should become a first-class app-owned editable dataset with user attribution, validation, audit history, and concurrency protection—not be written into ACTIN.

## Target KPI sheet: `nové_targety`

- 64 rows × 10 columns; row 2 headers A:I:
  `Line`, `Target Gross OEE`, `Gross OEE`, `Target Gross Q`, `Gross Q`, `Target Gross R`, `Gross R`, `Target Gross A`, `Gross A`.
- Rows 3 onward provide line-specific target and actual KPI values used by daily report formulas.
- Must determine whether values are maintained by report owners and how updates are approved before implementing editing.

## Follow-up verification

- Inspect columns R:V and all row groups/MP summary ranges in daily sheets.
- Inspect formulas and data validation across all manual-entry rows, not just sample rows.
- Verify VBA/macros, external links, workbook connections, named ranges, hidden names, and any refresh behavior in the XLSM file.
- Confirm the February filename vs March dates discrepancy.
- Establish exact allowed manual fields, roles, and whether `nové_targety` is editable or read-only in the web app.
- Compare generated Excel export visually and numerically with this sample.
