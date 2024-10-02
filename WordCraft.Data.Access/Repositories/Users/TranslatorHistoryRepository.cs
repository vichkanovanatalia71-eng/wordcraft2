using Microsoft.EntityFrameworkCore;
using WordCraft.Data.DbContexts;
using WordCraft.Data.Models.Users;

namespace WordCraft.Data.Access.Repositories.Users;

public class TranslatorHistoryRepository : ITranslatorHistoryRepository
{
    private readonly WordCraftDbContext _context;

    public TranslatorHistoryRepository(WordCraftDbContext context)
    {
        _context = context;
    }
    
    public IQueryable<TranslatorHistory> GetAllTranslatorHistory()
    {
        return _context.TranslatorHistories;
    }

    public async Task AddTranslatorHistoryAsync(TranslatorHistory translatorHistory)
    {
        await _context.AddAsync(translatorHistory);
        await _context.SaveChangesAsync();
    }
    
    public async Task<List<Guid>> GetCurrentlyWorkingUsersAsync()
    {
        var latestStatuses = await _context.TranslatorHistories
            .Where(d => d.User.Disabled == false)
            .GroupBy(th => th.UserId)
            .Select(g => new
            {
                UserId = g.Key,
                LatestStatus = g.OrderByDescending(th => th.TimeChanged)
                    .Select(th => new { th.IsWorking, th.TimeChanged })
                    .FirstOrDefault()
            })
            .ToListAsync();

        var currentlyWorkingUsers = latestStatuses
            .Where(x => x.LatestStatus != null && x.LatestStatus.IsWorking)
            .Select(x => x.UserId)
            .ToList();

        return currentlyWorkingUsers;
    }
}