using System.Text;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using WordCraft.Constants;
using WordCraft.Models.RabbitMq;
//using WordCraft.Notifications.Services;

namespace WordCraft.Notifications.Consumer;

public class RabbitMqListener : BackgroundService, IDisposable
{
    
    private IConnection _connection;
    private IChannel _channel;
    private readonly RabbitMqOptions _rabbitMqOptions;
    private readonly ConnectionFactory _connectionFactory;
    //private readonly INotificationService _notificationService;
    
    public RabbitMqListener(IOptions<RabbitMqOptions> rabbitMqOptions/*, INotificationService notificationService*/)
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
                Enabled = true,
                ServerName = _rabbitMqOptions.HostName
            }
        };
        //_notificationService = notificationService;
    }

    public override async Task StartAsync(CancellationToken cancellationToken)
    {
        _connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
        _channel = await _connection.CreateChannelAsync(cancellationToken: cancellationToken);

        await _channel.QueueDeclareAsync(
            queue: RabbitMqQueueNames.MainQueueName,
            durable: false,
            exclusive: false,
            autoDelete: false,
            arguments: null,
            cancellationToken: cancellationToken);

        await base.StartAsync(cancellationToken);
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var consumer = new AsyncEventingBasicConsumer(_channel);
        consumer.Received += async (ch, ea) =>
        {
            var content = Encoding.UTF8.GetString(ea.Body.ToArray());
            var messageId = ea.BasicProperties.MessageId;
            var objectContent = JsonConvert.DeserializeObject<RabbitMqMessage>(content);
            
            // Console.WriteLine(" [x] Received {0} at {1}", content, DateTime.Now);

            //if (objectContent != null) await _notificationService.SendMessageAsync(objectContent);

            await _channel.BasicAckAsync(ea.DeliveryTag, false, stoppingToken);
        };
        
        _channel.BasicConsumeAsync(RabbitMqQueueNames.MainQueueName, false, consumer, cancellationToken: stoppingToken);
        
        return Task.CompletedTask;
    }
    
    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        await _channel.CloseAsync(cancellationToken: cancellationToken);
        await _connection.CloseAsync(cancellationToken: cancellationToken);
        await base.StopAsync(cancellationToken);
    }
    
    public override void Dispose()
    {
        _channel?.Dispose();
        _connection?.Dispose();
        base.Dispose();
    }
}