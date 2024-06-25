using WordCraft.Data.Models.WorkSchedule;

namespace WordCraft.Data.Access.Repositories.WorkSchedules;

public interface IUserWorkScheduleRepository
{
    IQueryable<UserWorkSchedule> GetUserWorkScheduleByUserIdAsync(Guid id);
    IQueryable<UserWorkSchedule> GetUserWorkScheduleByIdAsync(int id);
    Task AddUserWorkScheduleAsync(UserWorkSchedule schedule);
    Task UpdateUserWorkScheduleAsync(UserWorkSchedule schedule);
    Task RemoveUserWorkScheduleAsync(UserWorkSchedule schedule);
    Task AddUserWorkSchedulesAsync(List<UserWorkSchedule> schedules);
}