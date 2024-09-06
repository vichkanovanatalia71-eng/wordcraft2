namespace WordCraft.Models.Calls;

public class UpdateCallStatusRequest
{
    public string UniqueId { get; set; }
    public byte StatusId { get; set; }
    public string? Comment { get; set; } // 400 nvarchar
}