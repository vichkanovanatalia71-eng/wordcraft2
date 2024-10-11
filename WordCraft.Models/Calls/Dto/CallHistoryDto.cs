using System.Text.Json.Serialization;

namespace WordCraft.Models.Calls.Dto;

public class CallHistoryDto
{
    public DateTime? UpdatedAt { get; set; }
    public DateTime? FinishedAt { get; set; }
    public DateTime CreatedAt { get; set; }
    [JsonIgnore]
    public Guid RequesterId { get; set; } // Foreign key to User table
    [JsonIgnore]
    public Guid ReceiverId { get; set; } // Foreign key to User table

    [JsonIgnore]
    public byte StatusId { get; set; }
    [JsonIgnore]
    public int? OrderId { get; set; }
    public string FinishedBy { get; set; }
    public TimeSpan? CallDuration { get; set; }
    
    public UserDataDto Translator { get; set; }
    public UserDataDto Client { get; set; }
}

public class UserDataDto
{
    public Guid Id { get; set; }
    public string UserName { get; set; }
    public string AvatarUrl { get; set; }
}