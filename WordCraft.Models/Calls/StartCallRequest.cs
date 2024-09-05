namespace WordCraft.Models.Calls;

public class StartCallRequest
{
    public string UniqueId { get; set; }
    public Guid RequesterId { get; set; }
    public Guid ReceiverId { get; set; }
    public Guid? GuestId { get; set; }
    public byte CallType { get; set; }
    public int? OrderId { get; set; }
}