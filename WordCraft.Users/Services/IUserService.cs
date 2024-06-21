namespace WordCraft.Users.Services;

public interface IUserService
{
    Task UpdateUserAvatarAsync(string url, Guid userGuid);
}