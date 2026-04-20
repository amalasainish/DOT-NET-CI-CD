namespace TaxiBookingSystem.Application.Features.Rides;

public class CreateRideRequest
{
	public string PickupLocation { get; set; } = string.Empty;
	public string DropLocation { get; set; } = string.Empty;
}
