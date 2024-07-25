using WordCraft.Models.Admin;

namespace WordCraft.Models.Users.Dto;

public class AdminDto : AdminRequest
{
    public Guid Id { get; set; }
}
