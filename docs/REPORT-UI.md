# Report UI behavior (initial specification)

## Main report view

The first screen should prioritize the daily report rather than a generic dashboard.

- Report period selector (month/date range) and explicit refresh action for MES source data.
- Familiar spreadsheet-style table with fixed row labels/work centers and columns for target, shifts, output, variance, scrap/reject/badmark and OEE measures as confirmed by workbook mapping.
- Sticky column headers and row labels; horizontal scrolling on narrower screens.
- Compact number/date formatting and totals/section separators matching the Excel report after visual inspection.
- Clear visual distinction between MES-derived read-only cells and app-owned manual-entry cells.
- Inline edit for permitted manual cells, with keyboard-friendly navigation and paste behavior considered.
- Display current user/last update for shared manual values when useful.
- Save state visible at cell or report level; never imply unsaved edits are persisted.
- Conflict state should identify the changed value and allow an explicit resolution.

## Interaction rules

- Clicking or keyboard-focusing a read-only MES cell must not enable editing.
- Manual fields use server validation and return the accepted normalized value.
- Autosave uses a short debounce and flushes on a safe focus change where possible; browser unload is not a guaranteed save mechanism.
- Avoid full-grid rerenders that lose keyboard focus or scroll position after each save.
- Report source refresh should not discard dirty manual edits.
- Show a loading/error/empty state for SQL report retrieval rather than presenting stale data as current.

## Responsive behavior

Desktop/tablet is the primary target because the current workflow is spreadsheet-based. Smaller screens should still support period selection, viewing and focused manual edits, but need not reproduce the full desktop grid at phone width.

## Export behavior

- Export the selected report period and clearly identify source refresh time.
- Reproduce familiar sheet names, headings, row/column order, formulas or static calculated values as appropriate, and number formats only after the workbook is inspected.
- Never export SQL credentials, connection strings or internal app secrets.
- Keep export consistent with the displayed report and label manual values separately where needed.

## Acceptance checks

- Existing users can identify the same measures and work centers without learning a new report vocabulary.
- Two users can edit different fields concurrently without losing either save.
- Same-field concurrent edits are detected and resolved explicitly.
- Read-only source cells cannot be changed through UI or API.
- Export opens in Excel and matches approved layout and values for a known test period.
