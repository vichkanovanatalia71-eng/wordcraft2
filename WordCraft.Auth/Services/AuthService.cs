using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using WordCraft.Auth.Security;
using WordCraft.Constants;
using WordCraft.Data.Access.Repositories;
using WordCraft.Data.Models.Users;
using WordCraft.Exceptions.Exceptions;
using WordCraft.Models.Auth;

namespace WordCraft.Auth.Services;
using System.IdentityModel.Tokens.Jwt;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IUserRoleRepository _userRoleRepository;
    private readonly AuthOptions _authOptions;
    
    public AuthService(IUserRepository userRepository, IUserRoleRepository userRoleRepository, IOptions<AuthOptions> authOptions)
    {
        _userRepository = userRepository;
        _userRoleRepository = userRoleRepository;
        _authOptions = authOptions.Value;
    }
    
    public async Task<SignInResponse> SignIn(SignInRequest request)
    {
        var response = new SignInResponse();
        
        var user = await _userRepository.GetAllUsersWithRolesAsync().Where(u => u.Email == request.Email).FirstOrDefaultAsync();
        if (user?.Password == null || !HashPasswordGenerator.VerifyHash(user.Password, request.Password))
        {
            throw new BadRequestException("Invalid email or password");
        }

        response.JwtToken = GenerateTokenStringByUser(user);
        response.RefreshToken = GenerateRefreshTokenString();

        return response;
    }
    
    public async Task<User> SignUpUserAsync(SignUpUserRequest signUpUserRequest)
    {
        var user = await _userRepository.GetUserByEmailAsync(signUpUserRequest.Email);
        if (user != null)
        {
            throw new BadRequestException("User already exists");
        }

        // TODO generate OTP
        
        var newUser = new User
        {
            FirstName = signUpUserRequest.FirstName,
            LastName = signUpUserRequest.LastName,
            Email = signUpUserRequest.Email,
            Password = HashPasswordGenerator.GenerateHash(signUpUserRequest.Password),
            Phone = signUpUserRequest.Phone
        };
        
        await CreateUserAsync(newUser);
        return newUser;
    }
    
    private string GenerateRefreshTokenString()
    {
        var randomNumber = new byte[64];

        using (var numberGenerator = RandomNumberGenerator.Create())
        {
            numberGenerator.GetBytes(randomNumber);
        }

        return Convert.ToBase64String(randomNumber);
    }

    public async Task<SignInResponse> RefreshToken(RefreshTokenModel model)
    {
        var principal = GetTokenPrincipal(model.JwtToken);

        var response = new SignInResponse();
        if (principal?.Identity?.Name is null)
            return response;

        /*var identityUser = await _userManager.FindByNameAsync(principal.Identity.Name);

        if (identityUser is null || identityUser.RefreshToken != model.RefreshToken || identityUser.RefreshTokenExpiry < DateTime.Now)
            return response;*/

        //response.JwtToken = GenerateTokenStringByUser("dsad@asd.cd");
        response.RefreshToken = GenerateRefreshTokenString();

        /*identityUser.RefreshToken = response.RefreshToken;
        identityUser.RefreshTokenExpiry = DateTime.Now.AddHours(12);
        await _userManager.UpdateAsync(identityUser);*/

        return response;
    }
    
    private ClaimsPrincipal? GetTokenPrincipal(string token)
    {
        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_authOptions.TokenSecret));

        var validation = new TokenValidationParameters
        {
            IssuerSigningKey = securityKey,
            ValidateLifetime = false,
            ValidateActor = false,
            ValidateIssuer = false,
            ValidateAudience = false,
        };
        return new JwtSecurityTokenHandler().ValidateToken(token, validation, out _);
    }
    
    private string GenerateTokenStringByUser(User user)
    {
        var userClaims = new List<Claim>
        {
            new (ClaimTypes.Email, user.Email),
            new (ClaimTypes.Sid, user.Id.ToString())
        };
        
        userClaims.AddRange(user.UserRoles.Select(ur => ur.Roles)
            .Select(role => new Claim(ClaimTypes.Role, role.Name)));
        
        /*userClaims.AddRange(user.UserPermissions.Select(ur => ur.Permissions)
            .Select(permission => new Claim("/permission", permission.Name)));*/

        var staticKey = _authOptions.TokenSecret;
        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(staticKey));
        var signingCred = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256Signature);

        var securityToken = new JwtSecurityToken(
            claims: userClaims,
            expires: DateTime.Now.AddDays(1),
            signingCredentials: signingCred
        );

        string tokenString = new JwtSecurityTokenHandler().WriteToken(securityToken);
        return tokenString;
    }
    
    private async Task CreateUserAsync(User user)
    {
        await _userRepository.AddUserAsync(user);

        var userRole = new UserRole
        {
            UserId = user.Id,
            RoleId = DefaultUserRole.RoleId
        };

        await _userRoleRepository.AssignRoleToUserAsync(userRole);
    }
}
