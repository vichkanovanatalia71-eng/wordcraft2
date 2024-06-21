using WordCraft.Data.Access.Repositories;
using WordCraft.Exceptions.Exceptions;

namespace WordCraft.Users.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    
    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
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
}