namespace WordCraft.Models.RabbitMq;

public class RabbitMqMessage
{
    public string Message { get; set; }
    public Guid? NotificationId { get; set; }
    public List<Guid>? SendToUsersList { get; set; } // if null - send to all
}