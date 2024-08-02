using Microsoft.EntityFrameworkCore;
using WordCraft.Data.DbContexts;
using WordCraft.Data.Models.Tags;

namespace WordCraft.Data.Access.Repositories.Tags;

public class TagRepository : ITagRepository
{
    private readonly WordCraftDbContext _context;

    public TagRepository(WordCraftDbContext context)
    {
        _context = context;
    }
    
    public IQueryable<WcTag> GetAllTags()
    {
        return _context.Tags;
    }
    
    public async Task AddTagAsync(WcTag tag)
    {
        await _context.AddAsync(tag);
        await _context.SaveChangesAsync();
    }
    
    public async Task AddCompanyTagsAsync(List<CompanyTag> tags)
    {
        await _context.AddRangeAsync(tags);
        await _context.SaveChangesAsync();
    }

    public async Task RemoveCompanyTagsAsync(int companyId)
    {
        var companyTags = await _context.CompanyTags
            .Where(s => s.CompanyId == companyId)
            .ToListAsync();
        _context.RemoveRange(companyTags);
        await _context.SaveChangesAsync();
    }
    
    public async Task RemoveTagAsync(WcTag tag)
    {
        _context.Remove(tag);
        await _context.SaveChangesAsync();
    }
}