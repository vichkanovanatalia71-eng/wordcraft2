using Microsoft.EntityFrameworkCore;
using WordCraft.Data.DbContexts;
using WordCraft.Data.Models.Users;

namespace WordCraft.Data.Access.Repositories.Users;

public class UserRepository : IUserRepository
{
    private readonly WordCraftDbContext _context;
    public UserRepository(WordCraftDbContext context)
    {
        _context = context;
    }
    
    public IQueryable<User> GetAllUsers()
    {
        return _context.Users;
    }
    
    public IQueryable<User> GetAllUsersWithRolesAsync()
    {
        return _context.Users
            .Include(u => u.UserRoles)
            .ThenInclude(ur => ur.Roles);
    }
    
    public IQueryable<User> GetAllUsersWithAllDataAsync()
    {
        return _context.Users
            .Include(u => u.UserRoles)
            .ThenInclude(ur => ur.Roles)
            .Include(u => u.CompanyUsers)
            .ThenInclude(u => u.Company)
            .ThenInclude(u => u.Owner)
            .Include(u => u.Company)
            .Include(r => r.UserWorkSchedule);
    }
    
    public IQueryable<User> GetAvailableTranslatorsAsync(DateTime orderDate, DateTime endTime, int orderTime, int roleId)
    {
        return _context.Users
            .Where(u => u.UserRoles.Any(ur => ur.RoleId == roleId) &&
                        !_context.Orders.Any(o => o.TranslatorId == u.Id &&
                                                  ((o.OrderDate >= orderDate && o.OrderDate < endTime) ||
                                                   (orderDate >= o.OrderDate && orderDate < o.OrderDate.AddMinutes(orderTime)))) &&
                        u.UserWorkSchedule.Any(schedule =>
                            schedule.StartAt <= orderDate && schedule.FinishAt >= endTime));
    }
    
    public IQueryable<User> GetAllUsersByRoleAsync(int roleId)
    {
        return _context.Users
            .Where(u => u.UserRoles.Any(ur => ur.RoleId == roleId));
    }

    public async Task<User?> GetUserByIdAsync(int id)
    {
        return await _context.Users
            .Include(u => u.UserRoles)
            .ThenInclude(ur => ur.Roles)
            .FirstOrDefaultAsync(u => u.UserId == id);
    }
    
    public async Task<User?> GetUserByGuidAsync(Guid id)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.Id == id);
    }
    
    public async Task<User?> GetUserWithAllDataByGuidAsync(Guid id)
    {
        return await _context.Users
            .Include(u => u.UserRoles)
            .ThenInclude(ur => ur.Roles)
            .Include(r => r.UserWorkSchedule)
            .FirstOrDefaultAsync(u => u.Id == id);
    }
    
    public async Task<User?> GetUserByEmailAsync(string email)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task AddUserAsync(User user)
    {
        await _context.AddAsync(user);
        await _context.SaveChangesAsync();
    }

    public async Task AddUsersAsync(List<User> user)
    {
        await _context.AddRangeAsync(user);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateUserAsync(User user)
    {
        _context.Update(user);
        await _context.SaveChangesAsync();
    }
}