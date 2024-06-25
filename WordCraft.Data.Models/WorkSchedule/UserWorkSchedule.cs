using System.ComponentModel.DataAnnotations.Schema;
using WordCraft.Data.Models.Users;

namespace WordCraft.Data.Models.WorkSchedule;

public class UserWorkSchedule
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public DateTime StartAt { get; set; }
    public DateTime FinishAt { get; set; }
    [NotMapped]
    public virtual User User { get; set; }
}
