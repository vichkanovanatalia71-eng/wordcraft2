using AutoMapper;
using WordCraft.Constants.Enums;
using WordCraft.Data.Access.Repositories.Users;
using WordCraft.Data.Access.Repositories.WorkSchedules;
using WordCraft.Data.Models.Users;
using WordCraft.Data.Models.WorkSchedule;
using WordCraft.Exceptions.Exceptions;
using WordCraft.Extensions.Pagination;
using WordCraft.Models.Pagination;
using WordCraft.Models.Users.Dto;
using WordCraft.Models.UsersWorkSchedule;

namespace WordCraft.Users.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IUserRoleRepository _userRoleRepository;
    private readonly IUserWorkScheduleRepository _userWorkScheduleRepository;
    private readonly IMapper _mapper;
    
    public UserService(IUserRepository userRepository, IMapper mapper, IUserRoleRepository userRoleRepository, IUserWorkScheduleRepository userWorkScheduleRepository)
    {
        _userRepository = userRepository;
        _userRoleRepository = userRoleRepository;
        _userWorkScheduleRepository = userWorkScheduleRepository;
        _mapper = mapper;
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

    public async Task<PaginatedList<TranslatorDto>> GetTranslatorsListAsync(PaginatedListSearchRequest request)
    {
        return await GetUserListByRoleAsync(request, Roles.Translator);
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

    private async Task<PaginatedList<TranslatorDto>> GetUserListByRoleAsync(PaginatedListSearchRequest request, Roles role)
    {
        request.SearchString ??= "";
        var users = _userRepository.GetAllUsersWithAllDataAsync()
            .Where(u => u.Disabled == false
                        && u.UserName.Contains(request.SearchString)
                        && u.UserRoles.Any(ur => ur.RoleId == (int)role));
        
        if (request.OrderDirection.Equals("DESC", StringComparison.CurrentCultureIgnoreCase))
        {
            users = users.OrderByDescending(u => u.UserName);
        }
        if (request.OrderDirection.Equals("ASC", StringComparison.CurrentCultureIgnoreCase))
        {
            users = users.OrderBy(u => u.UserName);
        }
        
       

        var userList = await users.ToPaginatedListAsync(request.PageIndex, request.PageSize);
        
        var translatorListDto = _mapper.Map<PaginatedList<TranslatorDto>>(userList);
        foreach (var translator in translatorListDto.Items)
        {
            var weeklySchedule = GetWeeklyWorkSchedule(translator.UserWorkSchedule);
            translator.WeeklyWorkSchedule = weeklySchedule;
        }
        
        return translatorListDto;
    }
    
    private WeeklyWorkScheduleDto GetWeeklyWorkSchedule(List<UserWorkScheduleDto> schedules)
    {
        var weeklyWorkSchedule = new WeeklyWorkScheduleDto();
        var now = DateTime.UtcNow;
        var nextWeek = now.AddDays(7);

        var next7DaysSchedules = schedules.Where(s => s.StartAt >= now && s.StartAt <= nextWeek);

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