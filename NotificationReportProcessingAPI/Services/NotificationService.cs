using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using NotificationReportProcessingAPI.Data;
using NotificationReportProcessingAPI.DTOs;
using NotificationReportProcessingAPI.Entities;
using NotificationReportProcessingAPI.Interfaces;

namespace NotificationReportProcessingAPI.Services;

public class UserNotificationService : IUserNotificationService
{
    private const string CacheKey = "user_notifications";

    private readonly AppDbContext _db;
    private readonly IMapper _mapper;
    private readonly IMemoryCache _cache;

    public UserNotificationService(
        AppDbContext db,
        IMapper mapper,
        IMemoryCache cache)
    {
        _db = db;
        _mapper = mapper;
        _cache = cache;
    }

    public async Task<IEnumerable<UserNotificationDto>> GetAllAsync()
    {
        if (_cache.TryGetValue(CacheKey, out IEnumerable<UserNotificationDto> cached))
            return cached;

        var entities = await _db.UserNotifications
            .Include(x => x.NotificationType)
            .ToListAsync();

        var dto = _mapper.Map<IEnumerable<UserNotificationDto>>(entities);

        _cache.Set(CacheKey, dto);

        return dto;
    }

    public async Task<UserNotificationDto?> GetByIdAsync(int id)
    {
        var entity = await _db.UserNotifications
            .Include(x => x.NotificationType)
            .FirstOrDefaultAsync(x => x.Id == id);

        return entity == null ? null : _mapper.Map<UserNotificationDto>(entity);
    }

    public async Task CreateAsync(CreateUserNotificationDto dto)
    {
        var entity = _mapper.Map<UserNotification>(dto);

        await _db.UserNotifications.AddAsync(entity);
        await _db.SaveChangesAsync();

        _cache.Remove(CacheKey);
    }

    public async Task UpdateAsync(int id, UpdateUserNotificationDto dto)
    {
        var entity = await _db.UserNotifications.FindAsync(id);
        if (entity == null) return;

        _mapper.Map(dto, entity);
        await _db.SaveChangesAsync();

        _cache.Remove(CacheKey);
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _db.UserNotifications.FindAsync(id);
        if (entity == null) return;

        _db.UserNotifications.Remove(entity);
        await _db.SaveChangesAsync();

        _cache.Remove(CacheKey);
    }
}
