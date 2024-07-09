using AutoMapper;
using WordCraft.Auth.Security;
using WordCraft.Constants.Enums;
using WordCraft.Data.Access.Repositories.Users;
using WordCraft.Data.Access.Repositories.WorkSchedules;
using WordCraft.Data.Models.Users;
using WordCraft.Data.Models.WorkSchedule;
using WordCraft.Exceptions.Exceptions;
using WordCraft.Extensions.Pagination;
using WordCraft.Mailer.Services;
using WordCraft.Models.Admin;
using WordCraft.Models.Mailer;
using WordCraft.Models.Pagination;
using WordCraft.Models.Users.Dto;
using WordCraft.Models.UsersWorkSchedule;
using WordCraft.Users.Helpers;

namespace WordCraft.Users.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IUserRoleRepository _userRoleRepository;
    private readonly IUserWorkScheduleRepository _userWorkScheduleRepository;
    private readonly IMapper _mapper;
    private readonly IMailerService _mailerService;
    
    public UserService(IUserRepository userRepository, IMapper mapper, IUserRoleRepository userRoleRepository, IUserWorkScheduleRepository userWorkScheduleRepository, IMailerService mailerService)
    {
        _userRepository = userRepository;
        _userRoleRepository = userRoleRepository;
        _userWorkScheduleRepository = userWorkScheduleRepository;
        _mapper = mapper;
        _mailerService = mailerService;
    }

    public async Task UpdateUserAvatarAsync(string url, Guid userGuid)
    {
        var user = await _userRepository.GetUserByGuidAsync(userGuid);
        if (user == null)
        {
            throw new BadRequestException("Wrong user");
        }

        user.AvatarUrl = url;
        await _userRepository.UpdateUserAsync(user);
    }

    public async Task<UserDto> GetUserByGuidAsync(Guid id)
    {
        var user = await _userRepository.GetUserByGuidAsync(id);
        if (user == null)
        {
            throw new BadRequestException("Wrong user id");
        }

        return _mapper.Map<UserDto>(user);
    }

    public async Task<TranslatorDto> AddTranslatorAsync(AddTranslatorRequest request)
    {
        /*const int maxAmountOfWorkDays = 200;
        // check for datetime
        if (request.WorkSchedules.Count > maxAmountOfWorkDays)
        {
            throw new BadRequestException("Too much work days");
        }

        if (request.WorkSchedules.Any(schedule => schedule.StartAt > schedule.FinishAt))
        {
            throw new BadRequestException("Start date can't be bigger or equal to finish date");
        }*/
        
        // check if user exists
        var user = await _userRepository.GetUserByEmailAsync(request.UserData.Email);
        if (user != null)
        {
            throw new BadRequestException("User already exists");
        }

        // generate password
        var password = PasswordGenerator.GeneratePassword();
        var newUser = new User()
        {
            UserName = request.UserData.UserName,
            Email = request.UserData.Email,
            AvatarUrl = request.UserData.AvatarUrl,
            Password = HashPasswordGenerator.GenerateHash(password),
            EmailConfirmed = true,
            Phone = request.UserData.Phone
        };

        // create user
        await CreateUserWithRoleAsync(newUser, Roles.Translator);
        
        // send password via email
        Task.Run(() => SendPasswordToEmailAsync(request.UserData.Email, password));
        
        /*// create work hours
        var schedulesList = request.WorkSchedules.Select(schedule => new UserWorkSchedule()
        {
            StartAt = schedule.StartAt,
            FinishAt = schedule.FinishAt,
            UserId = newUser.UserId
        }).ToList();
        await _userWorkScheduleRepository.AddUserWorkSchedulesAsync(schedulesList);*/
        
        // return new translatorDto
        return await GetTranslatorByGuidAsync(newUser.Id);
    }

    public async Task<TranslatorDto> UpdateTranslatorAsync(UpdateTranslatorRequest request)
    {
        var user = await _userRepository.GetUserByGuidAsync(request.UserData.Id);
        if (user == null)
        {
            throw new BadRequestException("Wrong translator id");
        }

        user = user.GetUpdatedUser(_mapper.Map<User>(request.UserData));
        await _userRepository.UpdateUserAsync(user);
        return await GetTranslatorByGuidAsync(user.Id);
    }

    public async Task DisableTranslatorAsync(Guid translatorId)
    {
        var user = await _userRepository.GetUserWithAllDataByGuidAsync(translatorId);
        
        if (user == null || user.UserRoles.Select(s => s.Roles).All(r => r.Id != (int)Roles.Translator))
        {
            throw new BadRequestException("Wrong user id");
        }

        user.Disabled = true;
        user.DisabledAt = DateTime.UtcNow;

        await _userRepository.UpdateUserAsync(user);
    }
    
    private async Task CreateUserWithRoleAsync(User user, Roles role)
    {
        await _userRepository.AddUserAsync(user);

        var userRole = new UserRole
        {
            UserId = user.Id,
            RoleId = (int)role
        };

        await _userRoleRepository.AssignRoleToUserAsync(userRole);
    }
    
    private async Task SendPasswordToEmailAsync(string email, string password)
    {
        var res = await _mailerService.SendEmailAsync(new SendEmailModel()
        {
            MailTo = email,
            Subject = "Your new password",
            Body = $"<h3>Пароль: {password}</h3>"
        });
        
        Console.WriteLine(res);
    }

    public async Task<TranslatorDto> GetTranslatorByGuidAsync(Guid id)
    {
        var user = await _userRepository.GetUserWithAllDataByGuidAsync(id);
        
        if (user == null || user.UserRoles.Select(s => s.Roles).All(r => r.Id != (int)Roles.Translator))
        {
            throw new BadRequestException("Wrong user id");
        }
        var translatorDto = _mapper.Map<TranslatorDto>(user);
      
        var weeklySchedule = GetWeeklyWorkSchedule(translatorDto.UserWorkSchedule);
        translatorDto.WeeklyWorkSchedule = weeklySchedule;

        return translatorDto;
    }
    
    public async Task<PaginatedList<TranslatorDto>> GetTranslatorsListAsync(PaginatedListSearchRequest request)
    {
        var users = await GetUserListByRoleAsync(request, Roles.Translator);
        return await GetTranslatorListAsync(users, request);
    }
    
    public async Task<PaginatedList<ClientDto>> GetClientListAsync(PaginatedListSearchRequest request)
    {
        var users =  await GetUserListByRoleAsync(request, Roles.User);
        return await GetClientListAsync(users, request);
    }

    public async Task Insert1000TranslatorsAsync()
    {
        const int amountOfUsersToAdd = 1000;
        const string fakeAvatarUrl = "https://i.pravatar.cc/150?img=";
        int fakeAvatarCounter = 0;
        const int fakeAvatarMaxCounter = 70;
        var listOfUsers = new List<User>();
        var firstNames = new List<string>
        {
            "John", "Jane", "Alex", "Emily", "Chris", "Katie", "Michael", "Sarah",
            "David", "Laura", "Robert", "Anna", "James", "Megan", "Daniel", "Sophia",
            "Joseph", "Olivia", "Thomas", "Isabella", "Matthew", "Ava", "Andrew", "Mia"
        };

        var lastNames = new List<string>
        {
            "Smith", "Johnson", "Williams", "Brown", "Jones", "Garcia", "Miller", "Davis",
            "Rodriguez", "Martinez", "Hernandez", "Lopez", "Gonzalez", "Wilson", "Anderson",
            "Thomas", "Taylor", "Moore", "Jackson", "Martin", "Lee", "Perez", "Thompson",
            "White", "Harris", "Sanchez", "Clark", "Ramirez", "Lewis", "Robinson"
        };
        
        
        for (var i = 0; i < amountOfUsersToAdd; i++)
        {
            var random = new Random();
            string randomFirstName = firstNames[random.Next(firstNames.Count)];
            string randomLastName = lastNames[random.Next(lastNames.Count)];

            string randomFullName = $"{randomFirstName} {randomLastName}";
            
            var user = new User()
            {
                AvatarUrl = fakeAvatarUrl + fakeAvatarCounter,
                Email = randomFirstName + random.Next(100000, 999999) + "@gmail.com",
                UserName = randomFullName,
                Password = "random",
                Phone = GenerateRandomPhoneNumber(random)
            };
            
            listOfUsers.Add(user);
            if (fakeAvatarCounter < fakeAvatarMaxCounter)
            {
                fakeAvatarCounter++;
            }
            else
            {
                fakeAvatarCounter = 0;
            }
        }

        await _userRepository.AddUsersAsync(listOfUsers);

        var userRoleList = new List<UserRole>();
        foreach (var user in listOfUsers)
        {
            var userRole = new UserRole()
            {
                UserId = user.Id,
                RoleId = (int)Roles.Translator
            };
            userRoleList.Add(userRole);
        }

        await _userRoleRepository.AddUserRolesAsync(userRoleList);

        
        int dayCounter = 0;
        const int dayMaxCounter = 6;
        var userWorkList = new List<UserWorkSchedule>();
        foreach (var user in listOfUsers)
        {
            var userWork = new UserWorkSchedule()
            {
                UserId = user.UserId,
                StartAt = DateTime.UtcNow.AddDays(dayCounter),
                FinishAt = DateTime.UtcNow.AddDays(dayCounter)
            };
            userWorkList.Add(userWork);
            if (dayCounter < dayMaxCounter)
            {
                dayCounter++;
            }
            else
            {
                dayCounter = 0;
            }
        }

        await _userWorkScheduleRepository.AddUserWorkSchedulesAsync(userWorkList);
    }
    
    static string GenerateRandomPhoneNumber(Random random)
    {
        var areaCode = random.Next(10, 99);
        var centralOfficeCode = random.Next(10, 99);
        var lineNumber = random.Next(10000, 99999);
        return $"+380{areaCode}{centralOfficeCode}{lineNumber}";
    }

    private async Task<IQueryable<User>> GetUserListByRoleAsync(PaginatedListSearchRequest request, Roles role)
    {
        request.SearchString ??= "";
        var users = _userRepository.GetAllUsersWithAllDataAsync()
            .Where(u => u.Disabled == false
                        && u.UserName.ToLower().Contains(request.SearchString.ToLower())
                        && u.UserRoles.Any(ur => ur.RoleId == (int)role));
        
        if (request.OrderDirection.Equals("DESC", StringComparison.CurrentCultureIgnoreCase))
        {
            users = users.OrderByDescending(u => u.UserName);
        }
        if (request.OrderDirection.Equals("ASC", StringComparison.CurrentCultureIgnoreCase))
        {
            users = users.OrderBy(u => u.UserName);
        }

        return users;
    }

    private async Task<PaginatedList<TranslatorDto>> GetTranslatorListAsync(IQueryable<User> users, PaginatedListSearchRequest request)
    {
        var userList = await users.ToPaginatedListAsync(request.PageIndex, request.PageSize);
        
        var translatorListDto = _mapper.Map<PaginatedList<TranslatorDto>>(userList);
        foreach (var translator in translatorListDto.Items)
        {
            var weeklySchedule = GetWeeklyWorkSchedule(translator.UserWorkSchedule);
            translator.WeeklyWorkSchedule = weeklySchedule;
        }
        
        return translatorListDto;
    }

    private async Task<PaginatedList<ClientDto>> GetClientListAsync(IQueryable<User> users, PaginatedListSearchRequest request)
    {
        var userList = await users.ToPaginatedListAsync(request.PageIndex, request.PageSize);
        
        var clientListDto = _mapper.Map<PaginatedList<ClientDto>>(userList);
        var plans = new List<string>
        {
            "Базовий", "Розширений", "Підписка", "Переклад заходу", "Консультація"
        }; 
        foreach (var client in clientListDto.Items)
        {
            var random = new Random();
            client.Plan = plans[random.Next(plans.Count)];
        }
        
        return clientListDto;
    }
    
    private WeeklyWorkScheduleDto GetWeeklyWorkSchedule(List<UserWorkScheduleDto> schedules)
    {
        var weeklyWorkSchedule = new WeeklyWorkScheduleDto();
        var now = DateTime.UtcNow;
        var nowWithTimeZero = new DateTime(now.Year, now.Month, now.Day, 0, 0, 0, DateTimeKind.Utc);
        var nextWeek = nowWithTimeZero.AddDays(7);

        var next7DaysSchedules = schedules.Where(s => s.StartAt >= nowWithTimeZero && s.StartAt <= nextWeek);

        foreach (var schedule in next7DaysSchedules)
        {
            switch (schedule.StartAt.DayOfWeek)
            {
                case DayOfWeek.Sunday:
                    weeklyWorkSchedule.Sun.Add(_mapper.Map<UserWorkScheduleDto>(schedule));
                    break;
                case DayOfWeek.Monday:
                    weeklyWorkSchedule.Mon.Add(_mapper.Map<UserWorkScheduleDto>(schedule));
                    break;
                case DayOfWeek.Tuesday:
                    weeklyWorkSchedule.Tue.Add(_mapper.Map<UserWorkScheduleDto>(schedule));
                    break;
                case DayOfWeek.Wednesday:
                    weeklyWorkSchedule.Wed.Add(_mapper.Map<UserWorkScheduleDto>(schedule));
                    break;
                case DayOfWeek.Thursday:
                    weeklyWorkSchedule.Thu.Add(_mapper.Map<UserWorkScheduleDto>(schedule));
                    break;
                case DayOfWeek.Friday:
                    weeklyWorkSchedule.Fri.Add(_mapper.Map<UserWorkScheduleDto>(schedule));
                    break;
                case DayOfWeek.Saturday:
                    weeklyWorkSchedule.Sat.Add(_mapper.Map<UserWorkScheduleDto>(schedule));
                    break;
            }
        }

        return weeklyWorkSchedule;
    }
}