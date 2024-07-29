using WordCraft.Data.Models.Companies;

namespace WordCraft.Data.Access.Repositories.Companies;

public interface ICompanyRepository
{
    IQueryable<Company> GetCompaniesAsync();
    
    Task<Company?> GetCompanyByIdAsync(int companyId);
    Task<Company?> GetAllCompanyDataByGuidAsync(Guid id);
    
    Task AddCompanyAsync(Company company);

    Task AddCompaniesAsync(List<Company> companies);

    Task UpdateCompanyAsync(Company company);

    Task AddCompanyTimesAsync(List<CompanyWorkTime> companyWorkTimes);
    Task RemoveCompanyTimesAsync(int companyId);
}