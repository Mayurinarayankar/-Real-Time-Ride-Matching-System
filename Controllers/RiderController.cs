using Microsoft.AspNetCore.Mvc;
using RideMatching.API.DTOs;
using RideMatching.API.Services;
using Microsoft.AspNetCore.Authorization;
namespace RideMatching.API.Controllers;

[ApiController]
[Route("api/riders")]
[ Authorize(Roles = "Rider") ]
public class RiderController : ControllerBase
{
    private readonly IRideService _rideService;

    public RiderController(IRideService rideService)
    {
        _rideService = rideService;
    }

    [HttpPost("request-ride")]
    public async Task<IActionResult> RequestRide(CreateRideRequestDto dto)
    {
        var request = await _rideService.CreateRideRequest(
            dto.RiderId,
            dto.PickupLat,
            dto.PickupLng
        );

        return Ok(request);
    }
}