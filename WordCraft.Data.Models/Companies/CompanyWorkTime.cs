using System.ComponentModel.DataAnnotations.Schema;

namespace WordCraft.Data.Models.Companies;

public class CompanyWorkTime
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public TimeSpan TimeStart { get; set; }
    public TimeSpan TimeEnd { get; set; }
    public int DayOfTheWeek { get; set; }

    [NotMapped]
    public virtual Company Company { get; set; }
}
