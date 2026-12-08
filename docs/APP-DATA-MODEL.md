# Application-owned data model (proposal)

This document defines the first safe persistence boundary for manual report entries and collaboration. Final field names and entry granularity depend on the verified Excel manual-entry cells in [WORKBOOK-MAPPING.md](WORKBOOK-MAPPING.md).

## Separate data domains

### MES source report

- Read from the approved `dbo.DailyOeeReport` procedure on `DBCZMC01.ACTIN`.
- Never editable in DailyReport.
- Do not persist a second authoritative copy of production figures unless a separately approved caching/retention requirement exists.
- Show refresh time and report date range so users can understand source freshness.

### User-entered report data

Store only values that users currently maintain manually in Excel, plus collaboration metadata. Keep it in an application-owned database, separate from ACTIN.

Proposed record envelope:

| Property | Purpose |
|---|---|
| `id` | Stable record identifier |
| `report_date` | Business/report date |
| `entry_key` | Stable key for the specific workbook entry (final definition pending mapping) |
| `value` | Typed manual value; final shape depends on identified fields |
| `revision` | Monotonically increasing version for conflict detection |
| `updated_by` | Authenticated user identifier |
| `updated_at` | Server timestamp |
| `created_at` | Initial creation timestamp |

Use explicit typed columns or a validated typed payload once the workbook fields are confirmed. Avoid a generic unvalidated blob as the long-term schema.

## Concurrent edit behavior

1. Client loads a record with its current revision.
2. Save submits the new value and expected revision.
3. Server updates only if the expected revision still matches.
4. If another user has saved first, return a conflict with the latest record; do not silently overwrite.
5. UI shows the conflicting/latest value and lets the user resolve it.
6. Each accepted change creates an audit event with record key, actor, timestamp, previous/new value (subject to data retention policy), and revision.

Autosave should debounce typing, but must show `Saving`, `Saved`, `Conflict` or `Error` states. A browser disconnect must not be presented as a successful save.

## Suggested relational tables

- `ManualEntry`: current values, stable key, revision and creator/updater metadata.
- `ManualEntryAudit`: append-only change events; link to entry ID and revision.
- `AppUser` / identity mapping: user ID and display name from the organization's chosen authentication provider, without storing passwords if external SSO is used.
- `AppSettings`: controlled report configuration, target mappings or approved overrides only if workbook inspection confirms these are app-managed.

## Access and integrity

- Enforce authorization and validation on the server, not only in the browser.
- Use parameterized queries and database constraints for unique entry keys and valid date/value ranges.
- Keep source MES results read-only and manual entries visually distinguishable.
- Never expose SQL connection details or secrets to browser code.
- Log security-relevant events, but do not log passwords, tokens or unnecessary personal data.
- Back up and restore the app database independently from ACTIN.

## Open decisions before implementation

- Which exact cells/fields in `Ruční_zadání` are manually maintained?
- Are entries keyed by date + work center, date + shift, or another workbook dimension?
- Can multiple users edit the same logical field, and should any fields be role-restricted?
- Which company identity provider and deployment environment are available?
- What retention and audit requirements apply?
