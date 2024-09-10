using System.Text.Json.Serialization;

namespace WordCraft.Models.Calls.Dto;

public class CallCancellationDto
{
    public DateTime? UpdatedAt { get; set; }
    [JsonIgnore]
    public DateTime? FinishedAt { get; set; }
    public DateTime CreatedAt { get; set; }
    [JsonIgnore]
    public Guid RequesterId { get; set; } // Foreign key to User table
    [JsonIgnore]
    public Guid ReceiverId { get; set; } // Foreign key to User table
    public string Comment { get; set; }
    
    public UserDataDto Translator { get; set; }
}
