using Microsoft.AspNetCore.Mvc;
using RideMatching.API.Data;
using RideMatching.API.DTOs;
using RideMatching.API.Models;
using Microsoft.AspNetCore.Authorization;

namespace RideMatching.API.Controllers;

[ApiController]
[Route("api/drivers")]
[ Authorize(Roles = "Driver") ]   
public class DriverController : ControllerBase
{
    private readonly AppDbContext _context;

    public DriverController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(Driver driver)
    {
        driver.Id = Guid.NewGuid();
        _context.Drivers.Add(driver);
        await _context.SaveChangesAsync();

        return Ok(driver);
    }

    [HttpPost("location")]
    public async Task<IActionResult> UpdateLocation(DriverLocationDto dto)
    {
        var driver = await _context.Drivers.FindAsync(dto.DriverId);

        driver.Latitude = dto.Latitude;
        driver.Longitude = dto.Longitude;
        driver.LastUpdated = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return Ok(driver);
    }
}