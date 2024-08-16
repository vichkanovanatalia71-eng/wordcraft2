using System.ComponentModel.DataAnnotations.Schema;

namespace WordCraft.Data.Models.Users;

public class UserDeviceToken
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string? Token { get; set; }
    public string DeviceId { get; set; }

    [NotMapped]
    public virtual User User { get; set; }
}