using AutoMapper;
using WordCraft.Data.Models.Companies;
using WordCraft.Data.Models.Users;
using WordCraft.Data.Models.WorkSchedule;
using WordCraft.Models.Admin;
using WordCraft.Models.Users;
using WordCraft.Models.Users.Dto;
using WordCraft.Models.UsersWorkSchedule;

namespace WordCraft.Automapper.Profiles;

public class UserProfile : Profile
{
    public UserProfile()
    {
        CreateMap<User, TranslatorDto>();
        CreateMap<User, AdminDto>();
        CreateMap<User, ClientDto>();
        CreateMap<User, CompanyDto>();
        CreateMap<User, WorkerDto>();
        CreateMap<CompanyUser, WorkerDto>()
            .ForMember(dest => dest.UserName, src => src.MapFrom(x => x.User.UserName))
            .ForMember(dest => dest.Id, src => src.MapFrom(x => x.User.Id))
            .ForMember(dest => dest.Email, src => src.MapFrom(x => x.User.Email))
            .ForMember(dest => dest.Phone, src => src.MapFrom(x => x.User.Phone))
            .ForMember(dest => dest.AvatarUrl, src => src.MapFrom(x => x.User.AvatarUrl))
            .ReverseMap();
        CreateMap<User, UserPlanDto>()
            .ForMember(dest => dest.IsCompany, src => src.MapFrom(x => x.Company != null))
            .ForMember(dest => dest.CompanyName, src => src.MapFrom(x => x.Company.Name));
        CreateMap<User, UserDto>();
        CreateMap<User, ExtendedUserDto>();
        CreateMap<User, UpdateUserRequest>().ReverseMap();
        CreateMap<User, UpdateUserDataRequest>().ReverseMap();
        CreateMap<Role, RoleDto>();
        CreateMap<UserWorkSchedule, UserWorkScheduleDto>().ReverseMap();
    }
}