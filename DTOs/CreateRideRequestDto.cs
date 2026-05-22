namespace RideMatching.API.DTOs;

public class CreateRideRequestDto
{
    public Guid RiderId { get; set; }
    public double PickupLat { get; set; }
    public double PickupLng { get; set; }
}