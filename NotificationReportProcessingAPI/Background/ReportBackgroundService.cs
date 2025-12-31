using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using NotificationReportProcessingAPI.Data;
using NotificationReportProcessingAPI.Entities;

namespace NotificationReportProcessingAPI.Background;

public class NotificationBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;

    public NotificationBackgroundService(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            var unread = await db.UserNotifications
                .Where(x => !x.IsRead)
                .ToListAsync(stoppingToken);

            unread.ForEach(x => x.IsRead = true);

            await db.ReportLogs.AddAsync(new ReportLog
            {
                RunDate = DateTime.UtcNow,
                Status = "OK",
                Result = $"Marked as read: {unread.Count}"
            }, stoppingToken);

            await db.SaveChangesAsync(stoppingToken);

            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
        }
    }
}