using AutoMapper;
using NotificationReportProcessingAPI.DTOs;
using NotificationReportProcessingAPI.Entities;

namespace NotificationReportProcessingAPI.AutoMapper;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<UserNotification, UserNotificationDto>()
            .ForMember(d => d.NotificationTypeName,
                o => o.MapFrom(s => s.NotificationType.Name));

        CreateMap<CreateUserNotificationDto, UserNotification>()
            .ForMember(d => d.CreatedAt,
                o => o.MapFrom(_ => DateTime.UtcNow))
            .ForMember(d => d.IsRead,
                o => o.MapFrom(_ => false));

        CreateMap<UpdateUserNotificationDto, UserNotification>();

        CreateMap<NotificationType, NotificationTypeDto>();
        CreateMap<NotificationTypeDto, NotificationType>();

        CreateMap<ReportLog, ReportLogDto>()
            .ForMember(d => d.RunAt,
                o => o.MapFrom(s => s.RunDate));
    }
}