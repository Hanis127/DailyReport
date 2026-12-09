# Application database setup

This schema is for a dedicated database owned by DailyReport, separate from the MES source.

## Hard safety boundary

- Do **not** run `database/app-database-schema.sql` against `DBCZMC01`, `ACTIN`, or any production MES database.
- Provision a separate database named `DailyReport` on the local SQL Server Express instance (instance: `localhost\\SQLEXPRESS`) on the Windows Server hosting the app.
- Execute `database/app-database-schema.sql` and then `database/cell-notes-schema.sql` only after confirming the selected database is `DailyReport`.
- The runtime application uses two distinct connection strings: a read-only MES connection to the approved stored procedure, and a write-capable connection to the local DailyReport database.
- Both application stores require the connection string's initial catalog to be exactly `DailyReport`; they reject any other database, including `ACTIN`. The MES adapter calls only the approved procedure and must remain read-only.
- The runtime identity must not be allowed to update/delete audit rows. Grant permissions separately during deployment; the schema scripts intentionally do not grant cross-database access.

## Tables

- `dbo.ManualEntry`: one record per report date + workplace, nullable workbook manual fields, monotonically increasing revision, creator and updater identity/timestamps.
- `dbo.ManualEntryAudit`: append-only snapshots of previous and new values, operation, revision and actor, indexed by report key and newest audit id.
- `dbo.CellNote`: one note per semantic report cell, with revision and creator/updater metadata. Its unique index covers the original nullable address columns directly; matching NULL key values are treated as equal for uniqueness, so duplicate logical addresses are prevented without computed columns.
- `dbo.CellNoteAudit`: append-only previous/new note text snapshots, operation, revision and actor.

Because the web UI is intentionally open to employees on the internal network without individual sign-in, the application cannot reliably identify the human who made a change. Until a separate identity mechanism is approved, audit attribution must use a clear shared actor label (for example `internal-user`), not a fabricated Windows username. The IIS process identity is used only for SQL connectivity and is not the human editor.

The transactional stores enforce create-only vs expected-revision update semantics, increment revisions, and write the entry plus audit snapshot atomically. Do not expose write endpoints until their API validation, concurrency behavior, and no-auth actor handling have been tested.

## Configure and verify the SQL connection

After creating the `DailyReportApp` SQL login and mapping it to `DailyReportAppRole`:

1. On the Windows Server, set the machine-level environment variable `DailyReportDb__ConnectionString`. Use SQL authentication and keep the password private:

   ```powershell
[Environment]::SetEnvironmentVariable(
  "DailyReportDb__ConnectionString",
  "Server=localhost\\SQLEXPRESS;Database=DailyReport;User ID=DailyReportApp;Password=<ENTER-SECRET-LOCALLY>;Encrypt=True;TrustServerCertificate=True;Application Name=DailyReport-AppDb;",
  "Machine")
```

   Replace the placeholder locally with the password you set in SSMS. Do not send it to ChatGPT or commit it. `TrustServerCertificate=True` is shown only as a temporary internal-instance bootstrap if SQL Express uses its default self-signed certificate; prefer installing a trusted SQL Server certificate and setting it to `False` for production.
2. Restart/recycle the DailyReport IIS application pool (or restart the app process) so it reads the new environment variable.
3. Request `/health/database` from the server or an internal browser. HTTP 200 with `Healthy` confirms that the app can log in and that all four required tables exist. An unhealthy response intentionally hides SQL details; inspect server-side logs or verify the login mapping and password in SSMS.
4. Keep `/health` as the basic process check; it does not test SQL connectivity.

The app login must be mapped only to `DailyReport` and must not be granted access to `ACTIN`. The separate MES login `report` is configured only in `MesReport__ConnectionString`.

## Deployment checklist

1. Use the installed SQL Server Express instance `localhost\\SQLEXPRESS` and create a separate `DailyReport` database with `database/create-dailyreport-database.sql`. See [SQL Express setup](SQL-EXPRESS-SETUP.md).
2. Execute the app schema scripts only in the `DailyReport` database, in this order: `app-database-schema.sql`, `cell-notes-schema.sql`, then `dailyreport-app-role.sql`.
3. On `localhost\\SQLEXPRESS`, create a separate SQL Server login named `DailyReportApp` (SQL Server Authentication) with a strong unique password.
4. Map that login to a database user named `DailyReportApp` in `DailyReport` and add it to `DailyReportAppRole`; do not map it to `ACTIN`. The role grants table-level access and denies audit UPDATE/DELETE.
5. Configure `DailyReportDb__ConnectionString` outside source control using `User ID=DailyReportApp` and the protected password, targeting only `DailyReport`.
6. Separately verify that the MES SQL login `report` can execute the approved `dbo.DailyOeeReport` procedure and cannot write to or alter production objects.
7. Configure scheduled backups and test restore of the app database.
