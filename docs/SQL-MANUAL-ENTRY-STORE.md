# SQL manual-entry store

`SqlManualEntryStore` implements `IManualEntryStore` against the dedicated DailyReport application database.

## Configuration

Set the connection string through deployment secrets or environment variables, for example:

`DailyReportDb__ConnectionString`

Do not commit a real connection string. It must target the separately provisioned DailyReport database, not the MES database. The store rejects a connection string whose initial catalog is `ACTIN`; this is an additional guard, not a substitute for separate SQL identities and DBA-enforced permissions.

## Save behavior

- Opens a serializable SQL transaction and reads the report-date/workplace key with `UPDLOCK, HOLDLOCK`.
- Null expected revision means create-only; existing entry returns a conflict with current values.
- A non-null expected revision must match the current record; missing or changed records are rejected.
- New rows start at revision 1; updates increment revision and retain creator identity/time.
- The current authenticated actor is expected to be passed by the calling service; the store rejects blank or oversized actor values. Never take actor identity from a browser field.
- Writes the entry and previous/new audit snapshot in the same transaction. If audit insertion fails, the entry change rolls back.
- Audit table snapshots include all editable fields and operation/revision/actor/time.

## Not yet complete

This is persistence infrastructure only. No write HTTP endpoint is registered yet. Authentication/authorization, request validation at the endpoint, user-facing conflict responses, and SQL integration tests still need implementation. Do not enable client writes before those controls and the database permission model are verified.
