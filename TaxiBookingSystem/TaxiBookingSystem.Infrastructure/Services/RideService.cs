using TaxiBookingSystem.Application.Interfaces;
using TaxiBookingSystem.Domain.Entities;
using TaxiBookingSystem.Infrastructure.Persistence;

namespace TaxiBookingSystem.Infrastructure.Services;

public class RideService : IRideService
{
    private readonly ApplicationDbContext _context;

    public RideService(ApplicationDbContext context)
    {
        _context = context;
    }

    public Ride CreateRide(string pickup, string drop)
    {
        if (string.IsNullOrWhiteSpace(pickup))
            throw new ArgumentException("Pickup location is required");

        if (string.IsNullOrWhiteSpace(drop))
            throw new ArgumentException("Drop location is required");

        var ride = new Ride
        {
            Id = Guid.NewGuid(),
            PickupLocation = pickup,
            DropLocation = drop,
            Status = RideStatus.Requested,
            CreatedAt = DateTime.UtcNow,
            PassengerId = Guid.NewGuid() // In production, use authenticated user ID
        };

        _context.Rides.Add(ride);
        _context.SaveChanges();

        return ride;
    }

    public Ride AssignDriver(Guid rideId, Guid driverId)
    {
        var ride = _context.Rides.Find(rideId);

        if (ride == null)
            throw new KeyNotFoundException($"Ride with ID {rideId} not found");

        if (ride.Status != RideStatus.Requested)
            throw new InvalidOperationException($"Cannot assign driver to ride in {ride.Status} status. Expected Requested status.");

        ride.DriverId = driverId;
        ride.Status = RideStatus.Assigned;

        _context.SaveChanges();

        return ride;
    }

    public Ride UpdateRideStatus(Guid rideId, RideStatus status)
    {
        var ride = _context.Rides.Find(rideId);

        if (ride == null)
            throw new KeyNotFoundException($"Ride with ID {rideId} not found");

        // Validate status workflow: Requested -> Assigned -> InProgress -> Completed
        if (!IsValidStatusTransition(ride.Status, status))
            throw new InvalidOperationException($"Cannot transition ride from {ride.Status} to {status}. Invalid state transition.");

        ride.Status = status;

        _context.SaveChanges();

        return ride;
    }

    /// <summary>
    /// Validates allowed status transitions in the ride lifecycle.
    /// Workflow: Requested -> Assigned -> InProgress -> Completed
    /// </summary>
    private static bool IsValidStatusTransition(RideStatus currentStatus, RideStatus newStatus)
    {
        return currentStatus switch
        {
            RideStatus.Requested => newStatus == RideStatus.Assigned,
            RideStatus.Assigned => newStatus == RideStatus.InProgress,
            RideStatus.InProgress => newStatus == RideStatus.Completed,
            RideStatus.Completed => false, // No transitions from Completed
            _ => false
        };
    }
}
