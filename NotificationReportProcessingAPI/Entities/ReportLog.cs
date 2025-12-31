namespace NotificationReportProcessingAPI.Entities;

public class ReportLog
{
    public int Id { get; set; }
    public DateTime RunDate { get; set; }
    public string Status { get; set; } = null!;
    public string Result { get; set; } = null!;
}