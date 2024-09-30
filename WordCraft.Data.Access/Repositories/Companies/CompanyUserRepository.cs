using Microsoft.EntityFrameworkCore;
using WordCraft.Data.DbContexts;
using WordCraft.Data.Models.Companies;

namespace WordCraft.Data.Access.Repositories.Companies;

public class CompanyUserRepository : ICompanyUserRepository
{
    private readonly WordCraftDbContext _context;

    public CompanyUserRepository(WordCraftDbContext context)
    {
        _context = context;
    }
    
    public IQueryable<CompanyUser> GetCompanyUserAsync()
    {
        return _context.CompanyUsers
            .Include(c => c.User)
            .Include(c => c.Company)
            .ThenInclude(c => c.Owner);
    }
    
    public async Task AddCompanyUserAsync(CompanyUser companyUser)
    {
        await _context.AddAsync(companyUser);
        await _context.SaveChangesAsync();
    }

    public async Task AddCompaniesUserAsync(List<CompanyUser> companyUsers)
    {
        await _context.AddRangeAsync(companyUsers);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateCompanyUserAsync(CompanyUser companyUser)
    {
        _context.Update(companyUser);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteCompanyUserAsync(CompanyUser companyUser)
    {
        _context.Remove(companyUser);
        await _context.SaveChangesAsync();
    }
}