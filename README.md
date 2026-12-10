# DailyReport

Internal web application to replace the Excel-based MES Daily Report workflow.

## Goals

- Preserve the familiar Excel report structure, column order, work-center ordering, targets, KPIs, and manual-entry workflow.
- Allow multiple users to view and edit the report concurrently from a browser.
- Save changes centrally with autosave, conflict handling, and an audit trail.
- Keep production MES data sourced from the existing SQL Server reporting procedure.
- Export a report to Excel with a layout close to the current workbook.

## Non-negotiable data boundary

The production `ACTIN` database on `DBCZMC01` is **read-only for this application**. The app must only read data exposed by the approved reporting procedure (`dbo.DailyOeeReport`). It must never insert, update, delete, or otherwise mutate production MES data. Manual entries and app-specific changes belong in a separate application-owned database.

Production access must use a dedicated least-privilege SQL identity. Do not store credentials in source control, frontend code, logs, or configuration committed to the repository.

## Proposed technology

- ASP.NET Core backend (C#)
- Browser frontend with an Excel-like report grid
- SQL Server Express 2025: separate application database for manual entries, revisions, cell notes, and audit history (planned local instance on Windows Server 2019)
- SignalR for live updates to other connected users
- Server-side Excel export

The exact frontend and deployment choices will be finalized in the architecture notes before implementation.

## Development status

The API skeleton, approved stored-procedure-only MES reader, manual-entry contracts, validation, and initial unit tests are in place. The web UI uses IIS Windows Authentication with the employee's Active Directory identity; no separate application account is required. The SQL connection uses a dedicated server-side service identity. IIS deployment is configured for out-of-process hosting. GitHub Actions CI is configured to build the API and run tests on pushes and pull requests. An initial SQL schema and transactional app-database manual-entry store (revision checking + atomic audit snapshot) are now implemented. The browser UI in `src/DailyReport.Api/wwwroot` now has an Excel-inspired daily sheet (one tab per available production day), the original daily A:Q column sequence, a monthly workplace summary, and an Excel-style bottom sheet strip for every calendar day plus Měsíční, Ruční_zadání, Data, and nové_targety. Weekend tabs are highlighted blue; Data is read-only and the manual-entry/target sheets are clearly marked as not yet connected. MES-fed production and KPI fields are displayed read-only. A local workbook inspection import accepts .xlsx/.xlsm/.xls files, renders detected column headers and base cell formatting, and offers current-sheet CSV export plus original-workbook download. Uploads remain in process memory and are not committed. Target columns and manual-entry values remain intentionally blank until their app-database workflows are implemented; monthly calculations and MP summary grouping still require verification against the complete workbook. Transactional manual-entry and cell-note API endpoints with revision checks and audit history are implemented. The API attributes writes to the authenticated Windows account supplied by IIS; IIS setup is documented in [`docs/IIS-WINDOWS-AUTHENTICATION.md`](docs/IIS-WINDOWS-AUTHENTICATION.md). The browser cell-note interaction and Excel export still require implementation. The UI is served by the API host and calls the existing report endpoint. See [`docs/ROADMAP.md`](docs/ROADMAP.md), [`docs/SQL-EXPRESS-SETUP.md`](docs/SQL-EXPRESS-SETUP.md), [`docs/ARCHITECTURE.md`](docs/ARCHITECTURE.md), [`docs/MES-READ-ADAPTER.md`](docs/MES-READ-ADAPTER.md), and [`docs/MANUAL-ENTRY-CONTRACT.md`](docs/MANUAL-ENTRY-CONTRACT.md).

## Security

Never commit database passwords, connection strings containing secrets, exported production data, or sensitive workbook contents. Use environment variables or deployment-managed secret storage for configuration.