using RideMatching.API.Models;
using RideMatching.API.Data;
using RideMatching.API.Helpers;

namespace RideMatching.API.Services;

public interface IMatchingService
{
    Task<Driver?> FindNearestDriver(double lat, double lng);
}