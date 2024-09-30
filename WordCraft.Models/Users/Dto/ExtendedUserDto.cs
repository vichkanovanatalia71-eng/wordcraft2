using WordCraft.Models.Company;

namespace WordCraft.Models.Users.Dto;

public class ExtendedUserDto : UserDto
{
    public List<UserCompanyDto> Companies { get; set; }
}