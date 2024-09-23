using WordCraft.Models.RabbitMq;

namespace WordCraft.RabbitMq.Services;

public interface IRabbitMqService
{
    Task<List<RabbitMqQueue>?> GetQueuesAsync();
    Task ClearDelayQueueAsync();
    Task SendMessage(string message, string messageId, TimeSpan delay);
    Task SendMessage(object obj, string messageId, TimeSpan delay);
}