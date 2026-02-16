using WordCraft.Models.Users.Dto;

namespace WordCraft.Companies.Services;

public interface ICompanyService
{
    Task<CompanyDto> GetCompanyDataByIdAsync(int companyId);
    Task AddUserToCompanyAsync(Guid userId, int companyId, Guid inviteKey);
    Task RemoveWorkerFromCompanyAsync(Guid workerId, Guid companyId);
}