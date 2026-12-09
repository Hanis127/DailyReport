# DailyReport deployment on Windows Server

This guide targets Windows Server 2019 on the same trusted network as `DBCZMC01`. The application reads MES data from `ACTIN` through the approved stored procedure and stores editable report data in a separate DailyReport application database.

## Security boundaries

- **Never run DailyReport application database schema scripts against `ACTIN`.** They belong only in the dedicated application database.
- The existing MES SQL login is `report`. It must be able to execute only the approved reporting procedure (and any narrowly scoped underlying reads required by its ownership chain), but must not write to `ACTIN` or alter production objects. Verify its actual grants with the DBA; if it has broader rights, reduce them before deployment.
- Use a separate connection string for the DailyReport application database, targeting the local SQL Express instance. It may use the same IIS process identity, but its SQL permissions must be limited to the DailyReport database and its tables.
- Do not place credentials in source control, `appsettings.json`, browser code, logs, or deployment artifacts.
- Keep the server and database connections on the internal network; expose the web UI only through approved internal HTTPS access.

## Web access model

DailyReport is intended for all employees on the trusted internal network. The application does not require Windows sign-in, does not map AD groups, and does not distinguish reader/editor roles. In IIS, enable **Anonymous Authentication** and disable **Windows Authentication** for this site. Restrict access at the network layer instead: internal DNS, firewall rules, HTTPS, and the company's normal network controls.

The SQL identity used by the application is independent of the human browsing the report. It is the IIS application-pool service identity (prefer the existing dedicated domain account already authorized for the MES procedure, if company policy permits), not a credential supplied by the browser. The process identity is used by Windows Integrated Authentication for both SQL connections; it needs EXECUTE-only access to the MES procedure and narrowly scoped table permissions in the separate DailyReport database. Audit rows should use a shared actor label such as `internal-user` because the web app does not authenticate individual employees.

The workbook import endpoint remains loopback-only, so remote browser upload is rejected by design. This local-only restriction is separate from report viewing.

## Recommended hosting

Use IIS with the ASP.NET Core Hosting Bundle matching the application's target .NET runtime. Install the Hosting Bundle on the server, publish the API from a trusted build machine, and deploy the published output to a dedicated directory such as `C:\\inetpub\\DailyReport`. Do not deploy the source tree or development secrets.

Create an IIS site/application pool dedicated to DailyReport. Use **No Managed Code** for the application pool, set its identity to the designated domain service account (or a gMSA where supported), and grant that identity read/execute access to the deployment directory. Configure IIS with Anonymous Authentication enabled and Windows Authentication disabled. Keep the site internal and require HTTPS. Grant write access only to explicitly designated application data/log directories if the deployment requires it. Do not run the app pool as LocalSystem or a domain administrator.

Configure HTTPS with an internal certificate and require authenticated network access according to company policy. Restrict inbound firewall access to the intended internal clients and HTTPS port. Disable public internet exposure unless separately approved and secured.

## SQL Server Express application database

SQL Server Express is already installed locally on the Windows Server as the named instance `SQLEXPRESS`. Use that instance with Windows Authentication; do not install a second instance. Confirm the installed SQL Server version and supported OS requirements before production use. Keep the SQL instance local to the server; do not open SQL ports to client workstations. See [docs/SQL-EXPRESS-SETUP.md](SQL-EXPRESS-SETUP.md) for installation, schema, permissions, and backup steps.

## SQL Server identity and connection

The MES connection uses SQL Server authentication with the existing SQL login `report`. Configure the connection through protected server configuration; do not put the password in Git or deployment files. Example with a placeholder (replace only on the server with a secret supplied securely):

```powershell
[Environment]::SetEnvironmentVariable(
  "MesReport__ConnectionString",
  "Server=DBCZMC01;Database=ACTIN;User ID=report;Password=<secret-from-protected-configuration>;Encrypt=True;TrustServerCertificate=False;Application Name=DailyReport-MES-Reader;",
  "Machine")
[Environment]::SetEnvironmentVariable("MesReport__CommandTimeoutSeconds", "60", "Machine")
```

The IIS worker process identity is independent of the SQL login used by the MES connection. Do not use the SQL login as an IIS Windows identity. Do not weaken certificate validation to work around TLS issues; install/trust the correct SQL Server certificate instead.

The expected MES procedure is fixed in application code/config validation as `dbo.DailyOeeReport`; it receives `@calendar_start` and `@calendar_end` for the selected month. The app must not use ad-hoc SQL against `ACTIN`.

The application database connection is configured separately as `DailyReportDb__ConnectionString` and points to `localhost\\\\SQLEXPRESS;Database=DailyReport`. It must never point to `ACTIN`. See [docs/SQL-EXPRESS-SETUP.md](SQL-EXPRESS-SETUP.md) for the exact setting and database grants.

## Publish and deploy

From a build environment with the required .NET SDK:

```powershell
dotnet restore src/DailyReport.Api/DailyReport.Api.csproj
dotnet test tests/DailyReport.Api.Tests/DailyReport.Api.Tests.csproj --configuration Release
dotnet publish src/DailyReport.Api/DailyReport.Api.csproj --configuration Release --output .\\publish
```

Copy the published output to the server deployment directory, set protected machine-level configuration, configure the IIS site/application pool, and start the site. Do not copy the repository's source tree or secrets. Keep a backup of the last known-good published directory for rollback.

## Verification checklist

1. Confirm the deployed site is reachable over internal HTTPS without a Windows sign-in prompt and `/health` reports application health.
2. Request `/api/reports/2026/3` (or a suitable test month). This tests the configured MES connection and approved procedure; `/health` alone does not.
3. Compare returned dates, workplace names, and key totals with the approved Excel report for the same month.
4. Confirm the app's editable data endpoints use only the separate local DailyReport database.
5. Review SQL permissions and verify the MES identity cannot write to `ACTIN` or alter database objects.
6. Check logs for errors without logging connection strings, credentials, or sensitive report payloads.
7. Verify backup/restore and a documented rollback to the previous published build before production release.

## Report input API

The API exposes the following app-database endpoints:

- `GET /api/manual-entries/{date}/{workplace}` — read one manual entry (404 when absent).
- `PUT /api/manual-entries/{date}/{workplace}` — create/update a manual entry with optimistic revision checking; returns 409 on a revision conflict.
- `GET /api/cell-notes/{year}/{month}` — list notes for one report month.
- `PUT /api/cell-notes` — create/update a cell note with optimistic revision checking; returns 409 on a revision conflict.

Because the current web app intentionally has no user authentication, writes are attributed to the shared actor `internal-user`. This is not an individual-user audit identity. Both stores enforce that their connection string targets only the dedicated `DailyReport` database.

## Current limitations

This document describes the deployment target and configuration. It does not mean SQL Express, the production server, IIS site, or database connectivity have already been configured or tested. Complete those steps with the server/DBA administrator and validate the deployed endpoint before relying on live MES data.
