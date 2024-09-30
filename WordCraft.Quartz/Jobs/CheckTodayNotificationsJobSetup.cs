using Microsoft.Extensions.Options;
using Quartz;

namespace WordCraft.Quartz.Jobs;

public class CheckTodayNotificationsJobSetup : IConfigureOptions<QuartzOptions>
{
    public void Configure(QuartzOptions options)
    {
        var jobKey = JobKey.Create(nameof(CheckTodayNotificationsJob));
        options.AddJob<CheckTodayNotificationsJob>(jobBuilder => jobBuilder.WithIdentity(jobKey))
            .AddTrigger(trigger =>
                trigger
                    .ForJob(jobKey)
                    .WithCronSchedule("0 0 0 * * ?"));
    }
}