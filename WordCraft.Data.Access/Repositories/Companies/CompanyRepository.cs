using Microsoft.EntityFrameworkCore;
using WordCraft.Data.DbContexts;
using WordCraft.Data.Models.Companies;

namespace WordCraft.Data.Access.Repositories.Companies;

public class CompanyRepository : ICompanyRepository
{
    private readonly WordCraftDbContext _context;

    public CompanyRepository(WordCraftDbContext context)
    {
        _context = context;
    }

    public IQueryable<Company> GetCompaniesAsync()
    {
        return _context.Companies
            .Include(s => s.Owner)
            .Include(s => s.CompanyWorkTimes)
            .Include(s => s.CompanyTags)
            .ThenInclude(s => s.Tag);
    }
    public async Task<Company?> GetCompanyByIdAsync(int companyId)
    {
        return await _context.Companies
            .Include(s => s.Owner)
            .Include(s => s.CompanyWorkTimes)
            .Include(s => s.CompanyTags)
            .ThenInclude(s => s.Tag)
            .FirstOrDefaultAsync(s => s.Id == companyId);
    }
    public async Task<Company?> GetAllCompanyDataByGuidAsync(Guid id)
    {
        return await _context.Companies
            .Include(s => s.Owner)
            .Include(s => s.CompanyWorkTimes)
            .Include(s => s.CompanyTags)
            .ThenInclude(s => s.Tag)
            .FirstOrDefaultAsync(s => s.Owner.Id == id);
    }
    
    public async Task AddCompanyAsync(Company company)
    {
        await _context.AddAsync(company);
        await _context.SaveChangesAsync();
    }

    public async Task AddCompaniesAsync(List<Company> companies)
    {
        await _context.AddRangeAsync(companies);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateCompanyAsync(Company company)
    {
        _context.Update(company);
        await _context.SaveChangesAsync();
    }

    public async Task AddCompanyTimesAsync(List<CompanyWorkTime> companyWorkTimes)
    {
        await _context.AddRangeAsync(companyWorkTimes);
        await _context.SaveChangesAsync();
    }

    public async Task RemoveCompanyTimesAsync(int companyId)
    {
        var listOfTimes = await _context.CompanyWorkTimes
            .Where(s => s.CompanyId == companyId)
            .ToListAsync();
        _context.RemoveRange(listOfTimes);
        await _context.SaveChangesAsync();
    }
}