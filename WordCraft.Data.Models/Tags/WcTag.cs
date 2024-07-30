using System.ComponentModel.DataAnnotations.Schema;

namespace WordCraft.Data.Models.Tags;

public class WcTag
{
    public int Id { get; set; }
    public string Name { get; set; }

    [NotMapped]
    public virtual ICollection<CompanyTag> CompanyTags { get; set; }
}