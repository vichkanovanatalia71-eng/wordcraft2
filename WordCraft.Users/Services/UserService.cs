using AutoMapper;
using WordCraft.Constants.Enums;
using WordCraft.Data.Access.Repositories;
using WordCraft.Exceptions.Exceptions;
using WordCraft.Extensions.Pagination;
using WordCraft.Models.Pagination;
using WordCraft.Models.Users.Dto;

namespace WordCraft.Users.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;
    
    public UserService(IUserRepository userRepository, IMapper mapper)
    {
        _userRepository = userRepository;
        _mapper = mapper;
    }

    public async Task UpdateUserAvatarAsync(string url, Guid userGuid)
    {
        var user = await _userRepository.GetUserByGuidAsync(userGuid);
        if (user == null)
        {
            throw new BadRequestException("Wrong user");
        }

        user.AvatarUrl = url;
        await _userRepository.UpdateUserAsync(user);
    }

    public async Task<PaginatedList<TranslatorDto>> GetTranslatorsListAsync(PaginatedListSearchRequest request)
    {
        return await GetUserListByRoleAsync(request, Roles.Translator);
    }

    private async Task<PaginatedList<TranslatorDto>> GetUserListByRoleAsync(PaginatedListSearchRequest request, Roles role)
    {
        request.SearchString ??= "";
        var users = _userRepository.GetAllUsersWithRolesAsync()
            .Where(u => u.Disabled == false
                        && u.UserName.Contains(request.SearchString)
                        && u.UserRoles.Any(ur => ur.RoleId == (int)role));
        
        if (request.OrderDirection.Equals("DESC", StringComparison.CurrentCultureIgnoreCase))
        {
            users = users.OrderByDescending(u => u.UserName);
        }
        if (request.OrderDirection.Equals("ASC", StringComparison.CurrentCultureIgnoreCase))
        {
            users = users.OrderBy(u => u.UserName);
        }

        var userList = await users.ToPaginatedListAsync(request.PageIndex, request.PageSize);
        var translatorListDto = _mapper.Map<PaginatedList<TranslatorDto>>(userList);

        return translatorListDto;
    }
}