# SQL Server Express setup for DailyReport

## Decision

Use **SQL Server 2025 Express** on the same Windows Server 2019 machine that hosts the DailyReport IIS site. This is a separate SQL Server instance and a separate application database; it does not replace or modify `DBCZMC01\ACTIN`.

SQL Server Express is a free edition suitable for small server applications. Confirm the installed SQL Server version and its supported operating-system requirements on the server before production use. DailyReport's own data (manual values, cell notes, audit history) should be small.

Official Microsoft references:
- [SQL Server hardware and software requirements](https://learn.microsoft.com/en-us/sql/sql-server/install/hardware-and-software-requirements-for-installing-sql-server?view=sql-server-ver17)
- [SQL Server Express editions and limits](https://learn.microsoft.com/en-us/sql/sql-server/editions-and-components-of-sql-server-latest?view=sql-server-ver17)
- [Microsoft SQL Server licensing guidance](https://www.microsoft.com/licensing/guidance/sql)

## Installation target

The Database Engine is already installed. Use the existing named instance `SQLEXPRESS`; do not install another instance.

During setup:
1. Select a new standalone SQL Server installation.
2. Select SQL Server Express and Database Engine Services.
3. Use the named instance `SQLEXPRESS`.
4. Use Windows Authentication mode; do not enable SQL logins unless company policy requires them.
5. Add the designated DailyReport service account (the identity configured for the IIS application pool) as a SQL Server administrator during initial provisioning, or have a DBA create the database and grant the required database permissions.
6. After installation, install current SQL Server updates and SQL Server Management Studio (SSMS) separately if needed for administration.
7. Keep SQL Server network access local to the host. The web application and database run on the same server, so do not open TCP 1433 or the SQL Browser service to the corporate network for DailyReport.

Do not install SQL Server Express on `DBCZMC01` as part of this plan. Do not change the existing production SQL Server instance.

## Create the application database

Using SSMS while connected to `localhost\SQLEXPRESS`, create a database named `DailyReport`. Use the default data/log locations unless the server storage policy specifies dedicated locations.

Then select the new `DailyReport` database and execute, in order:
1. `database/app-database-schema.sql`
2. `database/cell-notes-schema.sql`
3. `database/dailyreport-app-role.sql` to create the least-privilege runtime role

After creation, select `DailyReport` in SSMS and execute all three schema/role scripts there. **Never run these scripts in `ACTIN`, on `DBCZMC01`, or in any MES database.** The cell-note script includes an explicit ACTIN guard; the manual-entry script relies on operator selection and its header warning.

## Runtime permissions

The IIS application pool runs under the designated domain service account. Windows Integrated Authentication can use that same process identity for both database connections:

- On `DBCZMC01.ACTIN`: the existing MES account gets only the approved `EXECUTE` permission on `dbo.DailyOeeReport` (plus narrowly scoped reads only if the procedure's ownership chain requires them). No write, DDL, `db_datawriter`, or `db_owner` permissions.
- On the local `DailyReport` database: map that Windows account to a database user and grant the application permissions only on its own tables. Grant `SELECT, INSERT, UPDATE` on `dbo.ManualEntry` and `dbo.CellNote`; grant `SELECT, INSERT` on `dbo.ManualEntryAudit` and `dbo.CellNoteAudit`. Do not grant audit UPDATE/DELETE.

Run `database/dailyreport-app-role.sql` in `DailyReport` to create and grant the least-privilege role, then add the IIS service account's database user to `DailyReportAppRole` as shown in the script comments. The account can therefore write to the dedicated application database without gaining any write permission in ACTIN. The two connection strings remain separate and the application requires the app-database target to be exactly `DailyReport`.

Before configuring the site, set the IIS application pool identity to the existing domain service account that is authorized to execute the MES procedure. Do not leave it as `ApplicationPoolIdentity` if SQL access relies on Windows Integrated Authentication. On the SQL Express instance, a DBA must create a Windows login for that account (in `master`, for example `CREATE LOGIN [DOMAIN\\service-account] FROM WINDOWS;`). Then, in the `DailyReport` database, create its database user (for example `CREATE USER [DOMAIN\\service-account] FOR LOGIN [DOMAIN\\service-account];`) and add that user to `DailyReportAppRole` (`ALTER ROLE [DailyReportAppRole] ADD MEMBER [DOMAIN\\service-account];`). Replace the example principal with the exact existing account name. Do not grant that account any write permissions in `ACTIN`.

If company policy requires different identities for MES and app-database access, the hosting design must be adjusted before deployment; a single IIS worker process using Integrated Security naturally authenticates as its process identity for both connections.

## Application connection setting

Set the app-database connection string on the Windows Server as a protected machine-level environment variable or through approved protected configuration. Do not commit it to Git:

```powershell
[Environment]::SetEnvironmentVariable(
  "DailyReportDb__ConnectionString",
  "Server=localhost\SQLEXPRESS;Database=DailyReport;Integrated Security=True;Encrypt=True;TrustServerCertificate=False;Application Name=DailyReport-AppDb;",
  "Machine")
```

This requires SQL Server to present a certificate trusted by the server hosting the application. Install/configure that certificate as part of the server setup; do not turn off certificate validation as a general workaround.

The MES connection remains separately configured as `MesReport__ConnectionString` and continues to point to `DBCZMC01` / `ACTIN`.

## Backups and operations

- Configure a daily full backup of `DailyReport` to an approved location that is not the SQL data directory itself.
- Retain backups according to company policy and periodically test a restore to a non-production test database.
- Monitor database size and SQL Express memory/CPU usage.
- Include the database backup in the DailyReport recovery procedure. Backing up the IIS publish folder alone is not sufficient.
- Document SQL Express instance name, service account, backup location, and restore procedure in internal operations documentation. Do not store passwords or secrets there.
