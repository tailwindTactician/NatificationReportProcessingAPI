namespace NotificationReportProcessingAPI.DTOs;

public class ReportLogDto
{
    public DateTime RunAt { get; set; }
    public string Status { get; set; } = null!;
    public string? Result { get; set; }
}