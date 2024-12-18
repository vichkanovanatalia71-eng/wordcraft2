using AutoMapper;
using Microsoft.EntityFrameworkCore;
using WordCraft.Constants.Enums;
using WordCraft.Data.Access.Repositories.Users;
using WordCraft.Data.Access.Repositories.WorkSchedules;
using WordCraft.Data.Models.Users;
using WordCraft.Exceptions.Exceptions;
using WordCraft.Models.Users;
using WordCraft.Models.UsersWorkSchedule;

namespace WordCraft.Users.Services;

public class TranslatorService : ITranslatorService
{
    private readonly ITranslatorHistoryRepository _translatorHistoryRepository;
    private readonly IUserWorkScheduleRepository _userWorkScheduleRepository;
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;

    public TranslatorService(IUserRepository userRepository, ITranslatorHistoryRepository translatorHistoryRepository,
        IUserWorkScheduleRepository userWorkScheduleRepository, IMapper mapper)
    {
        _translatorHistoryRepository = translatorHistoryRepository;
        _userRepository = userRepository;
        _userWorkScheduleRepository = userWorkScheduleRepository;
        _mapper = mapper;
    }

    public async Task<TranslatorStatus> GetCurrentTranslatorHistoryAsync(Guid userId, int offset)
    {
        var user = await _userRepository.GetUserWithAllDataByGuidAsync(userId);
        
        if (user == null || user.UserRoles.Select(s => s.Roles).All(r => r.Id != (int)Roles.Translator))
        {
            throw new BadRequestException("Користувач має бути перекладачем", "9008");
        }

        var response = new TranslatorStatus();

        var translatorHistory = await _translatorHistoryRepository.GetAllTranslatorHistory()
            .Where(s => s.UserId == user.Id)
            .OrderByDescending(s => s.TimeChanged)
            .FirstOrDefaultAsync();

        response.IsWorking = translatorHistory != null && translatorHistory.IsWorking;
        
        var now = DateTime.UtcNow;
        var nowWithTimeZero = new DateTime(now.Year, now.Month, now.Day, 0, 0, 0, DateTimeKind.Utc);
        var nowNextDay = nowWithTimeZero.AddDays(1);

        var workTime = await _userWorkScheduleRepository.GetUserWorkScheduleByUserIdAsync(userId)
            .Where(s => s.StartAt.AddHours(offset) > nowWithTimeZero && s.StartAt.AddHours(offset) < nowNextDay)
            .Where(s => s.FinishAt.AddHours(offset) > nowWithTimeZero && s.FinishAt.AddHours(offset) < nowNextDay)
            .ToListAsync();
        
        response.WorkSchedule = _mapper.Map<List<UserWorkScheduleDto>>(workTime);
        return response;
    }

    public async Task UpdateTranslatorHistoryAsync(Guid userId, UpdateTranslatorStatusRequest status)
    {
        var user = await _userRepository.GetUserWithAllDataByGuidAsync(userId);
        
        if (user == null || user.UserRoles.Select(s => s.Roles).All(r => r.Id != (int)Roles.Translator))
        {
            throw new BadRequestException("Користувач має бути перекладачем", "9009");
        }

        var newStatus = new TranslatorHistory()
        {
            IsWorking = status.IsWorking,
            TimeChanged = DateTime.UtcNow,
            Comment = status.Comment,
            UserId = userId
        };

        await _translatorHistoryRepository.AddTranslatorHistoryAsync(newStatus);
    }

    public async Task<Guid?> GetAvailableTranslator()
    {
        var availableUsers = await _translatorHistoryRepository.GetCurrentlyWorkingUsersAsync();

        if (availableUsers.Count == 0)
        {
            return null;
        }
        
        var random = new Random();
        var randomTranslatorId = availableUsers[random.Next(availableUsers.Count)];
        return randomTranslatorId;
    }
}