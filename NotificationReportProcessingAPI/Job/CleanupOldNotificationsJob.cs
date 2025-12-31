using Microsoft.EntityFrameworkCore;
using NotificationReportProcessingAPI.Data;
using NotificationReportProcessingAPI.Entities;
using Quartz;

namespace NotificationReportProcessingAPI.Job;

public class NotificationReportJob : IJob
{
    private readonly AppDbContext _db;

    public NotificationReportJob(AppDbContext db)
    {
        _db = db;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        var count = await _db.UserNotifications.CountAsync();

        await _db.ReportLogs.AddAsync(new ReportLog
        {
            RunDate = DateTime.UtcNow,
            Status = "OK",
            Result = $"Total notifications: {count}"
        });

        await _db.SaveChangesAsync();
    }
}