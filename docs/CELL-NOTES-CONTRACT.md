# Cell Notes Contract

## Goal
DailyReport supports notes attached to individual report cells, equivalent in intent to Excel cell comments/notes. A note explains a value or its context without changing the report value itself.

## User experience
- A user can open a cell's note from a context menu (right-click on desktop) or a visible note affordance suitable for touch devices.
- The editor shows the note text and, where available, its author and last-updated timestamp.
- Users with edit permission can create, update, and remove notes. Read-only users can view notes.
- Cells with notes have a subtle marker; selecting/hovering the marker displays the note. The marker must not obscure the cell value or Excel-like layout.
- Notes remain visible after month navigation, report reload, sorting/filtering, and workbook export. Export should render notes as Excel comments/notes or include them in a clearly mapped notes sheet if the export library cannot preserve native comments.
- Notes are independent from manual data entry and never alter MES values, KPI calculations, targets, or source records.

## Stable identity
A note is keyed by a semantic cell address, not row/column screen coordinates:
- `ReportYear`, `ReportMonth`
- `PlanDate` (date represented by the cell; required for daily cells)
- `WorkplaceKey` (stable workplace identifier; nullable only for month-level/global cells)
- `FieldKey` (stable application field identifier such as `targetOutput`, `mesOutput`, `difference`, `scrap`, `badmark`, `grossOee`, `grossQ`, `grossR`, `grossA`)
- Optional `ScopeKey` for summary or report-level cells whose identity is not a daily workplace cell

The API must validate that the address belongs to the requested report and a supported field. Do not accept arbitrary worksheet names or raw Excel coordinates as the canonical key. If importing/exporting legacy workbook coordinates, map them to this semantic address.

## Persistence and security
- Store notes only in the separate DailyReport application database. The production MES source (`DBCZMC01`, `ACTIN`) is strictly read-only and must never receive note writes or schema changes.
- A note record includes a unique semantic address, text, revision, created/updated timestamps, and creator/updater identity from authenticated server-side claims.
- Keep an append-only audit history for create, update, and delete, recording actor, timestamp, previous/new text (or equivalent snapshots), and revision.
- Use optimistic concurrency (`ExpectedRevision`) so concurrent edits cannot silently overwrite one another. Return a conflict and the latest revision when stale.
- Enforce authorization on the server for every read/write operation. Do not trust a client-supplied username or actor ID. Do not expose write endpoints before authentication/authorization is in place.
- Validate note length and reject invalid cell addresses. Encode text safely in the UI; notes are plain text, not executable HTML.

## API shape (planned)
- `GET /api/reports/{year}/{month}/notes` — list notes for the report month; read-only.
- `PUT /api/reports/{year}/{month}/notes/{noteId}` — create/update a note at a validated semantic cell address, with expected revision.
- `DELETE /api/reports/{year}/{month}/notes/{noteId}` — remove a note with expected revision; preserve audit history.
- Responses expose semantic address, note text, revision, and timestamps; actor identity may be shown according to the application's privacy policy.

## Database boundary
Add app-owned `CellNote` and `CellNoteAudit` tables to the DailyReport database only. `CellNote` has a unique constraint over the semantic address and a revision. `CellNoteAudit` references the note and records immutable change snapshots. Note writes and audit inserts must be atomic in one transaction. Never apply this schema to `ACTIN` or the MES server.

## Acceptance criteria
1. A user can add a note to a specific daily report cell and reopen it later.
2. A note marker is visible without disrupting the workbook-like table layout.
3. Notes are correctly associated after filtering, sorting, or refreshing because they use semantic keys.
4. Notes can be edited/deleted according to permissions, with revision conflict protection and audit history.
5. Notes are included in Excel export in a usable, cell-associated form.
6. Notes never write to or change the MES source, report values, or calculations.
7. Monthly summary cells and other non-daily cells have a defined semantic address and do not rely on visual row/column indexes.

## Status
This document defines the requirement and implementation contract. UI, authenticated endpoints, database migration, and Excel export support are subsequent implementation work.