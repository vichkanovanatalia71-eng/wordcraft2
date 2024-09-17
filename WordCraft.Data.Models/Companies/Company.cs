using System.ComponentModel.DataAnnotations.Schema;
using WordCraft.Data.Models.Tags;
using WordCraft.Data.Models.Users;

namespace WordCraft.Data.Models.Companies;

public class Company
{
    public int Id { get; set; }
    public Guid OwnerId { get; set; }
    public string Name { get; set; }
    public string Edrpou { get; set; }
    public string DirectorUserName { get; set; }
    public string DirectorPosition { get; set; }
    public string IBAN { get; set; }
    public string Website { get; set; }
    public Guid InviteToken { get; set; }
    public Guid CallToken { get; set; }

    [NotMapped]
    public virtual User Owner { get; set; }
    [NotMapped]
    public virtual ICollection<CompanyUser> CompanyUsers { get; set; }
    [NotMapped]
    public virtual ICollection<CompanyWorkTime> CompanyWorkTimes { get; set; }
    [NotMapped]
    public virtual ICollection<CompanyTag> CompanyTags { get; set; }
}
