using WordCraft.Data.Models.Plans;
using WordCraft.Extensions.Pagination;
using WordCraft.Models.Admin;
using WordCraft.Models.Company;
using WordCraft.Models.Pagination;
using WordCraft.Models.UserPlans;
using WordCraft.Models.Users.Dto;

namespace WordCraft.Users.Services;

public interface IUserService
{
    Task UpdateUserAvatarAsync(string url, Guid userGuid);
    Task<TranslatorDto> GetTranslatorByGuidAsync(Guid id, int offset);
    Task<PaginatedList<TranslatorDto>> GetTranslatorsListAsync(PaginatedListSearchRequest request, int offset);
    Task<PaginatedList<UserPlanDto>> GetPlansListAsync(PaginatedListSearchRequest request);
    Task<PaginatedList<UserPlanModel>> GetPlanRequestsListAsync(PaginatedListSearchRequest request);
    Task<PaginatedList<WorkerDto>> GetWorkersListAsync(CompanyWorkersSearchRequest request);
    Task<PaginatedList<AdminDto>> GetAdminListAsync(PaginatedListSearchRequest request);
    Task<PaginatedList<CompanyDto>> GetCompanyListAsync(PaginatedListSearchRequest request);
    Task<PaginatedList<ClientDto>> GetClientListAsync(PaginatedListSearchRequest request);
    Task SetResponsiblePersonAsync(Guid userId, Guid companyOwnerId, bool isResponsible);
    Task Insert1000TranslatorsAsync();
    Task<ExtendedUserDto> GetUserByGuidAsync(Guid id);
    Task<TranslatorDto> AddTranslatorAsync(AddTranslatorRequest request, int offset);
    Task<AdminDto> AddAdminAsync(AddAdminRequest request);
    Task<CompanyDto> AddCompanyAsync(AddCompanyRequest request);
    Task DisableTranslatorAsync(Guid translatorId);
    Task DisableClientAsync(Guid clientId);
    Task DisableAdminAsync(Guid adminId);
    Task DisableCompanyAsync(Guid companyId);
    Task<TranslatorDto> UpdateTranslatorAsync(UpdateTranslatorRequest request, int offset);
    Task<CompanyDto> UpdateCompanyAsync(UpdateCompanyRequest request);
    Task UpdateClientPlanAsync(UpdatePlanRequest request);
    Task ResendCompanyPasswordAndQr(ResendCompanyPasswordAndQrRequest request);
}