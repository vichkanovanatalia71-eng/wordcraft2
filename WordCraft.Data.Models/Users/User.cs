using System.ComponentModel.DataAnnotations.Schema;
using WordCraft.Data.Models.Calls;
using WordCraft.Data.Models.Companies;
using WordCraft.Data.Models.Files;
using WordCraft.Data.Models.Orders;
using WordCraft.Data.Models.WorkSchedule;

namespace WordCraft.Data.Models.Users;

public class User
{
    public User GetUpdatedUser(User updatedUser)
    {
        AvatarUrl = updatedUser.AvatarUrl;
        Phone = updatedUser.Phone;
        Email = updatedUser.Email;
        UserName = updatedUser.UserName;

        return this;
    }
    
    public Guid Id { get; set; }
    public int UserId { get; set; }
    public string UserName { get; set; }
    public string Email { get; set; }
    public bool EmailConfirmed { get; set; }
    public string Password { get; set; }
    public DateTime CreatedAt { get; set; }
    public byte? PlanId { get; set; }
    public bool Disabled { get; set; }
    public DateTime? DisabledAt { get; set; }
    public string Comment { get; set; }
    public string? AvatarUrl { get; set; }
    public string Phone { get; set; }
    public string? RefreshToken { get; set; }
    public string Otp { get; set; }
    public DateTime? OtpExpiredAt { get; set; }
    public string ContractNumber { get; set; }
    public DateTime? ContractStartAt { get; set; }
    public DateTime? ContractFinishAt { get; set; }
    
    [NotMapped]
    public virtual ICollection<UserRole> UserRoles { get; set; }
    [NotMapped]
    public virtual ICollection<UserFile> UserFiles { get; set; }
    [NotMapped]
    public virtual ICollection<UserWorkSchedule> UserWorkSchedule { get; set; }
    [NotMapped]
    public virtual ICollection<Order> UserOrders { get; set; }
    [NotMapped]
    public virtual ICollection<Order> TranslatorOrders { get; set; }
    [NotMapped]
    public virtual ICollection<UserDeviceToken> UserDeviceTokens { get; set; }
    [NotMapped]
    public virtual Company Company { get; set; }
    [NotMapped]
    public virtual ICollection<CompanyUser> CompanyUsers { get; set; }
    
    [NotMapped]
    public virtual ICollection<TranslatorHistory> TranslatorHistories { get; set; }
    
    [NotMapped]
    public virtual ICollection<CallHistory> RequesterCallHistories { get; set; }
    [NotMapped]
    public virtual ICollection<CallHistory> ReceiverCallHistories { get; set; }
    [NotMapped]
    public virtual ICollection<CallHistory> GuestCallHistories { get; set; }

}