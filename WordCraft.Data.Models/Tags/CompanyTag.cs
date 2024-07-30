using System.ComponentModel.DataAnnotations.Schema;
using WordCraft.Data.Models.Companies;

namespace WordCraft.Data.Models.Tags;

public class CompanyTag
{
    public int CompanyId { get; set; }
    public int TagId { get; set; }

    [NotMapped]
    public virtual Company Company { get; set; }
    [NotMapped]
    public virtual WcTag Tag { get; set; }
}