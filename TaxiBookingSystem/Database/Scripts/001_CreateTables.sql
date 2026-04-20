-- 001_CreateTables.sql
-- Creates core tables and schema version tracking in an idempotent way.

IF OBJECT_ID(N'dbo.SchemaVersions', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.SchemaVersions
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        ScriptName NVARCHAR(200) NOT NULL,
        AppliedOn DATETIME2 NOT NULL,
        CONSTRAINT UQ_SchemaVersions_ScriptName UNIQUE (ScriptName)
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.SchemaVersions WHERE ScriptName = '001_CreateTables.sql')
BEGIN
    IF OBJECT_ID(N'dbo.Rides', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.Rides
        (
            Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
            PickupLocation NVARCHAR(200) NOT NULL,
            DropLocation NVARCHAR(200) NOT NULL,
            Status INT NOT NULL,
            CreatedAt DATETIME2 NOT NULL,
            DriverId UNIQUEIDENTIFIER NULL
        );
    END;

    IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.Users
        (
            Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
            Name NVARCHAR(100) NOT NULL,
            Role NVARCHAR(20) NOT NULL,
            CreatedAt DATETIME2 NOT NULL
        );
    END;

    IF OBJECT_ID(N'dbo.DriverAvailability', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.DriverAvailability
        (
            Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
            DriverId UNIQUEIDENTIFIER NOT NULL,
            IsAvailable BIT NOT NULL,
            UpdatedAt DATETIME2 NOT NULL,
            CONSTRAINT FK_DriverAvailability_User FOREIGN KEY (DriverId) REFERENCES dbo.Users(Id)
        );
    END;

    INSERT INTO dbo.SchemaVersions (ScriptName, AppliedOn)
    VALUES ('001_CreateTables.sql', GETUTCDATE());
END;
GO
