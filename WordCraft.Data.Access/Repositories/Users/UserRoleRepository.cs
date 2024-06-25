using WordCraft.Data.DbContexts;
using WordCraft.Data.Models.Users;

namespace WordCraft.Data.Access.Repositories.Users;

/// <summary>
/// Implementation of <see cref="IUserRoleRepository"/> interface
/// </summary>
public class UserRoleRepository : IUserRoleRepository
{
    private readonly WordCraftDbContext _context;
    
    public UserRoleRepository(WordCraftDbContext context)
    {
        _context = context;
    }

    public async Task AssignRoleToUserAsync(UserRole userRole)
    {
        await _context.AddAsync(userRole);
        await _context.SaveChangesAsync();
    }

    public async Task AddUserRolesAsync(List<UserRole> userRoles)
    {
        await _context.AddRangeAsync(userRoles);
        await _context.SaveChangesAsync();
    }
}
