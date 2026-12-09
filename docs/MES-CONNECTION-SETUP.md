# MES SQL Server connection setup

This configures the existing read-only report adapter. It does not configure or enable writes to ACTIN.

## Data path

The API calls only `ACTIN.dbo.DailyOeeReport` as a stored procedure with:
- `@calendar_start` (SQL date, first day of requested month)
- `@calendar_end` (SQL date, last day of requested month)

No arbitrary SQL endpoint is exposed. The production SQL identity must be restricted independently in SQL Server.

## Required deployment configuration

Set the connection string as an environment variable on the machine/container running DailyReport:

PowerShell (temporary for the current shell):
```powershell
$env:MesReport__ConnectionString = "Server=DBCZMC01;Database=ACTIN;Integrated Security=True;Encrypt=True;TrustServerCertificate=False;Application Name=DailyReport;"
$env:MesReport__CommandTimeoutSeconds = "60"
dotnet run --project src/DailyReport.Api
```

The existing MES connection uses SQL Server authentication with the SQL login `report` on `DBCZMC01`. Configure `MesReport__ConnectionString` with `User ID=report;Password=<secret-from-protected-configuration>;` rather than `Integrated Security=True`. Inject the password only on the server through protected configuration or the organization's secret manager. Never commit it to Git or put it in browser code. Confirm with the DBA that `report` can execute `dbo.DailyOeeReport` and cannot write to or alter `ACTIN`.

The app reads the `MesReport` configuration section, so environment variable names use double underscores:
- `MesReport__ConnectionString`
- `MesReport__ProcedureName` (leave the default `dbo.DailyOeeReport`; other values are rejected)
- `MesReport__CommandTimeoutSeconds`

## Least-privilege SQL permissions

The existing SQL login `report` is used for the MES read path. Ask the DBA to verify it has EXECUTE on the approved reporting procedure and no write/DDL permissions. Do not grant additional broad rights. If its permissions need adjustment, the DBA should review the exact current grants before changing them.

```sql
-- DBA verification only; run in ACTIN after selecting the correct database.
SELECT HAS_PERMS_BY_NAME(N'dbo.DailyOeeReport', N'OBJECT', N'EXECUTE') AS CanExecuteDailyOeeReport;
```

Do not grant db_datawriter, db_owner, broad table write permissions, or DDL rights. Check the procedure's ownership chain and dependencies with the DBA; grant any required read permissions narrowly if the ownership chain does not cover them. The application must never use the app-database write identity to connect to ACTIN.

## Verify the connection

1. Start the API in the same network and identity context where it will run.
2. Open `/health` to verify the web process is running. This does not verify SQL connectivity.
3. In the UI choose a month and click **Load report**, or request `GET /api/reports/{year}/{month}`.
4. A successful response should be JSON rows from the procedure. A 503 indicates missing/invalid configuration; a SQL/network/permission error should be diagnosed in the server logs.
5. Compare a known month with the original Excel report, including null values, decimal KPI ratios and workplace order.

## Security checklist before deployment

- Confirm SQL login `report` can execute the approved procedure and cannot write to ACTIN or alter production objects.
- Configure a separate connection string and identity for the DailyReport application database.
- Keep secrets out of Git, logs, browser responses, and source workbook exports.
- Use HTTPS and authenticated access before exposing the app to other users.
- Do not test by running ad-hoc SQL against production.
