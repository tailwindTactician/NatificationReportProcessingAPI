using NotificationReportProcessingAPI.DTOs;

namespace NotificationReportProcessingAPI.Interfaces;

public interface IReportLogService
{
    Task<IEnumerable<ReportLogDto>> GetAllAsync();
}