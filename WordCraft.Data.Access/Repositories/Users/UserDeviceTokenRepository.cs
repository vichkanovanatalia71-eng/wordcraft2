using WordCraft.Data.DbContexts;
using WordCraft.Data.Models.Users;

namespace WordCraft.Data.Access.Repositories.Users;

public class UserDeviceTokenRepository : IUserDeviceTokenRepository
{
    private readonly WordCraftDbContext _context;

    public UserDeviceTokenRepository(WordCraftDbContext context)
    {
        _context = context;
    }

    public IQueryable<UserDeviceToken> GetAllUserDeviceTokenByUserId(Guid userId)
    {
        return _context.UserDeviceTokens.Where(s => s.UserId == userId);
    }

    public IQueryable<UserDeviceToken> GetAllUserDeviceTokenByUsers(List<Guid> userIds)
    {
        return _context.UserDeviceTokens.Where(s => userIds.Contains(s.UserId));
    }

    public IQueryable<UserDeviceToken> GetAllUserDeviceToken()
    {
        return _context.UserDeviceTokens;
    }
    
    public async Task AddUserDeviceTokenAsync(UserDeviceToken userDeviceToken)
    {
        await _context.AddAsync(userDeviceToken);
        await _context.SaveChangesAsync();
    }
    
    public async Task UpdateUserDeviceTokenAsync(UserDeviceToken userDeviceToken)
    {
        _context.Update(userDeviceToken);
        await _context.SaveChangesAsync();
    }
}