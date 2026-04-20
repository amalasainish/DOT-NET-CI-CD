-- 002_SeedData.sql
-- Seeds baseline users, availability, and a sample ride in an idempotent way.

IF NOT EXISTS (SELECT 1 FROM dbo.SchemaVersions WHERE ScriptName = '002_SeedData.sql')
BEGIN
    DECLARE @PassengerId UNIQUEIDENTIFIER = NEWID();
    DECLARE @DriverOneId UNIQUEIDENTIFIER = NEWID();
    DECLARE @DriverTwoId UNIQUEIDENTIFIER = NEWID();

    IF NOT EXISTS (SELECT 1 FROM dbo.Users)
    BEGIN
        INSERT INTO dbo.Users (Id, Name, Role, CreatedAt)
        VALUES
            (@PassengerId, 'John Doe', 'Passenger', GETUTCDATE()),
            (@DriverOneId, 'Alice Smith', 'Driver', GETUTCDATE()),
            (@DriverTwoId, 'Robert Brown', 'Driver', GETUTCDATE());
    END;

    INSERT INTO dbo.DriverAvailability (Id, DriverId, IsAvailable, UpdatedAt)
    SELECT NEWID(), u.Id, 1, GETUTCDATE()
    FROM dbo.Users u
    WHERE u.Role = 'Driver'
      AND NOT EXISTS (
          SELECT 1
          FROM dbo.DriverAvailability da
          WHERE da.DriverId = u.Id
      );

    IF NOT EXISTS (SELECT 1 FROM dbo.Rides)
    BEGIN
        INSERT INTO dbo.Rides (Id, PickupLocation, DropLocation, Status, CreatedAt, DriverId)
        VALUES (NEWID(), 'Location A', 'Location B', 0, GETUTCDATE(), NULL);
    END;

    INSERT INTO dbo.SchemaVersions (ScriptName, AppliedOn)
    VALUES ('002_SeedData.sql', GETUTCDATE());
END;
GO
