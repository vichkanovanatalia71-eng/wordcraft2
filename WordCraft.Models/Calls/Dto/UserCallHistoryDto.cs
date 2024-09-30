using System.Text.Json.Serialization;

namespace WordCraft.Models.Calls.Dto;

public class UserCallHistoryDto
{
    public string UniqueId { get; set; }
    public int? OrderId { get; set; }
    public DateTime Date { get; set; }
    [JsonIgnore]
    public Guid RequesterId { get; set; } // Foreign key to User table
    [JsonIgnore]
    public Guid ReceiverId { get; set; } // Foreign key to User table
    
    public byte StatusId { get; set; }
    public string? Status { get; set; }
    
    public UserDataDto User { get; set; }
    [JsonIgnore]
    public UserDataDto Requester { get; set; }
    [JsonIgnore]
    public UserDataDto Receiver { get; set; }
}
