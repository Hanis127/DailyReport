# Local Excel workbook import

The browser UI can import a user's original `.xlsx`, `.xlsm`, or legacy `.xls` workbook into the currently running DailyReport API process.

## How to use

1. Start DailyReport locally.
2. Select the original report workbook using **Excel file**.
3. Choose **Import workbook**.
4. Use the worksheet tabs below the grid to inspect each original worksheet, including daily tabs, `Měsíční`, `Ruční_zadání`, `Data`, and `nové_targety`.

The importer keeps worksheet names, row order, cell positions, and cached cell values. It displays the original worksheet as a read-only cell grid with Excel-style column letters and row numbers. Search filters rows across their cell contents. To keep the browser responsive, at most 1,500 matching rows are rendered at once; use search to narrow large helper sheets.

## Data handling and limitations

- The upload is sent only to the DailyReport server instance the browser is connected to.
- The import endpoint accepts requests only from loopback clients (localhost); it is intended for local development/inspection, not remote users.
- The API parses the workbook in memory. It does not write the uploaded file to disk, a database, or Git.
- The currently imported workbook is held in process memory and is lost when the API process restarts. A new import replaces the previous workbook.
- VBA macros are not executed. The importer reads cell values; it does not reproduce Excel formatting, conditional formatting, charts, or formulas as executable formulas. Formula cells are represented by values exposed by the workbook reader.
- Password-protected or invalid workbooks are rejected.
- Upload size is limited to 25 MB.
- The import endpoint does not connect to SQL Server and does not write to production ACTIN.

This is an inspection/import bridge for validating the workbook layout and data. It is not yet a full migration of manual-entry data or target configuration into the application-owned database.
