namespace NotificationReportProcessingAPI.DTOs;

public class CreateUserNotificationDto
{
    public string Text { get; set; } = null!;
    public int NotificationTypeId { get; set; }
}