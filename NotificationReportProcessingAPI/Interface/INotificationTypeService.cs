using NotificationReportProcessingAPI.DTOs;

namespace NotificationReportProcessingAPI.Interfaces;

public interface INotificationTypeService
{
    Task<IEnumerable<NotificationTypeDto>> GetAllAsync();
    Task<NotificationTypeDto?> GetByIdAsync(int id);
    Task CreateAsync(NotificationTypeDto dto);
    Task UpdateAsync(int id, NotificationTypeDto dto);
    Task DeleteAsync(int id);
}