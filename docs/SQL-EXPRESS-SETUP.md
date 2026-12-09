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

The MES connection currently uses the existing SQL Server login `report` on `DBCZMC01`. This is a SQL login, not a Windows identity, so it cannot be used as an IIS application-pool identity. Keep it as a server-side credential for the MES connection only, with the permissions required to execute the approved `dbo.DailyOeeReport` procedure. Confirm with the DBA that it has no write, DDL, `db_datawriter`, or `db_owner` permissions in `ACTIN`; if it currently has broader rights, ask the DBA to reduce them before deployment.

For the local `DailyReport` database, use a separate SQL login dedicated to the application (for example `DailyReportApp`). Map it to a database user in `DailyReport` and add it to `DailyReportAppRole`. Grant no access to `ACTIN` through this login. The app-database connection must target only `DailyReport`; grant `SELECT, INSERT, UPDATE` on `dbo.ManualEntry` and `dbo.CellNote`, and `SELECT, INSERT` on the audit tables. Do not grant audit UPDATE/DELETE.

Run `database/dailyreport-app-role.sql` in `DailyReport` to create and grant the least-privilege role, then add the IIS service account's database user to `DailyReportAppRole` as shown in the script comments. The account can therefore write to the dedicated application database without gaining any write permission in ACTIN. The two connection strings remain separate and the application requires the app-database target to be exactly `DailyReport`.

Configure the IIS application pool identity independently from the SQL logins. A built-in `ApplicationPoolIdentity` can be used if the application connects to SQL Server with SQL authentication; it does not need to be granted a Windows SQL login merely to serve the website. Store the two SQL connection strings as protected server-side configuration, never in source control:

- MES connection: SQL login `report` on `DBCZMC01`, used only by the server-side MES adapter to execute the approved stored procedure. Supply its password through protected server configuration; never put it in Git, browser code, logs, or chat.
- App database connection: a different SQL login (for example `DailyReportApp`) on `localhost\\SQLEXPRESS`, mapped to a user in `DailyReport` and added to `DailyReportAppRole`.

Create the local SQL login and map it only to the `DailyReport` database. Do not map the app login to `ACTIN`. Do not grant the MES login write permissions in `ACTIN`.

## Application connection setting

Set the app-database connection string on the Windows Server as a protected machine-level environment variable or through approved protected configuration. Do not commit it to Git:

```powershell
[Environment]::SetEnvironmentVariable(
  "DailyReportDb__ConnectionString",
  "Server=localhost\SQLEXPRESS;Database=DailyReport;Integrated Security=True;Encrypt=True;TrustServerCertificate=False;Application Name=DailyReport-AppDb;",
  "Machine")
```

For SQL authentication, use `User ID=DailyReportApp;Password=<secret-from-protected-configuration>;` instead of `Integrated Security=True`. Inject the password securely on the server; do not commit it. This requires SQL Server to present a certificate trusted by the server hosting the application. Install/configure that certificate as part of the server setup; do not turn off certificate validation as a general workaround.

The MES connection remains separately configured as `MesReport__ConnectionString` and continues to point to `DBCZMC01` / `ACTIN`.

## Backups and operations

- Configure a daily full backup of `DailyReport` to an approved location that is not the SQL data directory itself.
- Retain backups according to company policy and periodically test a restore to a non-production test database.
- Monitor database size and SQL Express memory/CPU usage.
- Include the database backup in the DailyReport recovery procedure. Backing up the IIS publish folder alone is not sufficient.
- Document SQL Express instance name, service account, backup location, and restore procedure in internal operations documentation. Do not store passwords or secrets there.
