using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaxiBookingSystem.Application.Features.Rides;
using TaxiBookingSystem.Application.Interfaces;
using TaxiBookingSystem.Domain.Entities;

namespace TaxiBookingSystem.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class RidesController : ControllerBase
{
    private readonly IRideService _rideService;
    private readonly ILogger<RidesController> _logger;

    public RidesController(IRideService rideService, ILogger<RidesController> logger)
    {
        _rideService = rideService;
        _logger = logger;
    }

    /// <summary>
    /// Create a new ride request.
    /// </summary>
    [HttpPost("request")]
    public IActionResult CreateRide(CreateRideRequest request)
    {
        try
        {
            _logger.LogInformation("Creating ride from {Pickup} to {Drop}", request.PickupLocation, request.DropLocation);
            var ride = _rideService.CreateRide(request.PickupLocation, request.DropLocation);
            return Ok(ride);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning("Validation error creating ride: {Message}", ex.Message);
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating ride");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred while creating the ride" });
        }
    }

    /// <summary>
    /// Assign a driver to a ride.
    /// </summary>
    [HttpPost("assign")]
    public IActionResult AssignDriver([FromQuery] Guid rideId, [FromQuery] Guid driverId)
    {
        try
        {
            _logger.LogInformation("Assigning driver {DriverId} to ride {RideId}", driverId, rideId);
            var ride = _rideService.AssignDriver(rideId, driverId);
            return Ok(ride);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning("Ride not found: {Message}", ex.Message);
            return NotFound(new { error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning("Invalid operation: {Message}", ex.Message);
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error assigning driver to ride");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred while assigning the driver" });
        }
    }

    /// <summary>
    /// Update ride status.
    /// </summary>
    [HttpPut("status")]
    public IActionResult UpdateStatus([FromQuery] Guid rideId, [FromQuery] RideStatus status)
    {
        try
        {
            _logger.LogInformation("Updating ride {RideId} status to {Status}", rideId, status);
            var ride = _rideService.UpdateRideStatus(rideId, status);
            return Ok(ride);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning("Ride not found: {Message}", ex.Message);
            return NotFound(new { error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning("Invalid status transition: {Message}", ex.Message);
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating ride status");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred while updating the ride status" });
        }
    }
}
