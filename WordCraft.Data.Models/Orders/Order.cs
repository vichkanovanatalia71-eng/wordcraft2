using System.ComponentModel.DataAnnotations.Schema;
using WordCraft.Data.Models.Calls;
using WordCraft.Data.Models.Users;

namespace WordCraft.Data.Models.Orders;

public class Order
{
    public int Id { get; set; }
    public Guid UserId { get; set; }
    public Guid TranslatorId { get; set; }
    public DateTime OrderDate { get; set; }
    public string Comment { get; set; }
    public bool IsManuallyArchived { get; set; }

    // Computed property based on both manual and automatic archiving logic
    public bool IsArchived { get; private set; }
    [NotMapped]
    public virtual User User { get; set; }
    [NotMapped]
    public virtual ICollection<CallHistory> CallHistory { get; set; }
    [NotMapped]
    public virtual User Translator { get; set; }
}