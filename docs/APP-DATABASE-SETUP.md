# Application database setup

This schema is for a dedicated database owned by DailyReport, separate from the MES source.

## Hard safety boundary

- Do **not** run `database/app-database-schema.sql` against `DBCZMC01`, `ACTIN`, or any production MES database.
- Provision a separate database (for example `DailyReport`) through the DBA-approved process, then execute this script only in that database.
- `database/app-database-schema.sql` creates the app's manual-entry and audit tables. `database/cell-notes-schema.sql` creates cell-note and cell-note audit tables; run it only after confirming the dedicated DailyReport database is selected. It contains no connection credentials and does not create or alter any MES objects.
- The runtime application should use two distinct connection strings and SQL identities: a least-privilege read-only identity for the approved MES reporting procedure, and a write-capable identity restricted to the DailyReport database.
- The runtime identity should not be allowed to update/delete audit rows. Grant permissions separately during deployment; the schema script intentionally does not grant cross-database access.

## Tables

- `dbo.ManualEntry`: one record per report date + workplace, nullable workbook manual fields, monotonically increasing revision, creator and updater identity/timestamps.
- `dbo.ManualEntryAudit`: append-only snapshots of previous and new values, operation, revision and actor, indexed by report key and newest audit id.
- `dbo.CellNote`: one note per semantic report cell, with revision and creator/updater metadata. Its unique key uses normalized computed columns so nullable address components do not permit duplicate logical addresses.
- `dbo.CellNoteAudit`: append-only previous/new note text snapshots, operation, revision and actor.

The schema is an initial persistence foundation. The transactional store must still enforce create-only vs expected-revision update semantics, increment revisions, derive actor identity from authenticated server context, and write the entry plus audit snapshot atomically. Do not expose write endpoints until authentication and authorization are in place.

## Deployment checklist

1. Ask the DBA to create a dedicated DailyReport database and service identity.
2. Execute the schema script only in that app database.
3. Grant the runtime identity the minimum app-database permissions; deny audit UPDATE/DELETE.
4. Configure app database connection secret outside source control.
5. Separately provision and verify the MES identity has only the required execute/read permissions for `dbo.DailyOeeReport`.
6. Confirm the two connection strings target different databases before enabling the app.
