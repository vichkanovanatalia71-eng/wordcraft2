using WordCraft.Data.Models.Plans;

namespace WordCraft.Data.Access.Repositories.UserPlans;

public interface IPlanRequestRepository
{
    IQueryable<PlanRequest> GetAllPlanRequests();
    Task AddPlanRequestAsync(PlanRequest planRequest);
    Task RemovePlanRequestAsync(PlanRequest planRequest);
    Task<PlanRequest?> GetPlanRequestByIdAsync(Guid planRequestId);
}