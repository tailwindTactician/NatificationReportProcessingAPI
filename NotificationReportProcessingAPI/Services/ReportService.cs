using AutoMapper;
using Microsoft.EntityFrameworkCore;
using NotificationReportProcessingAPI.Data;
using NotificationReportProcessingAPI.DTOs;
using NotificationReportProcessingAPI.Interfaces;

namespace NotificationReportProcessingAPI.Services;

public class ReportLogService : IReportLogService
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;

    public ReportLogService(AppDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    public async Task<IEnumerable<ReportLogDto>> GetAllAsync()
        => _mapper.Map<IEnumerable<ReportLogDto>>(
            await _db.ReportLogs
                .OrderByDescending(x => x.RunDate)
                .ToListAsync());
}