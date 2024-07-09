using WordCraft.Extensions.Pagination;
using WordCraft.Models.Admin;
using WordCraft.Models.Pagination;
using WordCraft.Models.Users.Dto;

namespace WordCraft.Users.Services;

public interface IUserService
{
    Task UpdateUserAvatarAsync(string url, Guid userGuid);
    Task<TranslatorDto> GetTranslatorByGuidAsync(Guid id);
    Task<PaginatedList<TranslatorDto>> GetTranslatorsListAsync(PaginatedListSearchRequest request);
    Task<PaginatedList<ClientDto>> GetClientListAsync(PaginatedListSearchRequest request);
    Task Insert1000TranslatorsAsync();
    Task<UserDto> GetUserByGuidAsync(Guid id);
    Task<TranslatorDto> AddTranslatorAsync(AddTranslatorRequest request);
    Task DisableTranslatorAsync(Guid translatorId);
    Task<TranslatorDto> UpdateTranslatorAsync(UpdateTranslatorRequest request);
}