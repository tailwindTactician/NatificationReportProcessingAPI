namespace NotificationReportProcessingAPI.Entities;

public class UserNotification
{
    public int Id { get; set; }
    public string Text { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public bool IsRead { get; set; }

    public int NotificationTypeId { get; set; }
    public NotificationType NotificationType { get; set; } = null!;
}