using Microsoft.EntityFrameworkCore;
using RideMatching.API.Models;

namespace RideMatching.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Driver> Drivers { get; set; }
    public DbSet<Rider> Riders { get; set; }
    public DbSet<RideRequest> RideRequests { get; set; }
    public DbSet<Ride> Rides { get; set; }
    public DbSet<AppUser> Users { get; set; }
}