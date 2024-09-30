using Microsoft.EntityFrameworkCore;
using WordCraft.Data.DbContexts;
using WordCraft.Data.Models.Plans;

namespace WordCraft.Data.Access.Repositories.UserPlans;

public class PlanRequestRepository : IPlanRequestRepository
{
    private readonly WordCraftDbContext _context;

    public PlanRequestRepository(WordCraftDbContext context)
    {
        _context = context;
    }

    public async Task RemovePlanRequestAsync(PlanRequest planRequest)
    {
        _context.Remove(planRequest);
        await _context.SaveChangesAsync();
    }
    
    public Task<PlanRequest?> GetPlanRequestByIdAsync(Guid planRequestId)
    {
        return _context.PlanRequests.FirstOrDefaultAsync(p => p.Id == planRequestId);
    }
    
    public IQueryable<PlanRequest> GetAllPlanRequests()
    {
        return _context.PlanRequests;
    }
    
    public async Task AddPlanRequestAsync(PlanRequest planRequest)
    {
        await _context.AddAsync(planRequest);
        await _context.SaveChangesAsync();
    }
}