namespace WordCraft.Models.UsersWorkSchedule;

public class WeeklyWorkScheduleDto
{
    public List<UserWorkScheduleDto> Sun { get; set; } = new List<UserWorkScheduleDto>();
    public List<UserWorkScheduleDto> Mon { get; set; } = new List<UserWorkScheduleDto>();
    public List<UserWorkScheduleDto> Tue { get; set; } = new List<UserWorkScheduleDto>();
    public List<UserWorkScheduleDto> Wed { get; set; } = new List<UserWorkScheduleDto>();
    public List<UserWorkScheduleDto> Thu { get; set; } = new List<UserWorkScheduleDto>();
    public List<UserWorkScheduleDto> Fri { get; set; } = new List<UserWorkScheduleDto>();
    public List<UserWorkScheduleDto> Sat { get; set; } = new List<UserWorkScheduleDto>();
}
