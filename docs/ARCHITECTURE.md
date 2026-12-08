# Architecture and data boundaries

## System overview

The browser communicates only with the DailyReport backend. The backend is responsible for authentication/authorization, reading MES report data, persisting application-owned edits, coordinating concurrent users, and generating exports.

```text
Browser report grid
  | HTTPS / JSON + SignalR
DailyReport ASP.NET Core
  |-- Read-only connection --> DBCZMC01 / ACTIN / dbo.DailyOeeReport
  |-- Read-write connection --> DailyReport application database
```

## Production MES source (strictly read-only)

- Source database: `ACTIN`
- SQL Server: `DBCZMC01`
- Approved report source: `dbo.DailyOeeReport`
- Procedure parameters: `@calendar_start`, `@calendar_end`
- Expected report fields include date, unit/work center, shift target/count, Partmasters, output, rejected quantity, badmark/scrap, Gross A, Net A, R, Q, Gross OEE, and Net OEE.

The app may execute the approved stored procedure to retrieve report data. It must not issue production DML (`INSERT`, `UPDATE`, `DELETE`, `MERGE`), create/alter/drop production objects, or run arbitrary user-provided SQL. This restriction must be enforced by a dedicated SQL login with only the minimum required execute/read permissions—not merely by application convention. No production credentials are to be committed to Git.

The procedure's output and semantics are the source of truth. Do not silently recalculate or reinterpret its KPI formulas in the UI. If additional calculations are needed, document them and validate against the current workbook.

## Application-owned database

All DailyReport-specific data lives in a separate database/schema controlled by this application, including:

- Manual values and notes that are not returned by the MES procedure
- User identity/permissions (or mappings to the organization's identity provider)
- Record revision/version metadata
- Audit events: user, timestamp, affected field/record, previous and new value
- Optional report settings and saved layout preferences

Never write these app-owned values back into ACTIN.

## Concurrent editing

- Use server-side persistence and optimistic concurrency (record revision or row version) to prevent silent overwrites.
- Autosave should acknowledge successful persistence and clearly show pending, saved, or failed state.
- SignalR broadcasts committed changes to other clients.
- If two users change the same field/version, show a conflict and let the user reload or deliberately resolve it. Do not silently discard either user's edit.
- Keep an audit trail for manual changes.

## UI and export

The report should retain the familiar Excel layout as closely as practical: month/day navigation, daily sheets or equivalent day views, established work-center order, column order, target and KPI columns, formatting/color conventions, and distinct manual-entry areas. A browser grid is the primary editing surface; Excel export should preserve the existing structure and styling where feasible.

## Configuration and deployment

- Keep connection strings and secrets outside source control (environment variables, user secrets for development, or deployment secret manager).
- Use separate SQL identities and connection strings for production MES read-only access and app-database read/write access.
- Deploy inside the organization's network with HTTPS and access control.
- Log application errors and audit events, but never log passwords or secret connection-string values.