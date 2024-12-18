using AutoMapper;
using WordCraft.Constants.Enums;
using WordCraft.Data.Access.Repositories.UserPlans;
using WordCraft.Data.Models.Plans;
using WordCraft.Exceptions.Exceptions;
using WordCraft.Extensions;
using WordCraft.Models.UserPlans;

namespace WordCraft.UserPlans.Services;

public class PlanService : IPlanService
{
    private readonly IPlanRequestRepository _planRequestRepository;
    private readonly IMapper _mapper;

    public PlanService(IPlanRequestRepository planRequestRepository, IMapper mapper)
    {
        _planRequestRepository = planRequestRepository;
        _mapper = mapper;
    }

    public async Task AddPlanRequestAsync(OrderPlanRequest planRequest)
    {
        var planIds = EnumExtension.GetIntEnumIds<Plans>();
        if (planRequest.PlanId != null && !planIds.Contains((int)planRequest.PlanId))
        {
            throw new BadRequestException("Не вірний planId", "9006");
        }
        
        var newPlanRequest = _mapper.Map<PlanRequest>(planRequest);
        await _planRequestRepository.AddPlanRequestAsync(newPlanRequest);
    }

    public async Task RemovePlanRequestAsync(Guid requestPlanId)
    {
        var plan = await _planRequestRepository.GetPlanRequestByIdAsync(requestPlanId);
        if (plan == null)
        {
            throw new BadRequestException("Не знайдено RequestPlanId", "9007");
        }

        await _planRequestRepository.RemovePlanRequestAsync(plan);
    }
}