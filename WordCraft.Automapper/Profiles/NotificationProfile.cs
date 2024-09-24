
using AutoMapper;
using WordCraft.Constants.Enums;
using WordCraft.Data.Models.Notifications;
using WordCraft.Extensions;
using WordCraft.Models.Notification.Dto;

namespace WordCraft.Automapper.Profiles;

public class NotificationProfile : Profile
{
    public NotificationProfile()
    {
        CreateMap<Notification, NotificationDto>()
            .ForMember(dest => dest.Type,
                opt => opt.MapFrom(src => EnumExtension.GetEnumDescription((NotificationType)src.TypeId)))
            .ReverseMap();
    }
}
