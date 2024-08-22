using AutoMapper;
using WordCraft.Data.Models.Plans;
using WordCraft.Models.UserPlans;

namespace WordCraft.Automapper.Profiles;

public class PlanProfile : Profile
{
    public PlanProfile()
    {
        CreateMap<OrderPlanRequest, PlanRequest>().ReverseMap();
    }
}