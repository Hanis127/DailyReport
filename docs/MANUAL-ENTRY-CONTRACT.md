# Manual-entry domain and persistence contract

## Workbook mapping

The inspected `Ruční_zadání` sheet exposes these manual values:

| Excel field | API field | Meaning |
|---|---|---|
| Cíl | `TargetOkPieces` | Target OK pieces |
| Počet směn | `ShiftCount` | Number of shifts |
| Vyrobeno | `ProducedPieces` | Produced pieces |
| Zmetky | `Rejects` | Scrap/reject count |
| Badmark | `Badmark` | Badmark count |

The record key is the combination of report date and workplace. Date and workplace are key fields, not editable values inside the save payload. The browser should display the existing entry revision when editing and submit it as `ExpectedRevision`.

## Save semantics

- `ExpectedRevision = null`: create-only; reject if an entry already exists.
- `ExpectedRevision = N`: update only if the stored revision equals N.
- Successful writes increment revision and retain original creator/created timestamp.
- Every successful create/update appends an immutable audit snapshot in the same application-database transaction.
- A conflict returns the current persisted record to the client so it can reload/compare rather than overwrite silently.
- Actor identity must come from authenticated server context, not a browser-supplied username.
- Validation is performed server-side even if the UI also validates.

## Persistence boundary

`IManualEntryStore` is an application-database abstraction. Its implementation and connection must be separate from the MES reader. No manual entry, audit record, target, or app metadata may be written to production ACTIN.

The repository currently contains contracts and validation only; the database implementation, authenticated save endpoint, and transactional concurrency tests remain pending.
