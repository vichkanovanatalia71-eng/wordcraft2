namespace WordCraft.Users.Services;

public interface IDeviceTokenService
{
    Task UpdateDeviceIdAsync(Guid userId, string token, string deviceId);
    Task RemoveDeviceTokenAsync(Guid userId, string deviceId);
}