using System.ComponentModel.DataAnnotations.Schema;

namespace WordCraft.Data.Models.Users;

public class TranslatorHistory
{
    public Guid Id { get; set; } // Primary key
    public Guid UserId { get; set; } // Foreign key to User table
    public bool IsWorking { get; set; } // Indicates if the translator is working
    public DateTime TimeChanged { get; set; } // Time when the status was changed
    public string? Comment { get; set; } // Comment (Max length 512)

    [NotMapped]
    public virtual User User { get; set; }
}