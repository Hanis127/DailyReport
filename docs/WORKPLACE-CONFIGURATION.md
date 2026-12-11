# Workplace visibility and historical divisions

## Purpose

The application-owned `DailyReport` database is the source of truth for which Workplace are included in a report period and which historical Division each Workplace belongs to.

The MES source remains strictly read-only. The application does not discover or automatically insert unknown Workplace names. Only explicitly configured Workplace are eligible for the report.

## Tables

- `dbo.WorkplaceConfig`: one row per known Workplace, with inclusive `VisibleFrom` and optional inclusive `VisibleTo` dates. `IsEnabled = 0` disables the Workplace for all periods without deleting its history.
- `dbo.WorkplaceDivisionHistory`: time-ranged Division assignments for a Workplace. `ValidFrom` and `ValidTo` are inclusive. Adjacent ranges are allowed; overlapping ranges for the same Workplace are rejected by a database trigger.

A Workplace may have multiple Division history rows, for example:

| Workplace | Division | ValidFrom | ValidTo |
|---|---|---|---|
| Press 1 | MP | 2026-01-01 | 2026-11-30 |
| Press 1 | BG | 2026-12-01 | NULL |

This means historical reports through November 2026 use MP, while December 2026 onward uses BG.

## Visibility rule

A Workplace is eligible for a selected calendar month when:

- `IsEnabled = 1`
- `VisibleFrom` is on or before the last day of the selected month
- `VisibleTo` is null or on/after the first day of the selected month

The visibility dates are inclusive. A Workplace ending on 2026-03-31 is included in March and excluded from April.

## Division rule

Division assignments use inclusive validity dates. For daily sheets, the Division should be resolved against the individual report date. For a monthly summary, resolve the Division as of the first day of the selected month; operational reorganizations should therefore be recorded on the first day of a month when the entire monthly summary is expected to use one grouping.

The API/export implementation must use one shared configuration/read model so the browser report and Excel workbook cannot diverge.

## Manual SQL administration

Administrators maintain both tables directly in the `DailyReport` database. Do not insert or update anything in `DBCZMC01.ACTIN`.

No initial seed data is included in the schema script. The real Workplace list, visibility dates, and historical Division assignments must be verified before inserting configuration rows. In particular, do not infer historical Division membership from KPI target rows.

## Deployment

Run `database/workplace-configuration-schema.sql` while connected to the dedicated `DailyReport` database on the application SQL Server. The script checks `DB_NAME()` and refuses to run in another database. It creates only the two configuration tables, indexes, constraints, and the overlap-prevention trigger.
