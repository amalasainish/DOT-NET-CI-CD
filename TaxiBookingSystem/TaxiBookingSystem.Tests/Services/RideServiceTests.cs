using Microsoft.EntityFrameworkCore;
using TaxiBookingSystem.Domain.Entities;
using TaxiBookingSystem.Infrastructure.Persistence;
using TaxiBookingSystem.Infrastructure.Services;
using Xunit;

namespace TaxiBookingSystem.Tests.Services;

public class RideServiceTests
{
    private ApplicationDbContext GetDbContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }

    [Fact]
    public void CreateRide_WithValidInputs_ReturnsRideWithRequestedStatus()
    {
        // Arrange
        using var context = GetDbContext();
        var service = new RideService(context);

        // Act
        var ride = service.CreateRide("Location A", "Location B");

        // Assert
        Assert.NotNull(ride);
        Assert.Equal("Location A", ride.PickupLocation);
        Assert.Equal("Location B", ride.DropLocation);
        Assert.Equal(RideStatus.Requested, ride.Status);
        Assert.NotEqual(Guid.Empty, ride.Id);
    }

    [Fact]
    public void CreateRide_WithEmptyPickup_ThrowsArgumentException()
    {
        // Arrange
        using var context = GetDbContext();
        var service = new RideService(context);

        // Act & Assert
        Assert.Throws<ArgumentException>(() => service.CreateRide("", "Location B"));
    }

    [Fact]
    public void CreateRide_WithEmptyDrop_ThrowsArgumentException()
    {
        // Arrange
        using var context = GetDbContext();
        var service = new RideService(context);

        // Act & Assert
        Assert.Throws<ArgumentException>(() => service.CreateRide("Location A", ""));
    }

    [Fact]
    public void AssignDriver_WithValidRideId_UpdatesStatusToAssigned()
    {
        // Arrange
        using var context = GetDbContext();
        var service = new RideService(context);
        var ride = service.CreateRide("Location A", "Location B");
        var driverId = Guid.NewGuid();

        // Act
        var assignedRide = service.AssignDriver(ride.Id, driverId);

        // Assert
        Assert.Equal(RideStatus.Assigned, assignedRide.Status);
        Assert.Equal(driverId, assignedRide.DriverId);
    }

    [Fact]
    public void AssignDriver_WithInvalidRideId_ThrowsKeyNotFoundException()
    {
        // Arrange
        using var context = GetDbContext();
        var service = new RideService(context);
        var invalidRideId = Guid.NewGuid();

        // Act & Assert
        Assert.Throws<KeyNotFoundException>(() => service.AssignDriver(invalidRideId, Guid.NewGuid()));
    }

    [Fact]
    public void AssignDriver_WhenAlreadyAssigned_ThrowsInvalidOperationException()
    {
        // Arrange
        using var context = GetDbContext();
        var service = new RideService(context);
        var ride = service.CreateRide("Location A", "Location B");
        var driverId = Guid.NewGuid();
        service.AssignDriver(ride.Id, driverId);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => service.AssignDriver(ride.Id, Guid.NewGuid()));
    }

    [Fact]
    public void UpdateRideStatus_WithValidTransition_UpdatesStatus()
    {
        // Arrange
        using var context = GetDbContext();
        var service = new RideService(context);
        var ride = service.CreateRide("Location A", "Location B");
        var driverId = Guid.NewGuid();
        service.AssignDriver(ride.Id, driverId);

        // Act
        var updatedRide = service.UpdateRideStatus(ride.Id, RideStatus.InProgress);

        // Assert
        Assert.Equal(RideStatus.InProgress, updatedRide.Status);
    }

    [Fact]
    public void UpdateRideStatus_WithInvalidTransition_ThrowsInvalidOperationException()
    {
        // Arrange
        using var context = GetDbContext();
        var service = new RideService(context);
        var ride = service.CreateRide("Location A", "Location B");

        // Act & Assert - Cannot transition from Requested directly to InProgress
        Assert.Throws<InvalidOperationException>(() => service.UpdateRideStatus(ride.Id, RideStatus.InProgress));
    }

    [Fact]
    public void UpdateRideStatus_ToCompleted_SucceedsAfterInProgress()
    {
        // Arrange
        using var context = GetDbContext();
        var service = new RideService(context);
        var ride = service.CreateRide("Location A", "Location B");
        var driverId = Guid.NewGuid();
        service.AssignDriver(ride.Id, driverId);
        service.UpdateRideStatus(ride.Id, RideStatus.InProgress);

        // Act
        var completedRide = service.UpdateRideStatus(ride.Id, RideStatus.Completed);

        // Assert
        Assert.Equal(RideStatus.Completed, completedRide.Status);
    }

    [Fact]
    public void UpdateRideStatus_AfterCompleted_ThrowsInvalidOperationException()
    {
        // Arrange
        using var context = GetDbContext();
        var service = new RideService(context);
        var ride = service.CreateRide("Location A", "Location B");
        var driverId = Guid.NewGuid();
        service.AssignDriver(ride.Id, driverId);
        service.UpdateRideStatus(ride.Id, RideStatus.InProgress);
        service.UpdateRideStatus(ride.Id, RideStatus.Completed);

        // Act & Assert - Cannot transition from Completed to any other status
        Assert.Throws<InvalidOperationException>(() => service.UpdateRideStatus(ride.Id, RideStatus.InProgress));
    }
}
