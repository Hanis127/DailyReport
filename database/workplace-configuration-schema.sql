/*
Time-aware Workplace configuration schema for the DailyReport application database.
Run ONLY while connected to the dedicated DailyReport database on the app SQL Server.
This script does not connect to, read from, or modify DBCZMC01.ACTIN.
Initial reviewed history is inserted separately by workplace-configuration-seed.sql.
*/
SET NOCOUNT ON;
GO

IF DB_NAME() <> N'DailyReport'
    THROW 51020, 'Refusing to create Workplace configuration outside the DailyReport database.', 1;
GO

IF OBJECT_ID(N'dbo.WorkplaceConfig', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.WorkplaceConfig
    (
        WorkplaceId int IDENTITY(1,1) NOT NULL
            CONSTRAINT PK_WorkplaceConfig PRIMARY KEY,
        WorkplaceName nvarchar(200) NOT NULL,
        VisibleFrom date NOT NULL,
        VisibleTo date NULL,
        IsEnabled bit NOT NULL
            CONSTRAINT DF_WorkplaceConfig_IsEnabled DEFAULT (1),
        CreatedUtc datetime2(3) NOT NULL
            CONSTRAINT DF_WorkplaceConfig_CreatedUtc DEFAULT SYSUTCDATETIME(),
        UpdatedUtc datetime2(3) NOT NULL
            CONSTRAINT DF_WorkplaceConfig_UpdatedUtc DEFAULT SYSUTCDATETIME(),
        CONSTRAINT UQ_WorkplaceConfig_WorkplaceName UNIQUE (WorkplaceName),
        CONSTRAINT CK_WorkplaceConfig_VisibilityRange
            CHECK (VisibleTo IS NULL OR VisibleTo >= VisibleFrom)
    );
END;
GO

IF OBJECT_ID(N'dbo.WorkplaceDivisionHistory', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.WorkplaceDivisionHistory
    (
        WorkplaceDivisionHistoryId bigint IDENTITY(1,1) NOT NULL
            CONSTRAINT PK_WorkplaceDivisionHistory PRIMARY KEY,
        WorkplaceId int NOT NULL,
        DivisionName nvarchar(50) NULL,
        DivisionOrder int NOT NULL,
        WorkplaceOrder int NOT NULL,
        ValidFrom date NOT NULL,
        ValidTo date NULL,
        CreatedUtc datetime2(3) NOT NULL
            CONSTRAINT DF_WorkplaceDivisionHistory_CreatedUtc DEFAULT SYSUTCDATETIME(),
        CONSTRAINT FK_WorkplaceDivisionHistory_WorkplaceConfig
            FOREIGN KEY (WorkplaceId) REFERENCES dbo.WorkplaceConfig(WorkplaceId),
        CONSTRAINT CK_WorkplaceDivisionHistory_ValidityRange
            CHECK (ValidTo IS NULL OR ValidTo >= ValidFrom),
        CONSTRAINT CK_WorkplaceDivisionHistory_DisplayOrder
            CHECK (DivisionOrder > 0 AND WorkplaceOrder > 0),
        CONSTRAINT UQ_WorkplaceDivisionHistory_Workplace_ValidFrom
            UNIQUE (WorkplaceId, ValidFrom)
    );

    CREATE INDEX IX_WorkplaceDivisionHistory_Validity
        ON dbo.WorkplaceDivisionHistory (WorkplaceId, ValidFrom, ValidTo)
        INCLUDE (DivisionName, DivisionOrder, WorkplaceOrder);
END;
GO

/*
Prevent overlapping division assignments for the same Workplace.
Adjacent periods are allowed, e.g. MP through 2026-11-30 and BG from 2026-12-01.
*/
CREATE OR ALTER TRIGGER dbo.TR_WorkplaceDivisionHistory_NoOverlap
ON dbo.WorkplaceDivisionHistory
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS
    (
        SELECT 1
        FROM inserted AS i
        INNER JOIN dbo.WorkplaceDivisionHistory AS h
            ON h.WorkplaceId = i.WorkplaceId
           AND h.WorkplaceDivisionHistoryId <> i.WorkplaceDivisionHistoryId
           AND i.ValidFrom <= ISNULL(h.ValidTo, CONVERT(date, '99991231'))
           AND h.ValidFrom <= ISNULL(i.ValidTo, CONVERT(date, '99991231'))
    )
    BEGIN
        THROW 51021, 'A Workplace cannot have overlapping Division history periods.', 1;
    END;
END;
GO
