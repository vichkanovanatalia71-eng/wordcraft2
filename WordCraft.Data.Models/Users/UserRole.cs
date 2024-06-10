using System.ComponentModel.DataAnnotations.Schema;

namespace WordCraft.Data.Models.Users;

public class UserRole
{
    public Guid UserId { get; set; }
    public int RoleId { get; set; }
    
    [NotMapped]
    public virtual User Users { get; set; }
    [NotMapped]
    public virtual Role Roles { get; set; }
}
