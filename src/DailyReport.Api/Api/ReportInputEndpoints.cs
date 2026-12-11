using DailyReport.Api.Contracts;
using DailyReport.Api.Data;
using DailyReport.Api.Domain;
using Microsoft.AspNetCore.Mvc;

namespace DailyReport.Api.Api;

/// <summary>
/// HTTP endpoints for app-owned report inputs. Write attribution comes exclusively
/// from the authenticated Windows identity provided by IIS.
/// </summary>
public static class ReportInputEndpoints
{
    public static IEndpointRouteBuilder MapReportInputEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/api/manual-entries/{date}/{workplace}", async (
            DateOnly date,
            string workplace,
            IManualEntryStore store,
            CancellationToken cancellationToken) =>
        {
            if (date.Year is < 2000 or > 2100 || string.IsNullOrWhiteSpace(workplace) || workplace.Length > 120)
                return Results.BadRequest(new { error = "A valid report date and workplace are required." });

            var entry = await store.FindAsync(date, workplace, cancellationToken);
            return entry is null ? Results.NotFound() : Results.Ok(entry);
        });

        endpoints.MapGet("/api/manual-entries/month/{year:int}/{month:int}", async (
            int year,
            int month,
            IManualEntryStore store,
            CancellationToken cancellationToken) =>
        {
            if (year is < 2000 or > 2100 || month is < 1 or > 12)
                return Results.BadRequest(new { error = "Report year or month is outside the supported range." });

            var entries = await store.ListMonthAsync(year, month, cancellationToken);
            return Results.Ok(entries);
        });

        endpoints.MapPut("/api/manual-entries/{date}/{workplace}", async (
            DateOnly date,
            string workplace,
            SaveManualEntryRequest request,
            IManualEntryStore store,
            HttpContext httpContext,
            CancellationToken cancellationToken) =>
        {
            if (!TryGetAuthenticatedActor(httpContext, out var actor))
                return Results.Unauthorized();

            var errors = ManualEntryValidator.Validate(date, workplace, request);
            if (errors.Count > 0)
                return Results.ValidationProblem(errors);

            var result = await store.SaveAsync(date, workplace, request, actor, cancellationToken);
            if (result.Saved)
                return Results.Ok(result.Entry);
            if (result.CurrentEntry is not null)
                return Results.Conflict(new { error = result.Error, current = result.CurrentEntry });
            return Results.BadRequest(new { error = result.Error });
        });

        endpoints.MapGet("/api/cell-notes/{year:int}/{month:int}", async (
            int year,
            int month,
            ICellNoteStore store,
            CancellationToken cancellationToken) =>
        {
            if (year is < 2000 or > 2100 || month is < 1 or > 12)
                return Results.BadRequest(new { error = "Report year or month is outside the supported range." });

            var notes = await store.ListMonthAsync(year, month, cancellationToken);
            return Results.Ok(notes);
        });

        endpoints.MapPut("/api/cell-notes", async (
            SaveCellNoteRequest request,
            ICellNoteStore store,
            HttpContext httpContext,
            CancellationToken cancellationToken) =>
        {
            if (!TryGetAuthenticatedActor(httpContext, out var actor))
                return Results.Unauthorized();

            var validationError = CellNoteValidator.Validate(
                request.Address, request.Text, request.ExpectedRevision);
            if (validationError is not null)
                return Results.BadRequest(new { error = validationError });

            var result = await store.SaveAsync(request, actor, cancellationToken);
            if (result.Saved)
                return Results.Ok(result.Note);
            if (result.CurrentNote is not null)
                return Results.Conflict(new { error = result.Error, current = result.CurrentNote });
            return Results.BadRequest(new { error = result.Error });
        });

        endpoints.MapDelete("/api/cell-notes", async (
            [FromBody] DeleteCellNoteRequest request,
            ICellNoteStore store,
            HttpContext httpContext,
            CancellationToken cancellationToken) =>
        {
            if (!TryGetAuthenticatedActor(httpContext, out var actor))
                return Results.Unauthorized();
            var result = await store.DeleteAsync(request.Address, request.ExpectedRevision, actor, cancellationToken);
            if (result.Deleted) return Results.NoContent();
            if (result.CurrentNote is not null)
                return Results.Conflict(new { error = result.Error, current = result.CurrentNote });
            return Results.NotFound(new { error = result.Error });
        });

        return endpoints;
    }

    private static bool TryGetAuthenticatedActor(HttpContext context, out string actor)
    {
        actor = context.User.Identity?.Name?.Trim() ?? string.Empty;
        return context.User.Identity?.IsAuthenticated == true &&
               !string.IsNullOrWhiteSpace(actor) &&
               actor.Length <= 256;
    }
}
