using DailyReport.Api.Data;

namespace DailyReport.Api.Api;

public static class ReportExportEndpoints
{
    public static IEndpointRouteBuilder MapReportExportEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/api/reports/{year:int}/{month:int}/export", async (
            int year,
            int month,
            IMesReportReader reportReader,
            IManualEntryStore manualEntryStore,
            ICellNoteStore cellNoteStore,
            IWorkplaceConfigReader workplaceConfigReader,
            CancellationToken cancellationToken) =>
        {
            if (year is < 2000 or > 2100 || month is < 1 or > 12)
                return Results.BadRequest(new { error = "Report year or month is outside the supported range." });

            // MES is accessed only through the approved read-only stored-procedure adapter.
            // Manual inputs are read from the separate DailyReport application database.
            var mesRows = await reportReader.ReadMonthAsync(year, month, cancellationToken);
            var manualEntries = await manualEntryStore.ListMonthAsync(year, month, cancellationToken);
            var cellNotes = await cellNoteStore.ListMonthAsync(year, month, cancellationToken);
            var workplaces = await workplaceConfigReader.ReadMonthAsync(year, month, cancellationToken);
            var configuredNames = workplaces.Select(item => item.WorkplaceName).ToHashSet(StringComparer.OrdinalIgnoreCase);
            mesRows = mesRows.Where(row => configuredNames.Contains(row.UnitName)).ToArray();
            var bytes = ReportWorkbookExporter.Create(year, month, mesRows, manualEntries, cellNotes, workplaces);
            var fileName = $"DailyReport_{year}-{month:00}.xlsx";
            return Results.File(bytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                fileName);
        });

        return endpoints;
    }
}
