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
}