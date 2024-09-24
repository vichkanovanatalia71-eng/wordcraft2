using WordCraft.Models.RabbitMq;

namespace WordCraft.RabbitMq.Services;

public interface IRabbitMqService
{
    Task<List<RabbitMqQueue>?> GetQueuesAsync();
    Task ClearDelayQueueAsync();
    Task SendMessage(string message, TimeSpan delay, string? messageId = null);
    Task SendMessage(object obj, TimeSpan delay, string? messageId = null);
}