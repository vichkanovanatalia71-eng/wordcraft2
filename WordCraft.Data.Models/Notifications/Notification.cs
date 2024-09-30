namespace WordCraft.Data.Models.Notifications;

public class Notification
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Message  { get; set; }
    public byte TypeId { get; set; }
    public TimeOnly SendTime { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public bool IsRecurring { get; set; }
    public bool IsArchived { get; set; }
}