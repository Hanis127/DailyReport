# DailyReport deployment on Windows Server

This guide targets a Windows Server host on the same trusted network as `DBCZMC01`. The application reads MES data from `ACTIN` through the approved stored procedure and stores editable report data in a separate DailyReport application database.

## Security boundaries

- **Never run DailyReport application database schema scripts against `ACTIN`.** They belong only in the dedicated application database.
- The MES SQL identity must be read-only and granted only the approved stored procedure execution permission (plus narrowly scoped underlying reads if the procedure's ownership chain requires them). Do not grant `db_datawriter`, `db_owner`, or DDL rights.
- Use a separate identity and connection string for the DailyReport application database, with only the permissions needed by its tables.
- Do not place credentials in source control, `appsettings.json`, browser code, logs, or deployment artifacts.
- Keep the server and database connections on the internal network; expose the web UI only through approved internal HTTPS access.

## Web access model

DailyReport is intended for all employees on the trusted internal network. The application does not require Windows sign-in, does not map AD groups, and does not distinguish reader/editor roles. In IIS, enable **Anonymous Authentication** and disable **Windows Authentication** for this site. Restrict access at the network layer instead: internal DNS, firewall rules, HTTPS, and the company's normal network controls.

The SQL identity used by the application is independent of the human browsing the report. It is the IIS application-pool service identity (prefer a dedicated domain service account or gMSA), not a credential supplied by the browser. Do not expose SQL connection details or a database login to clients.

The workbook import endpoint remains loopback-only, so remote browser upload is rejected by design. This local-only restriction is separate from report viewing.

## Recommended hosting

Use IIS with the ASP.NET Core Hosting Bundle matching the application's target .NET runtime. Install the Hosting Bundle on the server, publish the API from a trusted build machine, and deploy the published output to a dedicated directory such as `C:\inetpub\DailyReport`. Do not deploy the source tree or development secrets.

Create an IIS site/application pool dedicated to DailyReport. Use **No Managed Code** for the application pool, set its identity to a dedicated domain service account (or a gMSA where supported), and grant that identity read/execute access to the deployment directory. Configure IIS with Anonymous Authentication enabled and Windows Authentication disabled. Keep the site internal and require HTTPS. Grant write access only to explicitly designated application data/log directories if the deployment requires it. Do not run the app pool as LocalSystem or a domain administrator.

Configure HTTPS with an internal certificate and require authenticated network access according to company policy. Restrict inbound firewall access to the intended internal clients and HTTPS port. Disable public internet exposure unless separately approved and secured.

## SQL Server identity and connection

Prefer Windows Integrated Authentication. Configure the MES connection through environment variables or protected server configuration, for example:

```powershell
[Environment]::SetEnvironmentVariable(
  "MesReport__ConnectionString",
  "Server=DBCZMC01;Database=ACTIN;Integrated Security=True;Encrypt=True;TrustServerCertificate=False;Application Name=DailyReport-MES-Reader;",
  "Machine")
[Environment]::SetEnvironmentVariable("MesReport__CommandTimeoutSeconds", "60", "Machine")
```

The IIS worker process must run as the identity authorized by the DBA on SQL Server. If a gMSA is used, configure the app pool to use it and verify the SQL Server service can authenticate it. Do not weaken certificate validation to work around TLS issues; install/trust the correct SQL Server certificate instead.

The expected MES procedure is fixed in application code/config validation as `dbo.DailyOeeReport`; it receives `@calendar_start` and `@calendar_end` for the selected month. The app should not use ad-hoc SQL against `ACTIN`.

## Application database

Provision a separate database, for example `DailyReport`, on the approved SQL Server instance. Review and run only the scripts under `database/` that are explicitly for the app database, such as the manual-entry and cell-note schema scripts. Confirm each script's database guard and target database before execution. Use a distinct connection setting/identity, `DailyReportDb__ConnectionString`, and grant that identity only the required application-table permissions.

## Publish and deploy

From a build environment with the required .NET SDK:

```powershell
dotnet restore src/DailyReport.Api/DailyReport.Api.csproj
dotnet test tests/DailyReport.Api.Tests/DailyReport.Api.Tests.csproj --configuration Release
dotnet publish src/DailyReport.Api/DailyReport.Api.csproj --configuration Release --output .\publish
```

Copy the published output to the server deployment directory, set protected machine-level configuration, configure the IIS site/application pool, and start the site. Do not copy the repository's source tree or secrets. Keep a backup of the last known-good published directory for rollback.

## Verification checklist

1. Confirm the deployed site is reachable over internal HTTPS without a Windows sign-in prompt and `/health` reports application health.
2. Request `/api/reports/2026/3` (or a suitable test month). This tests the configured MES connection and approved procedure; `/health` alone does not.
3. Compare returned dates, workplace names, and key totals with the approved Excel report for the same month.
4. Confirm the app's editable data endpoints use only the separate DailyReport database.
5. Review SQL permissions and verify the MES identity cannot write to `ACTIN` or alter database objects.
6. Check logs for errors without logging connection strings, credentials, or sensitive report payloads.
7. Verify backup/restore and a documented rollback to the previous published build before production release.

## Current limitations

This document describes the deployment target and configuration. It does not mean the production server, SQL permissions, IIS site, or database connectivity have already been configured or tested. Complete those steps with the server/DBA administrator and validate the deployed endpoint before relying on live MES data.
