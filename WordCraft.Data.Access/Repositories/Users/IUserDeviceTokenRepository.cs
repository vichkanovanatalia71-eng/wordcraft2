using WordCraft.Data.Models.Users;

namespace WordCraft.Data.Access.Repositories.Users;

public interface IUserDeviceTokenRepository
{
    IQueryable<UserDeviceToken> GetAllUserDeviceTokenByUserId(Guid userId);

    Task AddUserDeviceTokenAsync(UserDeviceToken userDeviceToken);

    Task UpdateUserDeviceTokenAsync(UserDeviceToken userDeviceToken);
}