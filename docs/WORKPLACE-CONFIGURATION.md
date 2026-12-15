# Workplace visibility and historical divisions

## Purpose

The application-owned `DailyReport` database is the source of truth for which Workplace are included in a report period, which historical Division each Workplace belongs to, and the display order. The MES source remains strictly read-only. The application does not discover or automatically insert unknown Workplace names.

## Tables

- `dbo.WorkplaceConfig`: one row per known Workplace, with inclusive `VisibleFrom` and optional inclusive `VisibleTo` dates. These are the earliest and latest known bounds for the Workplace, not a substitute for its detailed history. `IsEnabled = 0` disables the Workplace for all periods without deleting its history.
- `dbo.WorkplaceDivisionHistory`: date-ranged presence, Division assignments, and display ordering. Each row means the Workplace is present in the report for that validity period. `ValidFrom` and `ValidTo` are inclusive. `DivisionName` may be null for historical periods that had one ungrouped list. `DivisionOrder` controls the order of Division headings and `WorkplaceOrder` controls the order of Workplace within that layout. Adjacent ranges are allowed; overlapping ranges for the same Workplace are rejected by a database trigger.

A Workplace may have multiple history rows, for example:

| Workplace | Division | ValidFrom | ValidTo |
|---|---|---|---|
| Press 1 | MP | 2026-01-01 | 2026-11-30 |
| Press 1 | BG | 2026-12-01 | NULL |

A period with no matching history row means that Workplace is not included in that report period, even if its overall `WorkplaceConfig` bounds cover the date. This supports temporary disappearance and later reappearance.

## Visibility and lookup rules

A Workplace is eligible for a report date when all of the following are true:

- `IsEnabled = 1`
- The date is within the `WorkplaceConfig.VisibleFrom/VisibleTo` bounds.
- A `WorkplaceDivisionHistory` row exists for the Workplace whose inclusive validity range contains the report date.

For daily sheets, resolve Division and display order against the individual report date. For a monthly summary, resolve them as of the first day of the selected month. Layout periods should therefore begin on the first day of a month when the entire monthly summary is expected to use one grouping. A null `DivisionName` means render one continuous list without Division headings.

The API/export implementation uses one shared SQL configuration reader so the browser report and Excel workbook cannot diverge. The API exposes the selected month's configuration at `/api/workplaces/{year}/{month}`. The report endpoint filters MES rows to configured names and returns them in configured order; the browser uses the same response for daily/monthly rows, search, and target list. Excel daily, monthly, Data, and target sheets use the same configured Workplace list and order. Unknown MES Workplace names remain excluded until explicitly configured.

## Historical seed data

`database/workplace-configuration-seed.sql` inserts the supplied historical layouts and can be run repeatedly (it upserts by Workplace name and history start date). It contains 60 Workplace names and 619 Workplace history periods across the supplied layouts.

The source material covers May 2015 through December 2026, plus the stated future layout from January 2027 onward. January-April 2015 has no supplied Workplace layout. The missing period 2022-10-01 through 2023-09-30 intentionally reuses the last known layout from 2022-03-01 through 2022-09-30, as explicitly confirmed. The January 2027 layout places all listed Workplace in Division BG.

The latest supplied periods determine the final visibility dates: Press 4 is last present through 2026-03-31, Press 2 remains present through 2026-05-31, and Press 5 remains present through 2026-12-31. The 2026-04 and 2026-06 layouts therefore take precedence over any earlier informal assumption that Press 2 and Press 5 ended in March 2026. The January 2027 BG layout contains 17 Workplace entries.

Names with different punctuation in the source material, such as `Six Point` and `Six-Point`, are retained as separate configured names until their underlying MES `UNIT_NAME` values can be verified. Differences in repeated whitespace and capitalization are normalized for the seed data.

## Manual SQL administration

Administrators maintain both tables directly in the `DailyReport` database. Do not insert or update anything in `DBCZMC01.ACTIN`.

Deployment order:

1. Run `database/workplace-configuration-schema.sql` while connected to the dedicated `DailyReport` database on the application SQL Server.
2. Run `database/workplace-configuration-seed.sql` in the same database.
3. Review the seed script's final result sets and confirm the Workplace names, divisions, order, and dates.
4. Run `database/dailyreport-app-role.sql` to grant the runtime role read access.

Both Workplace SQL scripts check `DB_NAME()` and refuse to run outside `DailyReport`. They create or update only application-owned configuration. They never access or modify `DBCZMC01.ACTIN`.

The seed script sets configured bounds from the earliest and latest supplied appearance. The detailed history rows determine the exact periods of presence, so temporary gaps remain hidden rather than being filled automatically.
