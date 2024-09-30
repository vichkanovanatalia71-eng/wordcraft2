namespace WordCraft.Models.RabbitMq;

public class RabbitMqQueue
{
    public string Name { get; set; }
    public int Messages { get; set; }
    public int Consumers { get; set; }
}