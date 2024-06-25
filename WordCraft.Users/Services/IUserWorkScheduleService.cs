using WordCraft.Models.UsersWorkSchedule;

namespace WordCraft.Users.Services;

public interface IUserWorkScheduleService
{
    Task<List<UserWorkScheduleDto>> GetUserWorkScheduleByUserIdAsync(Guid userId);
    Task RemoveUserWorkScheduleByIdAsync(int id);
    Task<UserWorkScheduleDto> AddUserWorkScheduleAsync(AddUserWorkScheduleRequest request);
    Task<UserWorkScheduleDto> UpdateUserWorkScheduleAsync(UserWorkScheduleDto request);
}