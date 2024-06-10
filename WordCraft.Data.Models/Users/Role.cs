using System.ComponentModel.DataAnnotations.Schema;

namespace WordCraft.Data.Models.Users;

public class Role
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    
    [NotMapped]
    public virtual ICollection<UserRole> UserRoles { get; set; }
}