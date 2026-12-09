/*
DailyReport cell-note tables.
Run ONLY against the separately provisioned DailyReport application database.
NEVER run against DBCZMC01.ACTIN or any production MES database.
*/
SET NOCOUNT ON;
GO

IF DB_NAME() <> N'DailyReport'
    THROW 51000, 'Refusing to create DailyReport cell-note tables outside the DailyReport database.', 1;
GO

IF OBJECT_ID(N'dbo.CellNote', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CellNote
    (
        NoteId uniqueidentifier NOT NULL CONSTRAINT DF_CellNote_NoteId DEFAULT NEWSEQUENTIALID(),
        ReportYear smallint NOT NULL,
        ReportMonth tinyint NOT NULL,
        ReportDate date NULL,
        WorkplaceKey nvarchar(120) NULL,
        FieldKey nvarchar(40) NOT NULL,
        ScopeKey nvarchar(120) NULL,
        AddressDate AS ISNULL(ReportDate, CONVERT(date, '00010101', 112)) PERSISTED,
        AddressWorkplace AS ISNULL(WorkplaceKey, N'') PERSISTED,
        AddressScope AS ISNULL(ScopeKey, N'') PERSISTED,
        NoteText nvarchar(4000) NOT NULL,
        Revision bigint NOT NULL,
        CreatedBy nvarchar(256) NOT NULL,
        CreatedUtc datetime2(3) NOT NULL,
        UpdatedBy nvarchar(256) NOT NULL,
        UpdatedUtc datetime2(3) NOT NULL,
        CONSTRAINT PK_CellNote PRIMARY KEY (NoteId),
        CONSTRAINT CK_CellNote_Month CHECK (ReportMonth BETWEEN 1 AND 12),
        CONSTRAINT CK_CellNote_Year CHECK (ReportYear BETWEEN 2000 AND 2100),
        CONSTRAINT CK_CellNote_DateMonth CHECK (ReportDate IS NULL OR (YEAR(ReportDate) = ReportYear AND MONTH(ReportDate) = ReportMonth)),
        CONSTRAINT CK_CellNote_Revision CHECK (Revision > 0),
        CONSTRAINT CK_CellNote_Text CHECK (LEN(NoteText) > 0),
        CONSTRAINT CK_CellNote_Address CHECK ((ReportDate IS NOT NULL) OR (ScopeKey IS NOT NULL AND LEN(ScopeKey) > 0))
    );

    CREATE UNIQUE INDEX UX_CellNote_SemanticAddress
        ON dbo.CellNote (ReportYear, ReportMonth, AddressDate, AddressWorkplace, FieldKey, AddressScope);
    CREATE INDEX IX_CellNote_ReportMonth
        ON dbo.CellNote (ReportYear, ReportMonth, ReportDate, WorkplaceKey);
END;
GO

IF OBJECT_ID(N'dbo.CellNoteAudit', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CellNoteAudit
    (
        AuditId bigint IDENTITY(1,1) NOT NULL CONSTRAINT PK_CellNoteAudit PRIMARY KEY,
        NoteId uniqueidentifier NOT NULL,
        Operation nvarchar(12) NOT NULL,
        PreviousRevision bigint NULL,
        NewRevision bigint NOT NULL,
        PreviousText nvarchar(4000) NULL,
        NewText nvarchar(4000) NOT NULL,
        Actor nvarchar(256) NOT NULL,
        OccurredUtc datetime2(3) NOT NULL CONSTRAINT DF_CellNoteAudit_OccurredUtc DEFAULT SYSUTCDATETIME(),
        CONSTRAINT FK_CellNoteAudit_CellNote FOREIGN KEY (NoteId) REFERENCES dbo.CellNote(NoteId),
        CONSTRAINT CK_CellNoteAudit_Operation CHECK (Operation IN (N'Created', N'Updated')),
        CONSTRAINT CK_CellNoteAudit_Revision CHECK (NewRevision > 0)
    );
    CREATE INDEX IX_CellNoteAudit_NoteId ON dbo.CellNoteAudit (NoteId, AuditId DESC);
END;
GO

/* Runtime app identity: SELECT/INSERT/UPDATE on CellNote; SELECT/INSERT on CellNoteAudit.
   Deny UPDATE/DELETE on audit history. Grant no permissions on DBCZMC01.ACTIN. */
