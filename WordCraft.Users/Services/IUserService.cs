using WordCraft.Extensions.Pagination;
using WordCraft.Models.Pagination;
using WordCraft.Models.Users.Dto;

namespace WordCraft.Users.Services;

public interface IUserService
{
    Task UpdateUserAvatarAsync(string url, Guid userGuid);
    Task<PaginatedList<TranslatorDto>> GetTranslatorsListAsync(PaginatedListSearchRequest request);
    Task Insert1000TranslatorsAsync();
    Task<UserDto> GetUserByGuidAsync(Guid id);
}