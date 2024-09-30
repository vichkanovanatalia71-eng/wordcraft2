using Microsoft.EntityFrameworkCore;
using WordCraft.Data.Access.Repositories.Users;
using WordCraft.Data.Models.Users;

namespace WordCraft.Users.Services;

public class DeviceTokenService : IDeviceTokenService
{
    private readonly IUserDeviceTokenRepository _userDeviceTokenRepository;

    public DeviceTokenService(IUserDeviceTokenRepository userDeviceTokenRepository)
    {
        _userDeviceTokenRepository = userDeviceTokenRepository;
    }

    public async Task UpdateDeviceIdAsync(Guid userId, string token, string deviceId)
    {
        var userDeviceToken = await _userDeviceTokenRepository.GetAllUserDeviceTokenByUserId(userId)
            .Where(s => s.DeviceId == deviceId)
            .FirstOrDefaultAsync();

        if (userDeviceToken == null)
        {
            var newDeviceToken = new UserDeviceToken()
            {
                UserId = userId,
                Token = token,
                DeviceId = deviceId
            };
            await _userDeviceTokenRepository.AddUserDeviceTokenAsync(newDeviceToken);
        }
        else
        {
            userDeviceToken.Token = token;
            await _userDeviceTokenRepository.UpdateUserDeviceTokenAsync(userDeviceToken);
        }
    }

    public async Task RemoveDeviceTokenAsync(Guid userId, string deviceId)
    {
        var userDeviceToken = await _userDeviceTokenRepository.GetAllUserDeviceTokenByUserId(userId)
            .Where(s => s.DeviceId == deviceId)
            .FirstOrDefaultAsync();
        
        if (userDeviceToken != null)
        {
            userDeviceToken.Token = null;
            await _userDeviceTokenRepository.UpdateUserDeviceTokenAsync(userDeviceToken);
        }
    }
}