using WordCraft.Data.Models.Companies;

namespace WordCraft.Data.Access.Repositories.Companies;

public interface ICompanyUserRepository
{
    IQueryable<CompanyUser> GetCompanyUserAsync();
    Task AddCompanyUserAsync(CompanyUser company);

    Task AddCompaniesUserAsync(List<CompanyUser> companies);

    Task UpdateCompanyUserAsync(CompanyUser company);

    Task DeleteCompanyUserAsync(CompanyUser companyUser);
}