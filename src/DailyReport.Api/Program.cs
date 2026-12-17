using DailyReport.Api.Data;
using DailyReport.Api.Api;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Server.IISIntegration;
using Microsoft.AspNetCore.Authorization;

var builder = WebApplication.CreateBuilder(args);

var allowedAdGroup = builder.Configuration["DailyReportAuthorization:AllowedAdGroup"];
if (string.IsNullOrWhiteSpace(allowedAdGroup))
{
    throw new InvalidOperationException(
        "DailyReportAuthorization:AllowedAdGroup must be configured with the allowed AD group (DOMAIN\\GroupName).");
}

builder.Services.AddProblemDetails();
builder.Services.AddAuthentication(IISDefaults.AuthenticationScheme);
builder.Services.AddAuthorization(options =>
{
    // Every API endpoint requires an authenticated Windows identity in the allowed AD group.
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .RequireRole(allowedAdGroup)
        .Build();
});
builder.Services.AddHealthChecks()
    .AddCheck<DailyReportDatabaseHealthCheck>("dailyreport-database", tags: ["database"]);
builder.Services.Configure<MesReportOptions>(
    builder.Configuration.GetSection(MesReportOptions.SectionName));
builder.Services.AddScoped<IMesReportReader, SqlMesReportReader>();
builder.Services.AddScoped<IWorkplaceConfigReader, SqlWorkplaceConfigReader>();
builder.Services.AddScoped<IManualEntryStore, SqlManualEntryStore>();
builder.Services.AddScoped<ICellNoteStore, SqlCellNoteStore>();

var app = builder.Build();

app.UseExceptionHandler();
app.UseAuthentication();

// Static files bypass endpoint authorization, so apply the same AD-group gate
// before serving the UI, JavaScript, CSS, exports, or API endpoints.
app.Use(async (context, next) =>
{
    if (context.User.Identity?.IsAuthenticated != true)
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        return;
    }

    if (!context.User.IsInRole(allowedAdGroup))
    {
        context.Response.StatusCode = StatusCodes.Status403Forbidden;
        return;
    }

    await next();
});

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
    IWorkplaceConfigReader workplaceConfigReader,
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
    var workplaces = await workplaceConfigReader.ReadMonthAsync(year, month, cancellationToken);
    var order = workplaces.Select((item, index) => new { item.WorkplaceName, index })
        .ToDictionary(item => item.WorkplaceName, item => item.index, StringComparer.OrdinalIgnoreCase);
    var configuredRows = rows
        .Where(row => order.ContainsKey(row.UnitName))
        .OrderBy(row => order[row.UnitName])
        .ThenBy(row => row.PlanDate)
        .ToArray();
    return Results.Ok(configuredRows);
});

app.MapGet("/api/workplaces/{year:int}/{month:int}", async (
    int year, int month, IWorkplaceConfigReader reader, CancellationToken cancellationToken) =>
{
    if (year is < 2000 or > 2100 || month is < 1 or > 12)
        return Results.BadRequest(new { error = "Report year or month is outside the supported range." });
    return Results.Ok(await reader.ReadMonthAsync(year, month, cancellationToken));
});

app.MapReportInputEndpoints();
app.MapReportExportEndpoints();

app.Run();
