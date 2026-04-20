using TaxiBookingSystem.Domain.Entities;

namespace TaxiBookingSystem.Application.Interfaces;

public interface IRideService
{
    Ride CreateRide(string pickup, string drop);
    Ride AssignDriver(Guid rideId, Guid driverId);
    Ride UpdateRideStatus(Guid rideId, RideStatus status);
}
