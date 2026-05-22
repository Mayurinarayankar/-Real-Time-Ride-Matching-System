using Microsoft.Extensions.Hosting;
using RideMatching.API.Data;

namespace RideMatching.API.BackgroundServices;

public class RideMatchingBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;

    public RideMatchingBackgroundService(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            using var scope = _scopeFactory.CreateScope();

            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            var pendingRequests = db.RideRequests
                .Where(r => r.Status == "Pending")
                .ToList();

            foreach (var request in pendingRequests)
            {
                var driver = db.Drivers
                    .FirstOrDefault(d => d.IsAvailable);

                if (driver != null)
                {
                    request.Status = "Matched";
                    driver.IsAvailable = false;

                    db.SaveChanges();
                }
            }

            await Task.Delay(2000);
        }
    }
}