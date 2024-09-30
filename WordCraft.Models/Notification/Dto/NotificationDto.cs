namespace WordCraft.Models.Notification.Dto;

public class NotificationDto
{
    public Guid? Id { get; set; }
    public string Name { get; set; }
    public string Message  { get; set; }
    public byte TypeId { get; set; }
    public string? Type { get; set; }
    public TimeOnly SendTime { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public bool IsRecurring { get; set; }
}
