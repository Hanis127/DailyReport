using DailyReport.Api.Data;
using DailyReport.Api.Api;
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
