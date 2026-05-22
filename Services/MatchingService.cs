using RideMatching.API.Data;
using RideMatching.API.Helpers;
using RideMatching.API.Models;
using RideMatching.API.Services;

public class MatchingService : IMatchingService
{
    private readonly AppDbContext _context;

    public MatchingService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Driver?> FindNearestDriver(double lat, double lng)
    {
        var drivers = _context.Drivers
            .Where(d => d.IsAvailable)
            .ToList();

        Driver? nearest = null;
        double minDistance = double.MaxValue;

        foreach (var driver in drivers)
        {
            var dist = GeoHelper.GetDistance(lat, lng, driver.Latitude, driver.Longitude);

            if (dist < minDistance)
            {
                minDistance = dist;
                nearest = driver;
            }
        }

        return await Task.FromResult(nearest);
    }
}