using AutoMapper;
using WordCraft.Data.Models.Companies;
using WordCraft.Models.Company;
using WordCraft.Models.Users.Dto;

namespace WordCraft.Automapper.Profiles;

public class CompanyProfile : Profile
{
    public CompanyProfile()
    {
        CreateMap<CompanyWorkTimeDto, CompanyWorkTime>().ReverseMap();
        CreateMap<Company, UserCompanyDto>()
            .ForMember(dest => dest.ContractNumber, opt => opt.MapFrom(src => src.Owner.ContractNumber))
            .ForMember(dest => dest.ContractStartAt, opt => opt.MapFrom(src => src.Owner.ContractStartAt))
            .ForMember(dest => dest.ContractFinishAt, opt => opt.MapFrom(src => src.Owner.ContractFinishAt))
            .ReverseMap();
        CreateMap<Company, CompanyDto>()
            .ForMember(dest => dest.WorkTime, opt => opt.MapFrom(src => src.CompanyWorkTimes))
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Owner.Id))
            .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Owner.UserName))
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Owner.Email))
            .ForMember(dest => dest.AvatarUrl, opt => opt.MapFrom(src => src.Owner.AvatarUrl))
            .ForMember(dest => dest.Phone, opt => opt.MapFrom(src => src.Owner.Phone))
            .ForMember(dest => dest.PlanId, opt => opt.MapFrom(src => src.Owner.PlanId))
            .ForMember(dest => dest.ContractNumber, opt => opt.MapFrom(src => src.Owner.ContractNumber))
            .ForMember(dest => dest.ContractStartAt, opt => opt.MapFrom(src => src.Owner.ContractStartAt))
            .ForMember(dest => dest.ContractFinishAt, opt => opt.MapFrom(src => src.Owner.ContractFinishAt))
            .ForMember(dest => dest.Tags, opt => opt.MapFrom(src => src.CompanyTags.Select(ct => ct.Tag)))
            .ReverseMap();
    }
}