using System.Net.Http.Headers;
using System.Text;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using WordCraft.Constants;
using RabbitMQ.Client;
using WordCraft.Models.RabbitMq;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace WordCraft.RabbitMq.Services;

public class RabbitMqService : IRabbitMqService
{
    private readonly RabbitMqOptions _rabbitMqOptions;
    private readonly ConnectionFactory _connectionFactory;

    public RabbitMqService(IOptions<RabbitMqOptions> rabbitMqOptions)
    {
        _rabbitMqOptions = rabbitMqOptions.Value;
        _connectionFactory = new ConnectionFactory
        {
            HostName = _rabbitMqOptions.HostName,
            Port = _rabbitMqOptions.Port,
            UserName = _rabbitMqOptions.UserName,
            Password = _rabbitMqOptions.Password,
            VirtualHost = "/",
            Ssl = new SslOption()
            {
                Enabled = false,
                ServerName = _rabbitMqOptions.HostName
            }
        };
    }
    
    public async Task SendMessage(object obj, TimeSpan delay, string? messageId = null)
    {
        var message = JsonSerializer.Serialize(obj);
        await SendMessage(message, delay, messageId);
    }

    public async Task SendMessage(string message, TimeSpan delay, string? messageId = null)
    {
        using var connection = await _connectionFactory.CreateConnectionAsync();
        using var channel = await connection.CreateChannelAsync();
        
        var time = DateTime.UtcNow.Add(delay).ToString("HH:mm:ss");
        
        const string mainQueueName = RabbitMqQueueNames.MainQueueName;
        var delayQueueName = $"{RabbitMqQueueNames.DelayQueueName}{time}_{delay.TotalMinutes}";
        var delayQueueArgs = new Dictionary<string, object>
        {
            { "x-dead-letter-exchange", "" },
            { "x-dead-letter-routing-key", mainQueueName },
            { "x-message-ttl", (int)delay.TotalMilliseconds }
        };
        
        await channel.QueueDeclareAsync(queue: delayQueueName,
            durable: false,
            exclusive: false,
            autoDelete: false,
            arguments: delayQueueArgs);

        var body = Encoding.UTF8.GetBytes(message);
        
        var basicProperties = new BasicProperties()
        {
            MessageId = messageId
        };
        var addr = new PublicationAddress(exchangeType: "", exchangeName: "", routingKey: delayQueueName);
        await channel.BasicPublishAsync(addr, basicProperties, body, CancellationToken.None);
        
        await channel.CloseAsync();
        await connection.CloseAsync();
    }

    public async Task ClearDelayQueueAsync()
    {
        using var connection = await _connectionFactory.CreateConnectionAsync();
        using var channel = await connection.CreateChannelAsync();

        var queues = await GetQueuesAsync();

        if (queues != null)
            foreach (var queueName in queues.Where(queueName =>
                         queueName.Name.StartsWith(RabbitMqQueueNames.DelayQueueName)))
            {
                await channel.QueueDeleteAsync(queueName.Name);
            }

        await channel.CloseAsync();
        await connection.CloseAsync();
    }
    

    public async Task<List<RabbitMqQueue>?> GetQueuesAsync()
    {
        using var client = new HttpClient();
        var authToken = Convert.ToBase64String(System.Text.Encoding.ASCII.GetBytes($"{_rabbitMqOptions.UserName}:{_rabbitMqOptions.Password}"));
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", authToken);

        var response = await client.GetStringAsync($"https://{_rabbitMqOptions.HostName}/api/queues");
        return JsonConvert.DeserializeObject<List<RabbitMqQueue>>(response);
    }
}
