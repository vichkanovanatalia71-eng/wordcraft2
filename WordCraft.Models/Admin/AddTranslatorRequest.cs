using WordCraft.Models.UsersWorkSchedule;

namespace WordCraft.Models.Admin;

public class AddTranslatorRequest
{
    public AddUserRequest UserData { get; set; }
    public List<UserWorkScheduleBase> WorkSchedules { get; set; }
}