namespace NotificationReportProcessingAPI.Entities;

public class NotificationType
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;

    public ICollection<UserNotification> UserNotifications { get; set; } = new List<UserNotification>();
}