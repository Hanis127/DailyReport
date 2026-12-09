using DailyReport.Api.Data;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();
builder.Services.AddHealthChecks();
builder.Services.Configure<MesReportOptions>(
    builder.Configuration.GetSection(MesReportOptions.SectionName));
builder.Services.AddScoped<IMesReportReader, SqlMesReportReader>();
builder.Services.AddScoped<IManualEntryStore, SqlManualEntryStore>();
builder.Services.AddScoped<ICellNoteStore, SqlCellNoteStore>();

var app = builder.Build();

app.UseExceptionHandler();
app.UseDefaultFiles();
app.UseStaticFiles();
app.MapHealthChecks("/health");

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

app.Run();
