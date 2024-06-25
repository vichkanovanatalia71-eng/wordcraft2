using AutoMapper;
using WordCraft.Data.Models.Users;
using WordCraft.Models.Users.Dto;

namespace WordCraft.Automapper.Profiles;

public class UserProfile : Profile
{
    public UserProfile()
    {
        CreateMap<User, TranslatorDto>();
    }
}