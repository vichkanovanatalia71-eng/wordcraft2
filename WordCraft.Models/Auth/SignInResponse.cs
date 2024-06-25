using WordCraft.Models.Users.Dto;

namespace WordCraft.Models.Auth;

public class SignInResponse : RefreshTokenModel
{
    public bool IsTranslator { get; set; }
    public List<RoleDto> Roles { get; set; }
}
