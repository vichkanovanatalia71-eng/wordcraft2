using Microsoft.EntityFrameworkCore;
using WordCraft.Data.DbContexts;
using WordCraft.Data.Models.Calls;

namespace WordCraft.Data.Access.Repositories.Calls;

public class CallsRepository : ICallsRepository
{
    private readonly WordCraftDbContext _context;

    public CallsRepository(WordCraftDbContext context)
    {
        _context = context;
    }
    
    public IQueryable<CallHistory> GetAllCallHistories()
    {
        return _context.CallHistories
            .Include(c => c.ReceiverUser)
            .ThenInclude(u => u.UserRoles)
            .Include(c => c.RequesterUser)
            .ThenInclude(u => u.UserRoles)
            .Include(c => c.GuestUser)
            .ThenInclude(u => u.UserRoles);
    }

    public async Task AddCallHistoryAsync(CallHistory callHistory)
    {
        callHistory.UpdatedAt = DateTime.UtcNow;
        callHistory.CreatedAt = DateTime.UtcNow;
        await _context.AddAsync(callHistory);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateCallHistoryAsync(CallHistory callHistory)
    {
        callHistory.UpdatedAt = DateTime.UtcNow;
        _context.Update(callHistory);
        await _context.SaveChangesAsync();
    }
}