using System.ComponentModel.DataAnnotations.Schema;
using WordCraft.Data.Models.Users;

namespace WordCraft.Data.Models.Companies;

public class CompanyUser
{
    public int Id { get; set; }
    public Guid UserId { get; set; }
    public int CompanyId { get; set; }
    public bool IsResponsible { get; set; }
    
    [NotMapped]
    public virtual User User { get; set; }
    [NotMapped]
    public virtual Company Company { get; set; }
}
