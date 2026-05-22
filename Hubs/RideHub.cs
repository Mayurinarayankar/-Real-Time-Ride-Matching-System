using Microsoft.AspNetCore.SignalR;

namespace RideMatching.API.Hubs;

public class RideHub : Hub
{
    public async Task SendDriverLocation(string driverId, double lat, double lng)
    {
        await Clients.All.SendAsync("DriverLocationUpdated", driverId, lat, lng);
    }

    public async Task RideMatched(string rideId)
    {
        await Clients.All.SendAsync("RideMatched", rideId);
    }
}