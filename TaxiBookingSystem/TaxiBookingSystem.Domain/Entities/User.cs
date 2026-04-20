namespace TaxiBookingSystem.Domain.Entities;

public class User
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty; // "Passenger" or "Driver"
    public DateTime CreatedAt { get; set; }
}
