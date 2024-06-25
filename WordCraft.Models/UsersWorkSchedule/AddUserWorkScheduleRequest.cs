namespace WordCraft.Models.UsersWorkSchedule;

public class AddUserWorkScheduleRequest
{
    public Guid UserId { get; set; }
    public DateTime StartAt { get; set; }
    public DateTime FinishAt { get; set; }
}