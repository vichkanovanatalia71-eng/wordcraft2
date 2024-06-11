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
using WordCraft.Mailer.Services;
using WordCraft.Models.Auth;
using WordCraft.Models.Mailer;

namespace WordCraft.Auth.Services;
using System.IdentityModel.Tokens.Jwt;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IUserRoleRepository _userRoleRepository;
    private readonly AuthOptions _authOptions;
    private readonly IMailerService _mailerService;
    
    public AuthService(IUserRepository userRepository, IUserRoleRepository userRoleRepository, IOptions<AuthOptions> authOptions, IMailerService mailerService)
    {
        _userRepository = userRepository;
        _userRoleRepository = userRoleRepository;
        _authOptions = authOptions.Value;
        _mailerService = mailerService;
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

        var otpCode = new Random().Next(10000, 99999).ToString();
        
        var newUser = new User
        {
            FirstName = signUpUserRequest.FirstName,
            LastName = signUpUserRequest.LastName,
            Email = signUpUserRequest.Email,
            Password = HashPasswordGenerator.GenerateHash(signUpUserRequest.Password),
            Phone = signUpUserRequest.Phone,
            Otp = otpCode,
            OtpExpiredAt = DateTime.UtcNow.AddHours(1)
        };
        
        await CreateUserAsync(newUser);
        // send otp email
        await SendOtpToEmailAsync(newUser.Email, newUser.Otp);
        return newUser;
    }

    public async Task ConfirmEmailAsync(ConfirmEmailRequest confirmEmailRequest)
    {
        var user = await _userRepository.GetUserByEmailAsync(confirmEmailRequest.Email);
        if (user == null || confirmEmailRequest.Otp != user.Otp || !(user.OtpExpiredAt > DateTime.UtcNow))
        {
            throw new BadRequestException("Wrong code or code expired");
        }
        if (user.EmailConfirmed)
        {
            throw new BadRequestException("Email already confirmed");
        }

        user.EmailConfirmed = true;
        await _userRepository.UpdateUserAsync(user);
    }

    public async Task ResendEmailConfirmation(ResendConfirmEmailRequest request)
    {
        var user = await _userRepository.GetUserByEmailAsync(request.Email);
        if (user == null)
        {
            throw new BadRequestException("Wrong user");
        }
        if (user.EmailConfirmed)
        {
            throw new BadRequestException("Email already confirmed");
        }
        
        var otpCode = new Random().Next(10000, 99999).ToString();
        user.Otp = otpCode;
        user.OtpExpiredAt = DateTime.UtcNow.AddHours(1);
        await SendOtpToEmailAsync(user.Email, user.Otp);

        await _userRepository.UpdateUserAsync(user);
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
            expires: DateTime.UtcNow.AddDays(1),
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

    private async Task SendOtpToEmailAsync(string email, string code)
    {
        var res = await _mailerService.SendEmailAsync(new SendEmailModel()
        {
            MailTo = email,
            Subject = "Your one time password",
            Body = $"<h2>{code}</h2>"
        });
        
        Console.WriteLine(res);
    }
}
