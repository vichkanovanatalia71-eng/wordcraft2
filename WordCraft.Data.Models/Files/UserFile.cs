using System.ComponentModel.DataAnnotations.Schema;
using WordCraft.Data.Models.Users;

namespace WordCraft.Data.Models.Files;

public class UserFile
{
    public int Id { get; set; }
    public string Key { get; set; }
    public string ContentType { get; set; }
    public string FileType { get; set; }
    public DateTime CreatedAt { get; set; }
    public int? UserId { get; set; }
    
    [NotMapped]
    public virtual User User { get; set; }
}
