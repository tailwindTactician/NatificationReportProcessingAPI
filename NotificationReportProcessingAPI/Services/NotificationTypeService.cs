using AutoMapper;
using Microsoft.EntityFrameworkCore;
using NotificationReportProcessingAPI.Data;
using NotificationReportProcessingAPI.DTOs;
using NotificationReportProcessingAPI.Entities;
using NotificationReportProcessingAPI.Interfaces;

namespace NotificationReportProcessingAPI.Services;

public class NotificationTypeService : INotificationTypeService
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;

    public NotificationTypeService(AppDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    public async Task<IEnumerable<NotificationTypeDto>> GetAllAsync()
        => _mapper.Map<IEnumerable<NotificationTypeDto>>(
            await _db.NotificationTypes.ToListAsync());

    public async Task<NotificationTypeDto?> GetByIdAsync(int id)
    {
        var entity = await _db.NotificationTypes.FindAsync(id);
        return entity == null ? null : _mapper.Map<NotificationTypeDto>(entity);
    }

    public async Task CreateAsync(NotificationTypeDto dto)
    {
        await _db.NotificationTypes.AddAsync(
            _mapper.Map<NotificationType>(dto));

        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(int id, NotificationTypeDto dto)
    {
        var entity = await _db.NotificationTypes.FindAsync(id);
        if (entity == null) return;

        _mapper.Map(dto, entity);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _db.NotificationTypes.FindAsync(id);
        if (entity == null) return;

        _db.NotificationTypes.Remove(entity);
        await _db.SaveChangesAsync();
    }
}