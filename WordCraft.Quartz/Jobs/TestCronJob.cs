using Quartz;
using WordCraft.Mailer.Services;
using WordCraft.Models.Mailer;
using WordCraft.RabbitMq.Services;

namespace WordCraft.Quartz.Jobs;

[DisallowConcurrentExecution]
public class TestCronJob : IJob
{
    private readonly IMailerService _mailerService;
    private readonly IRabbitMqService _rabbitMqService;

    public TestCronJob(IMailerService mailerService, IRabbitMqService rabbitMqService)
    {
        _mailerService = mailerService;
        _rabbitMqService = rabbitMqService;
    }
    public async Task Execute(IJobExecutionContext context)
    {
        var res = await _mailerService.SendEmailAsync(new SendEmailModel()
        {
            MailTo = "edsilenko@gmail.com",
            Subject = "Test cron job",
            Body = "<h2>Cron job done</h2>"
        });
        
        await _rabbitMqService.ClearDelayQueueAsync();
    }
}