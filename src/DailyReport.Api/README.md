# DailyReport API

Initial ASP.NET Core API skeleton.

## Current endpoints

- `GET /health` — application health check.
- `GET /api/reports/{year}/{month}` — validates the requested period, then returns HTTP 503 until the ACTIN read-only data adapter is implemented and verified.

## Integration safety

This project intentionally contains no ACTIN write path and no connection string. The production integration must use a dedicated SQL identity restricted to executing the approved reporting procedure. Manual entries and audit history will be stored in a separate DailyReport database.

## Local development

Install the .NET 10 SDK, then run:

```powershell
dotnet run --project src/DailyReport.Api
```

The API currently provides only a health check and a guarded placeholder report route. It is not production-ready.
