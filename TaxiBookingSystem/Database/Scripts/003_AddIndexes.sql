-- 003_AddIndexes.sql
-- Adds indexes to optimize common queries.

IF NOT EXISTS (SELECT 1 FROM dbo.SchemaVersions WHERE ScriptName = '003_AddIndexes.sql')
BEGIN
    IF NOT EXISTS (
        SELECT 1
        FROM sys.indexes
        WHERE name = 'IX_Rides_Status_CreatedAt'
          AND object_id = OBJECT_ID('dbo.Rides')
    )
    BEGIN
        CREATE INDEX IX_Rides_Status_CreatedAt
            ON dbo.Rides (Status, CreatedAt DESC);
    END;

    IF OBJECT_ID(N'dbo.DriverAvailability', N'U') IS NOT NULL
       AND NOT EXISTS (
           SELECT 1
           FROM sys.indexes
           WHERE name = 'IX_DriverAvailability_DriverId_IsAvailable'
             AND object_id = OBJECT_ID('dbo.DriverAvailability')
       )
    BEGIN
        CREATE INDEX IX_DriverAvailability_DriverId_IsAvailable
            ON dbo.DriverAvailability (DriverId, IsAvailable);
    END;

    INSERT INTO dbo.SchemaVersions (ScriptName, AppliedOn)
    VALUES ('003_AddIndexes.sql', GETUTCDATE());
END;
GO
