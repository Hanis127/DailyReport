# Roadmap

## M0 — Project foundation and requirements

- [x] Create repository and document project goals
- [x] Define strict read-only boundary for production ACTIN database
- [x] Record initial architecture and delivery phases
- [x] Create initial workbook mapping and inspection checklist
- [x] Inspect uploaded March 2026 sample workbooks and document initial sheet/formula structure
- [x] Draft manual-entry persistence, audit, and concurrency model
- [x] Draft spreadsheet-like report UI and export behavior
- [x] Define Excel-like cell notes requirement, semantic cell identity, persistence, audit, concurrency, and export contract
- [ ] Inspect workbook VBA, hidden names, external links, and full formula/validation ranges
- [ ] Confirm filename/date mismatch (report filename February but daily sheets are March)
- [ ] Agree on exact manual-entry permissions and whether target KPI values can be edited
- [x] Confirm Windows Server 2019/IIS hosting target and same-network SQL connectivity approach
- [x] Select SQL Server 2025 Express as the free local application-database engine
- [x] Document SQL Express installation, app database provisioning, permissions, and backup plan
- [x] Document Windows Server deployment, service identity, HTTPS, SQL least privilege, publish, and verification steps
- [x] Confirm open internal-network web access without user sign-in or AD role mapping
- [x] Configure IIS out-of-process hosting and server-side SQL service identity guidance

## M1 — Backend and data contract

- [x] Create initial ASP.NET Core API project skeleton
- [x] Define typed report DTO for expected `dbo.DailyOeeReport` output
- [x] Define app-owned manual-entry request/record, audit snapshot, and optimistic revision store contract
- [x] Add pure validation for manual entry fields with unit tests
- [x] Define app-owned manual-entry record and revision metadata
- [x] Create automated test projects
- [x] Add unit tests for MES procedure allowlist and configuration validation
- [x] Implement parameterized stored-procedure read adapter with read-only connection configuration
- [x] Define app-owned SQL schema for manual values, revisions, and audit history
- [x] Implement transactional app-database manual entry store with revision checks and atomic audit snapshots
- [x] Define cell-note address, record, request, audit contract, and field/text validation
- [x] Add separate app-database cell-note and audit schema script with explicit ACTIN guardrail
- [x] Add unit tests for cell-note address, supported field, text, and revision validation
- [x] Implement transactional cell-note store with revision checks and atomic audit history
- [x] Register cell-note store in dependency injection
- [ ] Expose note read/write API and validation/concurrency tests
- [ ] Add tests proving MES adapter only invokes the approved read procedure

## M2 — Excel-like report UI

- [x] Initial browser UI shell with month selection, day filter, MES report grid, loading/error states, and summary cards
- [x] Add workbook-inspired daily report columns and per-day sheet navigation\n- [x] Add Excel-style workbook sheet strip with every calendar day, blue weekend tabs, and auxiliary sheet tabs
- [x] Add local in-memory .xlsx/.xlsm/.xls inspection import for original worksheet cell values
- [x] Add a monthly workplace summary view with the workbook's main summary columns
- [ ] Complete workbook-parity row grouping, MP totals, target lookups, and exact formula verification
- [x] Match the daily workbook's A:Q column sequence and preserve MES source workplace ordering
- [ ] Verify and reproduce MP summary rows and exact work-center row ordering against all workbook rows
- [x] Display initial MES-fed fields as read-only from the approved report API
- [ ] Show app-owned manual fields as editable after persistence endpoints exist
- [ ] Match target/KPI display and workbook formatting conventions\n- [ ] Implement Ruční_zadání editing and import/maintenance workflow for nové_targety
- [ ] Cell note marker, context-menu/touch affordance, note editor, and display behavior
- [ ] Autosave indicator, validation, and error recovery
- [ ] Accessible keyboard navigation and practical grid editing

## M3 — Multi-user collaboration

- [ ] SignalR updates for committed edits
- [ ] Conflict handling for simultaneous changes to the same record/field
- [ ] User identity and edit attribution
- [ ] Audit/history view for manual values and cell notes
- [ ] Integration tests with multiple clients

## M4 — Excel export and workbook parity

- [ ] Export selected month/day using a server-side workbook generator
- [ ] Reproduce familiar sheets, headings, styles, formulas/summary behavior where appropriate
- [ ] Export cell notes as native Excel comments/notes or a clearly mapped notes sheet
- [ ] Compare generated output with the original workbook and fix layout differences
- [ ] Document any unavoidable differences from Excel

## M5 — Deployment and acceptance

- [x] Internal deployment instructions and configuration template
- [ ] Install SQL Server Express on the Windows Server and provision the DailyReport database
- [ ] Configure IIS site, app pool identity, and protected connection settings
- [ ] HTTPS, internal network restrictions, backups, logging, and recovery
- [ ] Validate least-privilege SQL permissions with DBA
- [ ] User acceptance testing against real report workflow
- [ ] Confirm production ACTIN remains read-only throughout testing

## Release gate

Do not connect to production or release until the approved procedure, dedicated read-only SQL identity, separate app database, and concurrency/audit behavior have been verified. Never test write paths against ACTIN.
