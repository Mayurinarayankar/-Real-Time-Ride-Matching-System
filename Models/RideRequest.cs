namespace RideMatching.API.Models;

public class RideRequest
{
    public Guid Id { get; set; }
    public Guid RiderId { get; set; }
    public double PickupLat { get; set; }
    public double PickupLng { get; set; }
    public string Status { get; set; } = "Pending";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}