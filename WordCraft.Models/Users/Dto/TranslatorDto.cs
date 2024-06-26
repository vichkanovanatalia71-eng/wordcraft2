using System.Text.Json.Serialization;
using WordCraft.Models.UsersWorkSchedule;

namespace WordCraft.Models.Users.Dto;

public class TranslatorDto : UserDto
{
    public Guid Id { get; set; }
    [JsonIgnore]
    public List<UserWorkScheduleDto> UserWorkSchedule { get; set; }
    public WeeklyWorkScheduleDto WeeklyWorkSchedule { get; set; }
}
