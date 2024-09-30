using WordCraft.Models.UserPlans;

namespace WordCraft.UserPlans.Services;

public interface IPlanService
{
    Task AddPlanRequestAsync(OrderPlanRequest planRequest);
    Task RemovePlanRequestAsync(Guid requestPlanId);
}