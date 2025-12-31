namespace NotificationReportProcessingAPI.DTOs;

public class UserNotificationDto
{
    public int Id { get; set; }
    public string Text { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public bool IsRead { get; set; }

    public int NotificationTypeId { get; set; }
    public string NotificationTypeName { get; set; } = null!;
}