using DailyReport.Api.Data;
using DailyReport.Api.Api;
using ExcelDataReader;
using ClosedXML.Excel;
using System.Text;
using System.Net;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Server.IISIntegration;
using Microsoft.AspNetCore.Authorization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();
builder.Services.AddAuthentication(IISDefaults.AuthenticationScheme);
builder.Services.AddAuthorization(options =>
{
    // All API endpoints require the Windows identity supplied by IIS.
    // Health endpoints explicitly opt out below.
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});
builder.Services.AddHealthChecks()
    .AddCheck<DailyReportDatabaseHealthCheck>("dailyreport-database", tags: ["database"]);
builder.Services.Configure<MesReportOptions>(
    builder.Configuration.GetSection(MesReportOptions.SectionName));
builder.Services.AddScoped<IMesReportReader, SqlMesReportReader>();
builder.Services.AddScoped<IManualEntryStore, SqlManualEntryStore>();
builder.Services.AddScoped<ICellNoteStore, SqlCellNoteStore>();
builder.Services.AddSingleton<ImportedWorkbookStore>();

var app = builder.Build();

app.UseExceptionHandler();
app.UseAuthentication();
app.UseAuthorization();
app.UseDefaultFiles();
app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = context =>
    {
        var path = context.File.Name;
        if (path.Equals("index.html", StringComparison.OrdinalIgnoreCase) ||
            path.EndsWith(".js", StringComparison.OrdinalIgnoreCase) ||
            path.EndsWith(".css", StringComparison.OrdinalIgnoreCase))
        {
            context.Context.Response.Headers.CacheControl = "no-store, no-cache, must-revalidate";
            context.Context.Response.Headers.Pragma = "no-cache";
            context.Context.Response.Headers.Expires = "0";
        }
    }
});
app.MapHealthChecks("/health").AllowAnonymous();
app.MapHealthChecks("/health/database", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("database")
}).AllowAnonymous();
app.MapPost("/api/workbooks/import", async (
    HttpRequest request,
    ImportedWorkbookStore workbookStore,
    ILogger<Program> logger,
    CancellationToken cancellationToken) =>
{
    if (!IPAddress.IsLoopback(request.HttpContext.Connection.RemoteIpAddress ?? IPAddress.None))
        return Results.StatusCode(StatusCodes.Status403Forbidden);

    const long maxUploadBytes = 25 * 1024 * 1024;
    if (request.ContentLength is > maxUploadBytes)
    {
        return Results.Problem(title: "Workbook is too large", detail: "Maximum workbook size is 25 MB.", statusCode: StatusCodes.Status413PayloadTooLarge);
    }

    var fileName = Path.GetFileName(Uri.UnescapeDataString(request.Headers["X-File-Name"].ToString()));
    var extension = Path.GetExtension(fileName);
    if (extension.ToLowerInvariant() is not (".xlsx" or ".xlsm" or ".xls"))
    {
        return Results.BadRequest(new { error = "Choose an .xlsx, .xlsm or .xls workbook." });
    }

    await using var buffer = new MemoryStream();
    var chunk = new byte[64 * 1024];
    int bytesRead;
    while ((bytesRead = await request.Body.ReadAsync(chunk, cancellationToken)) > 0)
    {
        if (buffer.Length + bytesRead > maxUploadBytes)
            return Results.Problem(title: "Workbook is too large", detail: "Maximum workbook size is 25 MB.", statusCode: StatusCodes.Status413PayloadTooLarge);
        await buffer.WriteAsync(chunk.AsMemory(0, bytesRead), cancellationToken);
    }
    if (buffer.Length == 0)
        return Results.BadRequest(new { error = "The uploaded workbook is empty." });

    try
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        buffer.Position = 0;
        using var reader = ExcelReaderFactory.CreateReader(buffer);
        var sheets = new List<ImportedWorkbookSheet>();
        do
        {
            var rows = new List<IReadOnlyList<string?>>();
            while (reader.Read())
            {
                var cells = new string?[reader.FieldCount];
                for (var index = 0; index < reader.FieldCount; index++)
                {
                    var value = reader.GetValue(index);
                    cells[index] = value switch
                    {
                        null => null,
                        DateTime date => date.ToString("dd.MM.yyyy", System.Globalization.CultureInfo.InvariantCulture),
                        IFormattable formattable => formattable.ToString(null, System.Globalization.CultureInfo.InvariantCulture),
                        _ => value.ToString()
                    };
                }
                rows.Add(cells);
            }
            sheets.Add(new ImportedWorkbookSheet(reader.Name, rows, Array.Empty<IReadOnlyList<ImportedCellStyle?>>(), Array.Empty<double?>(), null));
        } while (reader.NextResult());

        if (sheets.Count == 0)
            return Results.BadRequest(new { error = "The workbook contains no readable worksheets." });

        var originalBytes = buffer.ToArray();
        var formattingImported = false;
        string? formattingWarning = null;
        if (extension.Equals(".xlsx", StringComparison.OrdinalIgnoreCase) || extension.Equals(".xlsm", StringComparison.OrdinalIgnoreCase))
        {
            try
            {
                using var styleStream = new MemoryStream(originalBytes);
                using var styleWorkbook = new XLWorkbook(styleStream);
                foreach (var sheet in sheets)
                {
                var worksheet = styleWorkbook.Worksheets.FirstOrDefault(item => item.Name == sheet.Name);
                if (worksheet is null) continue;
                var rowStyles = new List<IReadOnlyList<ImportedCellStyle?>>();
                for (var rowIndex = 0; rowIndex < sheet.Rows.Count; rowIndex++)
                {
                    var cellStyles = new List<ImportedCellStyle?>();
                    for (var columnIndex = 0; columnIndex < sheet.Rows[rowIndex].Count; columnIndex++)
                    {
                        var cell = worksheet.Cell(rowIndex + 1, columnIndex + 1);
                        var fill = cell.Style.Fill.BackgroundColor;
                        var font = cell.Style.Font.FontColor;
                        static string? Hex(XLColor color, string defaultColor)
                        {
                            if (color.ColorType != XLColorType.Color) return null;
                            var value = $"#{color.Color.R:X2}{color.Color.G:X2}{color.Color.B:X2}";
                            return value.Equals(defaultColor, StringComparison.OrdinalIgnoreCase) ? null : value;
                        }
                        var background = Hex(fill, "#FFFFFF");
                        var foreground = Hex(font, "#000000");
                        var style = new ImportedCellStyle(
                            background, foreground, cell.Style.Font.Bold, cell.Style.Font.Italic,
                            cell.Style.Alignment.Horizontal == XLAlignmentHorizontalValues.Center,
                            cell.Style.Alignment.WrapText, cell.Style.NumberFormat.Format);
                        cellStyles.Add(background is null && foreground is null && !style.Bold && !style.Italic && !style.Center && !style.WrapText && string.IsNullOrEmpty(style.NumberFormat)
                            ? null : style);
                    }
                    rowStyles.Add(cellStyles);
                }
                var widths = Enumerable.Range(1, Math.Max(1, sheet.Rows.Count == 0 ? 1 : sheet.Rows.Max(row => row.Count)))
                    .Select(index => (double?)worksheet.Column(index).Width).ToArray();
                var indexOfSheet = sheets.FindIndex(item => item.Name == sheet.Name);
                    sheets[indexOfSheet] = sheet with { Styles = rowStyles, ColumnWidths = widths };
                }
                formattingImported = true;
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                formattingWarning = "Worksheet values were imported, but Excel formatting could not be read. The workbook is still available for inspection and original download.";
                logger.LogWarning(exception, "Could not read formatting from imported workbook {FileName}", fileName);
            }
        }

        var workbook = new ImportedWorkbook(Path.GetFileName(fileName), DateTime.UtcNow, sheets, originalBytes);
        workbookStore.Replace(workbook);
        return Results.Ok(new
        {
            workbook.FileName,
            workbook.ImportedAtUtc,
            SheetCount = sheets.Count,
            FormattingImported = formattingImported,
            Warning = formattingWarning,
            Sheets = sheets.Select(sheet => new { sheet.Name, RowCount = sheet.Rows.Count, ColumnCount = sheet.Rows.Count == 0 ? 0 : sheet.Rows.Max(row => row.Count) })
        });
    }
    catch (Exception exception) when (exception is not OperationCanceledException)
    {
        logger.LogError(exception, "Could not import workbook {FileName}", fileName);
        return Results.BadRequest(new { error = "The workbook could not be read. Check the DailyReport server log for the detailed cause." });
    }
});

app.MapGet("/api/workbooks/export-source", (HttpContext context, ImportedWorkbookStore workbookStore) =>
{
    if (!IPAddress.IsLoopback(context.Connection.RemoteIpAddress ?? IPAddress.None))
        return Results.StatusCode(StatusCodes.Status403Forbidden);
    return workbookStore.Current is { } workbook
        ? Results.File(workbook.OriginalBytes, "application/octet-stream", workbook.FileName)
        : Results.NotFound();
});

app.MapGet("/api/workbooks/imported", (ImportedWorkbookStore workbookStore) =>
    workbookStore.Current is { } workbook
        ? Results.Ok(new { workbook.FileName, workbook.ImportedAtUtc, workbook.Sheets })
        : Results.NotFound());


app.MapGet("/api/reports/{year:int}/{month:int}", async (
    int year,
    int month,
    IOptions<MesReportOptions> options,
    IMesReportReader reportReader,
    CancellationToken cancellationToken) =>
{
    if (year is < 2000 or > 2100 || month is < 1 or > 12)
    {
        return Results.ValidationProblem(new Dictionary<string, string[]>
        {
            ["period"] = ["Year or month is outside the supported range."]
        });
    }

    if (!options.Value.IsValid(out var configurationError))
    {
        return Results.Problem(
            title: "Report data source not configured",
            detail: configurationError,
            statusCode: StatusCodes.Status503ServiceUnavailable);
    }

    var rows = await reportReader.ReadMonthAsync(year, month, cancellationToken);
    return Results.Ok(rows);
});

app.MapReportInputEndpoints();
app.MapReportExportEndpoints();

app.Run();
