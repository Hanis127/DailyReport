/*
DailyReport application-owned database schema.
Run ONLY against a newly provisioned DailyReport database.
NEVER run this script against DBCZMC01.ACTIN or any production MES database.
This script creates app-owned manual-entry and audit tables; it does not touch MES.
*/

SET NOCOUNT ON;
GO

IF OBJECT_ID(N'dbo.ManualEntryAudit', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ManualEntryAudit
    (
        AuditId bigint IDENTITY(1,1) NOT NULL
            CONSTRAINT PK_ManualEntryAudit PRIMARY KEY,
        ReportDate date NOT NULL,
        Workplace nvarchar(120) NOT NULL,
        Operation nvarchar(12) NOT NULL,
        PreviousRevision bigint NULL,
        NewRevision bigint NOT NULL,
        PreviousTargetOkPieces decimal(18,3) NULL,
        NewTargetOkPieces decimal(18,3) NULL,
        PreviousShiftCount decimal(9,3) NULL,
        NewShiftCount decimal(9,3) NULL,
        PreviousProducedPieces decimal(18,3) NULL,
        NewProducedPieces decimal(18,3) NULL,
        PreviousRejects decimal(18,3) NULL,
        NewRejects decimal(18,3) NULL,
        PreviousBadmark decimal(18,3) NULL,
        NewBadmark decimal(18,3) NULL,
        Actor nvarchar(256) NOT NULL,
        OccurredUtc datetime2(3) NOT NULL
            CONSTRAINT DF_ManualEntryAudit_OccurredUtc DEFAULT SYSUTCDATETIME(),
        CONSTRAINT CK_ManualEntryAudit_Operation CHECK (Operation IN (N'Created', N'Updated')),
        CONSTRAINT CK_ManualEntryAudit_Revision CHECK (NewRevision > 0)
    );

    CREATE INDEX IX_ManualEntryAudit_ReportKey
        ON dbo.ManualEntryAudit (ReportDate, Workplace, AuditId DESC);
END;
GO

IF OBJECT_ID(N'dbo.ManualEntry', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ManualEntry
    (
        ReportDate date NOT NULL,
        Workplace nvarchar(120) NOT NULL,
        TargetOkPieces decimal(18,3) NULL,
        ShiftCount decimal(9,3) NULL,
        ProducedPieces decimal(18,3) NULL,
        Rejects decimal(18,3) NULL,
        Badmark decimal(18,3) NULL,
        Revision bigint NOT NULL,
        CreatedBy nvarchar(256) NOT NULL,
        CreatedUtc datetime2(3) NOT NULL,
        UpdatedBy nvarchar(256) NOT NULL,
        UpdatedUtc datetime2(3) NOT NULL,
        CONSTRAINT PK_ManualEntry PRIMARY KEY (ReportDate, Workplace),
        CONSTRAINT CK_ManualEntry_Revision CHECK (Revision > 0)
    );
END;
GO

/*
Suggested permissions for the app's separate database identity:
- SELECT, INSERT, UPDATE on dbo.ManualEntry
- SELECT, INSERT on dbo.ManualEntryAudit
- No permissions on DBCZMC01.ACTIN.
For audit immutability, deny UPDATE/DELETE on dbo.ManualEntryAudit to the runtime identity.
Provision permissions through DBA-approved deployment, not from the application.
*/
