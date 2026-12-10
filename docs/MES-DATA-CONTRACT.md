# MES report data contract

## Source

DailyReport reads its production figures from the existing SQL Server stored procedure `dbo.DailyOeeReport` in database `ACTIN` on `DBCZMC01`. The procedure accepts a calendar start and end date/time and returns a report grouped by planned date and unit/work center.

## Returned fields

| Field | Meaning in report |
|---|---|
| `PLAN_DATE` | Planned/report date |
| `UNIT_NAME` | Work center / unit label |
| `SHIFTS_TARGET` | Planned shift target |
| `SHIFTS_COUNT` | Count of shifts represented |
| `Partmasters` | Partmaster/reference data returned by the procedure as text (`nvarchar`); preserve labels, delimiters, and nulls without numeric conversion |
| `TOTAL_OUTPUT` | Output quantity as calculated by the procedure |
| `TOTAL_REJECTED` | Rejected quantity |
| `TOTAL_BADMARK` | Scrap/badmark quantity |
| `Gross A` | Gross availability metric |
| `Net A` | Net availability metric |
| `R` | Performance metric |
| `Q` | Quality metric |
| `Gross OEE` | Gross OEE result |
| `Net OEE` | Net OEE result |

The exact SQL result metadata and workbook presentation must be confirmed during implementation before fixing DTO types or formatting. In particular, preserve nulls and numeric precision until display rules are verified.

## Integration rules

1. Invoke only `dbo.DailyOeeReport` with parameterized start/end values.
2. Do not copy the procedure's internal query into the application or independently recompute its KPIs without an approved parity test.
3. Keep the report's returned field names/semantics represented in a typed backend contract; translate names for the UI in a separate mapping layer.
4. Preserve source values as read-only MES data. User-entered adjustments are separate app-owned records and must be clearly distinguished in the UI and export.
5. The production database connection must be configured with a dedicated least-privilege identity. The app must not contain credentials in code or repository files.
6. Add automated tests around date-range parameters, null handling, decimal precision, and mapping of each result column.

## Validation against Excel

Before implementation is considered data-compatible, compare procedure output with the helper workbook's `OEEReport`/`Data` sheets and the monthly report's `Data` sheet for the same date range. Any mismatch must be investigated and documented, not silently compensated in the frontend.