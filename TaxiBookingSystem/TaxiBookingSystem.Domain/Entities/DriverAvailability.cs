namespace TaxiBookingSystem.Domain.Entities;

public class DriverAvailability
{
    public Guid Id { get; set; }
    public Guid DriverId { get; set; }
    public bool IsAvailable { get; set; }
    public DateTime UpdatedAt { get; set; }
}
