using NotificationReportProcessingAPI.DTOs;

namespace NotificationReportProcessingAPI.Interfaces;

public interface IUserNotificationService
{
    Task<IEnumerable<UserNotificationDto>> GetAllAsync();
    Task<UserNotificationDto?> GetByIdAsync(int id);
    Task CreateAsync(CreateUserNotificationDto dto);
    Task UpdateAsync(int id, UpdateUserNotificationDto dto);
    Task DeleteAsync(int id);
}