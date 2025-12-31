using Microsoft.EntityFrameworkCore;
using NotificationReportProcessingAPI.Entities;

namespace NotificationReportProcessingAPI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<UserNotification> UserNotifications => Set<UserNotification>();
    public DbSet<NotificationType> NotificationTypes => Set<NotificationType>();
    public DbSet<ReportLog> ReportLogs => Set<ReportLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<NotificationType>()
            .HasMany(x => x.UserNotifications)
            .WithOne(x => x.NotificationType)
            .HasForeignKey(x => x.NotificationTypeId);

        base.OnModelCreating(modelBuilder);
    }
}