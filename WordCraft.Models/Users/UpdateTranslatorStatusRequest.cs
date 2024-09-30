namespace WordCraft.Models.Users;

public class UpdateTranslatorStatusRequest
{
    public bool IsWorking { get; set; }
    public string? Comment { get; set; }
}