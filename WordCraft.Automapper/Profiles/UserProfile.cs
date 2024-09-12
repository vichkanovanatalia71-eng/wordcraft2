using AutoMapper;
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
        CreateMap<User, UserPlanDto>();
        CreateMap<User, UserDto>();
        CreateMap<User, ExtendedUserDto>();
        CreateMap<User, UpdateUserRequest>().ReverseMap();
        CreateMap<User, UpdateUserDataRequest>().ReverseMap();
        CreateMap<Role, RoleDto>();
        CreateMap<UserWorkSchedule, UserWorkScheduleDto>().ReverseMap();
    }
}