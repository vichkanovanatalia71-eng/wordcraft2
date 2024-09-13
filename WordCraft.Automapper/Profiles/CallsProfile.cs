using AutoMapper;
using WordCraft.Constants.Enums;
using WordCraft.Data.Models.Calls;
using WordCraft.Data.Models.Users;
using WordCraft.Models.Calls.Dto;

namespace WordCraft.Automapper.Profiles;

public class CallsProfile : Profile
{
    public CallsProfile()
    {
        CreateMap<UserDataDto, User>().ReverseMap();
        CreateMap<CallHistory, CallHistoryDto>()
            .ForMember(dest => dest.Translator, opt => opt.MapFrom<TranslatorResolver>())
            .ForMember(dest => dest.Client, opt => opt.MapFrom<ClientResolver>())
            .ReverseMap();
        CreateMap<CallHistory, CallCancellationDto>()
            .ForMember(dest => dest.Translator, opt => opt.MapFrom<CancelTranslatorResolver>())
            .ReverseMap();
        CreateMap<CallHistory, UserCallHistoryDto>()
            .ForMember(dest => dest.Date, opt => opt.MapFrom(src => src.UpdatedAt))
            .ForMember(dest => dest.Requester, opt => opt.MapFrom(src => src.RequesterUser))
            .ForMember(dest => dest.Receiver, opt => opt.MapFrom(src => src.ReceiverUser))
            .ReverseMap();
    }
}

public class TranslatorResolver : IValueResolver<CallHistory, CallHistoryDto, UserDataDto>
{
    public UserDataDto Resolve(CallHistory source, CallHistoryDto destination, UserDataDto destMember, ResolutionContext context)
    {
        var translator = source.RequesterUser.UserRoles.Any(s => s.RoleId == (int)Roles.Translator)
            ? source.RequesterUser
            : source.ReceiverUser.UserRoles.Any(s => s.RoleId == (int)Roles.Translator)
                ? source.ReceiverUser
                : null;

        return translator != null ? context.Mapper.Map<UserDataDto>(translator) : null;
    }
}

public class CancelTranslatorResolver : IValueResolver<CallHistory, CallCancellationDto, UserDataDto>
{
    public UserDataDto Resolve(CallHistory source, CallCancellationDto destination, UserDataDto destMember, ResolutionContext context)
    {
        var translator = source.RequesterUser.UserRoles.Any(s => s.RoleId == (int)Roles.Translator)
            ? source.RequesterUser
            : source.ReceiverUser.UserRoles.Any(s => s.RoleId == (int)Roles.Translator)
                ? source.ReceiverUser
                : null;

        return translator != null ? context.Mapper.Map<UserDataDto>(translator) : null;
    }
}

public class ClientResolver : IValueResolver<CallHistory, CallHistoryDto, UserDataDto>
{
    public UserDataDto Resolve(CallHistory source, CallHistoryDto destination, UserDataDto destMember, ResolutionContext context)
    {
        var client = source.RequesterUser.UserRoles.Any(s => s.RoleId == (int)Roles.User)
            ? source.RequesterUser
            : source.ReceiverUser.UserRoles.Any(s => s.RoleId == (int)Roles.User)
                ? source.ReceiverUser
                : null;

        return client != null ? context.Mapper.Map<UserDataDto>(client) : null;
    }
}
