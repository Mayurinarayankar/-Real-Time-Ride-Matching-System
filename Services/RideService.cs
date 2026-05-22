using RideMatching.API.Data;
using RideMatching.API.Models;
using RideMatching.API.Services;

public class RideService : IRideService
{
    private readonly AppDbContext _context;

    public RideService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<RideRequest> CreateRideRequest(Guid riderId, double lat, double lng)
    {
        var request = new RideRequest
        {
            Id = Guid.NewGuid(),
            RiderId = riderId,
            PickupLat = lat,
            PickupLng = lng,
            Status = "Pending"
        };

        _context.RideRequests.Add(request);
        await _context.SaveChangesAsync();

        return request;
    }

    public async Task<Ride> AssignRide(Guid requestId, Driver driver)
    {
        var request = await _context.RideRequests.FindAsync(requestId);

        request.Status = "Assigned";
        driver.IsAvailable = false;

        var ride = new Ride
        {
            Id = Guid.NewGuid(),
            RideRequestId = requestId,
            DriverId = driver.Id,
            RiderId = request.RiderId,
            Status = "Assigned"
        };

        _context.Rides.Add(ride);
        await _context.SaveChangesAsync();

        return ride;
    }
}