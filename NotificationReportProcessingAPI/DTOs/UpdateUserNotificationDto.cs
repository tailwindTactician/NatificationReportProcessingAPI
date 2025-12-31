namespace NotificationReportProcessingAPI.DTOs;

public class UpdateUserNotificationDto
{
    public string Text { get; set; } = null!;
    public bool IsRead { get; set; }
    public int NotificationTypeId { get; set; }
}