var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();
builder.Services.AddHealthChecks();

var app = builder.Build();

app.UseExceptionHandler();
app.MapHealthChecks("/health");

app.MapGet("/api/reports/{year:int}/{month:int}", (int year, int month) =>
{
    if (year is < 2000 or > 2100 || month is < 1 or > 12)
    {
        return Results.ValidationProblem(new Dictionary<string, string[]>
        {
            ["period"] = ["Year or month is outside the supported range."]
        });
    }

    // Data integration is intentionally not wired until the source workbook
    // and stored-procedure output are fully validated.
    return Results.Problem(
        title: "Report data source not configured",
        detail: "The read-only ACTIN adapter has not been configured yet.",
        statusCode: StatusCodes.Status503ServiceUnavailable);
});

app.Run();
