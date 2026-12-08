# MES read adapter configuration

The API now has a SQL Server reader that invokes only the approved stored procedure:

- Procedure: `dbo.DailyOeeReport`
- Parameters: `@calendar_start` and `@calendar_end` (SQL `date`)
- Monthly range: first calendar day through last calendar day, inclusive
- Command type: stored procedure; the application does not build arbitrary SQL
- Expected result columns: `PLAN_DATE`, `UNIT_NAME`, `SHIFTS_TARGET`, `SHIFTS_COUNT`, `Partmasters`, `TOTAL_OUTPUT`, `TOTAL_REJECTED`, `TOTAL_BADMARK`, `GROSS_A`, `NET_A`, `R`, `Q`, `GROSS_OEE`, `NET_OEE`

The reader fails closed if any expected column is absent. Nullable numeric values are preserved as null rather than silently converted to zero.

## Configuration

Supply settings from deployment-managed environment variables or a secret store. Example variable names:

- `MesReport__ConnectionString`
- `MesReport__ProcedureName` (must remain exactly `dbo.DailyOeeReport`)
- `MesReport__CommandTimeoutSeconds` (1–300; default 60)

Never put a real connection string or password in the repository, frontend, logs, or issue comments.

## Required SQL permissions

The application login should be a dedicated identity with the minimum permissions required to connect to ACTIN and execute the approved reporting procedure. It must not have INSERT, UPDATE, DELETE, ALTER, CREATE, or other write/DDL permissions on production objects. Validate the effective permissions with the DBA before enabling the connection.

This code-level restriction is defense in depth, not a substitute for SQL Server permission enforcement. No live production connection has been tested by this implementation.
