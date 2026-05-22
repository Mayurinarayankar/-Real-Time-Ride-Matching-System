namespace RideMatching.API.Models;

public class Ride
{
    public Guid Id { get; set; }
    public Guid RideRequestId { get; set; }
    public Guid DriverId { get; set; }
    public Guid RiderId { get; set; }
    public string Status { get; set; } = "Assigned";
}