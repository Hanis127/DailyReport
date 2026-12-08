# Roadmap

## M0 — Project foundation and requirements

- [x] Create repository and document project goals
- [x] Define strict read-only boundary for production ACTIN database
- [x] Record initial architecture and delivery phases
- [x] Create initial workbook mapping and inspection checklist (details still require opening sample files)
- [x] Draft manual-entry persistence, audit, and concurrency model
- [x] Draft spreadsheet-like report UI and export behavior
- [ ] Inspect and document the sample workbooks in detail (sheet names, ranges, formulas, styles, validations, hidden content)
- [ ] Agree on the precise manual-entry fields and edit permissions
- [ ] Confirm authentication and internal hosting requirements

## M1 — Backend and data contract

- [x] Create initial ASP.NET Core API project skeleton
- [x] Define typed report DTO for expected `dbo.DailyOeeReport` output
- [ ] Create automated test projects
- [ ] Implement parameterized stored-procedure read adapter with read-only connection configuration
- [ ] Add app-owned persistence for manual values, revisions, and audit history
- [ ] Add validation, authorization, and optimistic concurrency
- [ ] Add tests proving MES adapter only invokes the approved read procedure

## M2 — Excel-like report UI

- [ ] Month/day navigation and daily report grid
- [ ] Match current column sequence and work-center ordering
- [ ] Show MES-fed fields as read-only and app-owned manual fields as editable
- [ ] Match target/KPI display and workbook formatting conventions
- [ ] Autosave indicator, validation, and error recovery
- [ ] Accessible keyboard navigation and practical grid editing

## M3 — Multi-user collaboration

- [ ] SignalR updates for committed edits
- [ ] Conflict handling for simultaneous changes to the same record/field
- [ ] User identity and edit attribution
- [ ] Audit/history view
- [ ] Integration tests with multiple clients

## M4 — Excel export and workbook parity

- [ ] Export selected month/day using a server-side workbook generator
- [ ] Reproduce familiar sheets, headings, styles, formulas/summary behavior where appropriate
- [ ] Compare generated output with the original workbook and fix layout differences
- [ ] Document any unavoidable differences from Excel

## M5 — Deployment and acceptance

- [ ] Internal deployment instructions and configuration template
- [ ] HTTPS, authentication, backups, logging, and recovery
- [ ] Validate least-privilege SQL permissions with DBA
- [ ] User acceptance testing against real report workflow
- [ ] Confirm production ACTIN remains read-only throughout testing

## Release gate

Do not connect to production or release until the approved procedure, dedicated read-only SQL identity, separate app database, and concurrency/audit behavior have been verified. Never test write paths against ACTIN.
