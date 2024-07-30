using AutoMapper;
using WordCraft.Data.Models.Tags;
using WordCraft.Models.Tags;

namespace WordCraft.Automapper.Profiles;

public class TagsProfile : Profile
{
    public TagsProfile()
    {
        CreateMap<WcTag, TagDto>().ReverseMap();
    }
}