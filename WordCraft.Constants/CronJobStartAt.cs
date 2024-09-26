namespace WordCraft.Constants;

public static class CronJobStartAt
{
    public static readonly int HoursFromStartOfDay = 0;
    public static readonly TimeSpan StartTimeFromDayStart = TimeSpan.FromHours(HoursFromStartOfDay);

    public static DateTime EndOfDay()
    {
        if (HoursFromStartOfDay == 0)
        {
            return DateTime.Today.AddDays(1).AddTicks(-1);
        }
        var now = DateTime.UtcNow;
        var endOfDay = now.TimeOfDay < TimeSpan.FromHours(CronJobStartAt.HoursFromStartOfDay)
            ? DateTime.Today.AddTicks(-1).AddHours(CronJobStartAt.HoursFromStartOfDay)
            : DateTime.Today.AddDays(1).AddTicks(-1).AddHours(CronJobStartAt.HoursFromStartOfDay);
        return endOfDay;
    }
}