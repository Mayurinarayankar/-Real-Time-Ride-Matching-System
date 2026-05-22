using Microsoft.AspNetCore.Mvc;
using RideMatching.API.Data;
using RideMatching.API.Models;
using RideMatching.API.Services;

namespace RideMatching.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly JwtService _jwt;

    public AuthController(AppDbContext context, JwtService jwt)
    {
        _context = context;
        _jwt = jwt;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(AppUser user)
    {
        user.Id = Guid.NewGuid();

        // NOTE: In production use BCrypt hashing
        user.PasswordHash = user.PasswordHash;

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return Ok(user);
    }

    [HttpPost("login")]
    public IActionResult Login(string username, string password)
    {
        var user = _context.Users
            .FirstOrDefault(x => x.Username == username && x.PasswordHash == password);

        if (user == null)
            return Unauthorized("Invalid credentials");

        var token = _jwt.GenerateToken(user);

        return Ok(new { token });
    }
}