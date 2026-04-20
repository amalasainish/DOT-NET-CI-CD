namespace TaxiBookingSystem.Domain.Entities;

public class Ride
{
    public Guid Id { get; set; }
    public string PickupLocation { get; set; } = string.Empty;
    public string DropLocation { get; set; } = string.Empty;
    public RideStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public Guid? PassengerId { get; set; }
    public Guid? DriverId { get; set; }
}
