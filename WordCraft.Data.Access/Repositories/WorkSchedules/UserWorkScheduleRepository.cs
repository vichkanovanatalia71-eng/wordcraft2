using Microsoft.EntityFrameworkCore;
using WordCraft.Data.DbContexts;
using WordCraft.Data.Models.WorkSchedule;

namespace WordCraft.Data.Access.Repositories.WorkSchedules;

public class UserWorkScheduleRepository : IUserWorkScheduleRepository
{
    private readonly WordCraftDbContext _context;
    
    public UserWorkScheduleRepository(WordCraftDbContext context)
    {
        _context = context;
    }
    
    public IQueryable<UserWorkSchedule> GetUserWorkScheduleByUserIdAsync(Guid id)
    {
        return _context.UserWorkSchedules
            .Include(u => u.User)
            .Where(u => u.User.Id == id);
    }
    public IQueryable<UserWorkSchedule> GetUserWorkScheduleByIdAsync(int id)
    {
        return _context.UserWorkSchedules
            .Where(u => u.Id == id);
    }
    
    public async Task AddUserWorkScheduleAsync(UserWorkSchedule schedule)
    {
        await _context.AddAsync(schedule);
        await _context.SaveChangesAsync();
    }
    
    public async Task AddUserWorkSchedulesAsync(List<UserWorkSchedule> schedules)
    {
        await _context.AddRangeAsync(schedules);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateUserWorkScheduleAsync(UserWorkSchedule schedule)
    {
        _context.Update(schedule);
        await _context.SaveChangesAsync();
    }

    public async Task RemoveUserWorkScheduleAsync(UserWorkSchedule schedule)
    {
        _context.Remove(schedule);
        await _context.SaveChangesAsync();
    }
}