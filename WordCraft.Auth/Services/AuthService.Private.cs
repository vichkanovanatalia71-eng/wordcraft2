using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.IdentityModel.Tokens;
using WordCraft.Constants;
using WordCraft.Data.Models.Users;
using WordCraft.Models.Mailer;
using System.Text;
using WordCraft.Mailer.EmailTemplates;

namespace WordCraft.Auth.Services;

public partial class AuthService : IAuthService
{
    private async Task ResendOtpAsync(User user, TemplateType template, string? email = null)
    {
        user.Otp = await GetOtpCodeAsync();
        user.OtpExpiredAt = DateTime.UtcNow.AddHours(1);

        var emailToSend = user.Email;
        
        if (email != null)
        {
            emailToSend = email;
        }
        
        Task.Run(() => SendOtpToEmailAsync(emailToSend, user.Otp, template));

        await _userRepository.UpdateUserAsync(user);
    }

    private async Task<string> GetOtpCodeAsync()
    {
        var otpCode = new Random().Next(10000, 99999).ToString();
        return await Task.Run(() => otpCode);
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
        
        var staticKey = _authOptions.TokenSecret;
        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(staticKey));
        var signingCred = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256Signature);

        var securityToken = new JwtSecurityToken(
            claims: userClaims,
            expires: DateTime.UtcNow.AddDays(1),
            signingCredentials: signingCred
        );

        var tokenString = new JwtSecurityTokenHandler().WriteToken(securityToken);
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

    private async Task SendOtpToEmailAsync(string email, string code, TemplateType templateType)
    {
        var res = await _mailerService.SendEmailAsync(new SendEmailModel()
        {
            MailTo = email,
            Subject = Templates.GetOtpTemplateSubject(templateType),
            Body = Templates.GetEmailTemplate(code, templateType)
        });
        
        Console.WriteLine(res);
    }
}