/*
Creates the DailyReport application database on the CURRENT SQL Server instance.
Connect SSMS to the Windows Server's SQLEXPRESS instance before executing.
This script does not reference, read, or modify ACTIN or any MES database.
It refuses to modify an existing DailyReport database.
*/
SET NOCOUNT ON;
GO

IF DB_ID(N'DailyReport') IS NOT NULL
    THROW 51010, 'Database DailyReport already exists. No changes were made.', 1;
GO

CREATE DATABASE [DailyReport];
GO

ALTER DATABASE [DailyReport] SET RECOVERY SIMPLE;
GO
