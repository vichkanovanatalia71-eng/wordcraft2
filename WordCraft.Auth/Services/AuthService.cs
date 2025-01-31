using System.Security.Claims;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using WordCraft.Auth.Security;
using WordCraft.Constants;
using WordCraft.Constants.Enums;
using WordCraft.Data.Access.Repositories.Users;
using WordCraft.Data.Models.Users;
using WordCraft.Exceptions.Exceptions;
using WordCraft.Mailer.EmailTemplates;
using WordCraft.Mailer.Services;
using WordCraft.Models.Auth;
using WordCraft.Models.Users;
using WordCraft.Models.Users.Dto;

namespace WordCraft.Auth.Services;

public partial class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IUserRoleRepository _userRoleRepository;
    private readonly AuthOptions _authOptions;
    private readonly IMailerService _mailerService;
    private readonly IMapper _mapper;
    
    public AuthService(IUserRepository userRepository, IUserRoleRepository userRoleRepository, IOptions<AuthOptions> authOptions, IMailerService mailerService, IMapper mapper)
    {
        _userRepository = userRepository;
        _userRoleRepository = userRoleRepository;
        _authOptions = authOptions.Value;
        _mailerService = mailerService;
        _mapper = mapper;
    }
    
    public async Task<SignInResponse> SignIn(SignInRequest request)
    {
        var response = new SignInResponse();
        
        var user = await _userRepository.GetAllUsersWithAllDataAsync().Where(u => u.Email == request.Email && u.Disabled == false).FirstOrDefaultAsync();
        if (user?.Password == null || !HashPasswordGenerator.VerifyHash(user.Password, request.Password))
        {
            throw new BadRequestException("Не вірний імейл чи пароль");
        }

        if (user.CompanyUsers.Any(u => u.Company.Owner.ContractFinishAt < DateTime.UtcNow || u.Company.Owner.Disabled == false))
        {
            throw new BadRequestException("Дія договору закінчилась, зверніться до свого адміністратора");
        }

        if (user.RefreshToken == null)
        {
            var refreshToken = GenerateRefreshTokenString();
            user.RefreshToken = refreshToken;
        }
        await _userRepository.UpdateUserAsync(user);

        response.RefreshToken = user.RefreshToken;
        response.JwtToken = GenerateTokenStringByUser(user);
        response.Roles = _mapper.Map<List<RoleDto>>(user.UserRoles.Select(s => s.Roles).ToList());
        response.IsTranslator = user.UserRoles.Select(s => s.Roles).Any(r => r.Id == (int)Roles.Translator);

        return response;
    }
    
    public async Task<User> SignUpUserAsync(SignUpUserRequest signUpUserRequest)
    {
        var user = await _userRepository.GetUserByEmailAsync(signUpUserRequest.Email);
        if (user != null)
        {
            throw new BadRequestException("Такий користувач уже існує");
        }

        var otpCode = await GetOtpCodeAsync();
        
        var refreshToken = GenerateRefreshTokenString();
        
        var newUser = new User
        {
            UserName = signUpUserRequest.UserName,
            Email = signUpUserRequest.Email,
            Password = HashPasswordGenerator.GenerateHash(signUpUserRequest.Password),
            Phone = signUpUserRequest.Phone,
            Otp = otpCode,
            OtpExpiredAt = DateTime.UtcNow.AddHours(1),
            RefreshToken = HashPasswordGenerator.GenerateHash(refreshToken)
        };
        
        await CreateUserAsync(newUser);
        // send otp email
        Task.Run(() => SendOtpToEmailAsync(newUser.Email, newUser.Otp, TemplateType.SignUpTemplate));
        return newUser;
    }

    public async Task RequestResetPasswordAsync(string email)
    {
        var user = await _userRepository.GetUserByEmailAsync(email);
        if (user != null)
        {
            user.Otp = await GetOtpCodeAsync();
            user.OtpExpiredAt = DateTime.UtcNow.AddHours(1);
            
            Task.Run(() => SendOtpToEmailAsync(user.Email, user.Otp, TemplateType.ResetPasswordTemplate));

            await _userRepository.UpdateUserAsync(user);
        }
    }
    
    public async Task ChangePasswordAsync(ResetPasswordRequest request)
    {
        var user = await _userRepository.GetUserByEmailAsync(request.Email);
        if (user == null || request.Otp != user.Otp || !(user.OtpExpiredAt > DateTime.UtcNow))
        {
            throw new BadRequestException("Не вірний код або час дії коду сплинув");
        }

        user.Password = HashPasswordGenerator.GenerateHash(request.Password);
        user.OtpExpiredAt = DateTime.UtcNow.AddHours(-1);
        await _userRepository.UpdateUserAsync(user);
    }
    
    public async Task CheckOtpAsync(CheckOtpRequest request)
    {
        var user = await _userRepository.GetUserByEmailAsync(request.Email);
        if (user == null || request.Otp != user.Otp || !(user.OtpExpiredAt > DateTime.UtcNow))
        {
            throw new BadRequestException("Не вірний код або час дії коду сплинув");
        }
    }

    public async Task ConfirmEmailAsync(ConfirmEmailRequest confirmEmailRequest)
    {
        var user = await _userRepository.GetUserByEmailAsync(confirmEmailRequest.Email);
        if (user == null || confirmEmailRequest.Otp != user.Otp || !(user.OtpExpiredAt > DateTime.UtcNow))
        {
            throw new BadRequestException("Не вірний код або час дії коду сплинув");
        }
        if (user.EmailConfirmed)
        {
            throw new BadRequestException("Електронна пошта уже підтверджена");
        }

        user.EmailConfirmed = true;
        user.OtpExpiredAt = DateTime.UtcNow.AddHours(-1);
        await _userRepository.UpdateUserAsync(user);
    }

    public async Task<UserDto> UpdateUserDataAsync(Guid userId, UpdateUserDataRequest request)
    {
        var user = await _userRepository.GetUserByGuidAsync(userId);
        if (user == null)
        {
            throw new BadRequestException("Не вірний користувач");
        }

        user.UserName = request.UserName;
        user.Phone = request.Phone;
        await _userRepository.UpdateUserAsync(user);
        var userDto = _mapper.Map<UserDto>(user);
        return userDto;
    }

    public async Task RequestEmailChangeAsync(Guid userId, string email)
    {
        var newUser = await _userRepository.GetUserByEmailAsync(email);
        var user = await _userRepository.GetUserByGuidAsync(userId);
        if (user != null && newUser == null)
        {
            user.Otp = await GetOtpCodeAsync();
            user.OtpExpiredAt = DateTime.UtcNow.AddHours(1);
            
            Task.Run(() => SendOtpToEmailAsync(email, user.Otp, TemplateType.EmailUpdateTemplate));

            await _userRepository.UpdateUserAsync(user);
        }
    }

    public async Task ResendRequestEmailChangeAsync(Guid userId, string email)
    {
        var user = await _userRepository.GetUserByGuidAsync(userId);
        if (user == null)
        {
            throw new BadRequestException("Не вірний користувач");
        }

        await ResendOtpAsync(user, TemplateType.EmailUpdateTemplate, email);
    }

    public async Task UpdateEmailAsync(Guid userId, ConfirmEmailRequest confirmEmailRequest)
    {
        var newUser = await _userRepository.GetUserByEmailAsync(confirmEmailRequest.Email);
        var user = await _userRepository.GetUserByGuidAsync(userId);
        
        if (user != null && newUser == null && user.Otp == confirmEmailRequest.Otp && user.OtpExpiredAt > DateTime.UtcNow)
        {
            user.Email = confirmEmailRequest.Email;
            user.EmailConfirmed = true;

            await _userRepository.UpdateUserAsync(user);
        }
        else
        {
            throw new BadRequestException("Не вірний імейл чи код підтвердження");
        }
    }

    public async Task UpdatePasswordAsync(Guid userId, UpdatePasswordRequest passwordRequest)
    {
        var user = await _userRepository.GetUserByGuidAsync(userId);
        if (user == null)
        {
            throw new BadRequestException("Не вірний користувач");
        }
        if (!HashPasswordGenerator.VerifyHash(user.Password, passwordRequest.OldPassword))
        {
            throw new BadRequestException("Не вірний пароль");
        }

        user.Password = HashPasswordGenerator.GenerateHash(passwordRequest.NewPassword);
        await _userRepository.UpdateUserAsync(user);
    }

    public async Task RevokeRefreshTokenAsync(string email)
    {
        var user = await _userRepository.GetUserByEmailAsync(email);
        if (user != null)
        {
            user.RefreshToken = null;
            await _userRepository.UpdateUserAsync(user);
        }
    }

    public async Task ResendEmailConfirmationAsync(ResendConfirmEmailRequest request)
    {
        var user = await _userRepository.GetUserByEmailAsync(request.Email);
        if (user == null)
        {
            throw new BadRequestException("Не вірний користувач");
        }
        if (user.EmailConfirmed)
        {
            throw new BadRequestException("Електронна пошта уже підтверджена");
        }

        await ResendOtpAsync(user, TemplateType.SignUpTemplate);
    }

    public async Task ResendPasswordResetAsync(ResendPasswordResetRequest request)
    {
        var user = await _userRepository.GetUserByEmailAsync(request.Email);
        if (user == null)
        {
            throw new BadRequestException("Не вірний користувач");
        }

        await ResendOtpAsync(user, TemplateType.ResetPasswordTemplate);
    }
    
    public async Task<RefreshTokenModel> RefreshToken(RefreshTokenModel model)
    {
        var principal = GetTokenPrincipal(model.JwtToken);

        var email = principal?.Claims.Where(s => s.Type == ClaimTypes.Email).Select(s => s.Value).FirstOrDefault();
        
        var user = await _userRepository.GetAllUsersWithAllDataAsync().Where(u => u.Email == email && u.Disabled == false).FirstOrDefaultAsync();
        if (user == null)
        {
            throw new BadRequestException("Не вірний токен");
        }

        if (user.CompanyUsers.Any(u => u.Company.Owner.ContractFinishAt < DateTime.UtcNow || u.Company.Owner.Disabled == false))
        {
            throw new BadRequestException("Дія договору закінчилась, зверніться до свого адміністратора");
        }
        
        if (user.RefreshToken != null && user.RefreshToken != model.RefreshToken)
        {
            throw new BadRequestException("Не вірний токен або час його дії сплинув");
        }

        var response = new RefreshTokenModel()
        {
            JwtToken = GenerateTokenStringByUser(user),
            RefreshToken = user.RefreshToken
        };

        user.RefreshToken = response.RefreshToken;
        await _userRepository.UpdateUserAsync(user);

        return response;
    }
    
}
