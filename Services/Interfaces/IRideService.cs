using RideMatching.API.Data;
using RideMatching.API.Models;

namespace RideMatching.API.Services;

public interface IRideService
{
    Task<RideRequest> CreateRideRequest(Guid riderId, double lat, double lng);
    Task<Ride> AssignRide(Guid requestId, Driver driver);
}


