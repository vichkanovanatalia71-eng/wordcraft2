namespace WordCraft.Models.Company;

public class CompanyWorkTimeDto
{
    public TimeSpan TimeStart { get; set; }
    public TimeSpan TimeEnd { get; set; }
    public int DayOfTheWeek { get; set; }
}