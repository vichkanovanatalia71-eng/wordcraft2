namespace WordCraft.Models.Calls;

public class GetCallParticipantsFromWidgetRequest
{
    public int CompanyId { get; set; }
    public Guid CallToken { get; set; }
}