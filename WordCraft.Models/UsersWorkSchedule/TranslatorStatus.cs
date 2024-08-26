namespace WordCraft.Models.UsersWorkSchedule;

public class TranslatorStatus
{
    public bool IsWorking { get; set; }
    public List<UserWorkScheduleDto> WorkSchedule { get; set; }
}