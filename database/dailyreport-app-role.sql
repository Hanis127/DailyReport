/*
DailyReport runtime database role.
Run ONLY in the dedicated DailyReport application database after both schema scripts.
NEVER run in ACTIN or any MES database.
The DBA must create/map the IIS service identity and add it to this role separately.
*/
SET NOCOUNT ON;
GO

IF DB_NAME() <> N'DailyReport'
    THROW 51001, 'Refusing to configure the DailyReport runtime role outside the DailyReport database.', 1;
GO

IF OBJECT_ID(N'dbo.ManualEntry', N'U') IS NULL
   OR OBJECT_ID(N'dbo.ManualEntryAudit', N'U') IS NULL
   OR OBJECT_ID(N'dbo.CellNote', N'U') IS NULL
   OR OBJECT_ID(N'dbo.CellNoteAudit', N'U') IS NULL
    THROW 51002, 'DailyReport schema tables are missing. Run both schema scripts first.', 1;
GO

IF OBJECT_ID(N'dbo.WorkplaceConfig', N'U') IS NULL
   OR OBJECT_ID(N'dbo.WorkplaceDivisionHistory', N'U') IS NULL
    THROW 51003, 'Workplace configuration tables are missing. Run workplace-configuration-schema.sql first.', 1;
GO

IF DATABASE_PRINCIPAL_ID(N'DailyReportAppRole') IS NULL
    CREATE ROLE [DailyReportAppRole] AUTHORIZATION [dbo];
GO

GRANT SELECT, INSERT, UPDATE ON OBJECT::dbo.ManualEntry TO [DailyReportAppRole];
GRANT SELECT, INSERT, UPDATE, DELETE ON OBJECT::dbo.CellNote TO [DailyReportAppRole];
GRANT SELECT, INSERT ON OBJECT::dbo.ManualEntryAudit TO [DailyReportAppRole];
GRANT SELECT ON OBJECT::dbo.WorkplaceConfig TO [DailyReportAppRole];
GRANT SELECT ON OBJECT::dbo.WorkplaceDivisionHistory TO [DailyReportAppRole];

-- Note deletion permanently removes its dependent audit rows in the same transaction.
-- Clear any earlier explicit DENY DELETE before granting the narrow permission.
REVOKE DELETE ON OBJECT::dbo.CellNoteAudit FROM [DailyReportAppRole];
GRANT SELECT, INSERT, DELETE ON OBJECT::dbo.CellNoteAudit TO [DailyReportAppRole];

DENY UPDATE, DELETE ON OBJECT::dbo.ManualEntryAudit TO [DailyReportAppRole];
DENY UPDATE ON OBJECT::dbo.CellNoteAudit TO [DailyReportAppRole];
GO

/*
After creating a Windows login and database user for the IIS app-pool identity,
the DBA adds that user to this role while connected to DailyReport:

ALTER ROLE [DailyReportAppRole] ADD MEMBER [DOMAIN\svcDailyReport];

Replace the example principal with the exact service identity. Do not grant
this identity any write, DDL, or ownership permissions in DBCZMC01.ACTIN.
*/
