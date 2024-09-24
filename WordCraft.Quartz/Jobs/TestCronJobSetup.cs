using Microsoft.Extensions.Options;
using Quartz;

namespace WordCraft.Quartz.Jobs;

public class TestCronJobSetup : IConfigureOptions<QuartzOptions>
{
    public void Configure(QuartzOptions options)
    {
        var jobKey = JobKey.Create(nameof(TestCronJob));
        options.AddJob<TestCronJob>(jobBuilder => jobBuilder.WithIdentity(jobKey))
            .AddTrigger(trigger =>
                trigger
                    .ForJob(jobKey)
                    .WithCronSchedule("0 0 3 * * ?"));
    }
}