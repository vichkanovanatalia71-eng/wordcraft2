using WordCraft.Data.Models.Users;

namespace WordCraft.Data.Access.Repositories.Users;

public interface IUserDeviceTokenRepository
{
    IQueryable<UserDeviceToken> GetAllUserDeviceTokenByUserId(Guid userId);
    IQueryable<UserDeviceToken> GetAllUserDeviceTokenByUsers(List<Guid> userIds);
    IQueryable<UserDeviceToken> GetAllUserDeviceToken();

    Task AddUserDeviceTokenAsync(UserDeviceToken userDeviceToken);

    Task UpdateUserDeviceTokenAsync(UserDeviceToken userDeviceToken);
}