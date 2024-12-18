using AutoMapper;
using Microsoft.EntityFrameworkCore;
using WordCraft.Data.Access.Repositories.Users;
using WordCraft.Data.Access.Repositories.WorkSchedules;
using WordCraft.Data.Models.WorkSchedule;
using WordCraft.Exceptions.Exceptions;
using WordCraft.Models.UsersWorkSchedule;

namespace WordCraft.Users.Services;

public class UserWorkScheduleService : IUserWorkScheduleService
{
    private readonly IUserWorkScheduleRepository _userWorkScheduleRepository;
    private readonly IMapper _mapper;
    private readonly IUserRepository _userRepository;
    
    public UserWorkScheduleService(IUserWorkScheduleRepository userWorkScheduleRepository, IMapper mapper, IUserRepository userRepository)
    {
        _userWorkScheduleRepository = userWorkScheduleRepository;
        _mapper = mapper;
        _userRepository = userRepository;
    }

    public async Task<List<UserWorkScheduleDto>> GetUserWorkScheduleByUserIdAsync(Guid userId)
    {
        var userWorkScheduleList = await _userWorkScheduleRepository.GetUserWorkScheduleByUserIdAsync(userId).ToListAsync();
        var userWorkScheduleListDto = _mapper.Map<List<UserWorkScheduleDto>>(userWorkScheduleList);
        return userWorkScheduleListDto;
    }

    public async Task RemoveUserWorkScheduleByIdAsync(int id)
    {
        var userWorkSchedule = await _userWorkScheduleRepository.GetUserWorkScheduleByIdAsync(id).FirstOrDefaultAsync();
        if (userWorkSchedule == null)
        {
            throw new BadRequestException("Не вірний scheduleId");
        }

        await _userWorkScheduleRepository.RemoveUserWorkScheduleAsync(userWorkSchedule);
    }

    public async Task<UserWorkScheduleDto> UpdateUserWorkScheduleAsync(UserWorkScheduleDto request)
    {
        if (request.StartAt > request.FinishAt)
        {
            throw new BadRequestException("Дата початку не може бути більшою або дорівнювати даті завершення.");
        }

        var schedule = await _userWorkScheduleRepository.GetUserWorkScheduleByIdAsync(request.Id).FirstOrDefaultAsync();
        if (schedule == null)
        {
            throw new BadRequestException("Не вірний userId");
        }

        schedule.FinishAt = request.FinishAt;
        schedule.StartAt = request.StartAt;
        await _userWorkScheduleRepository.UpdateUserWorkScheduleAsync(schedule);
        return _mapper.Map<UserWorkScheduleDto>(schedule);
    }

    public async Task<UserWorkScheduleDto> AddUserWorkScheduleAsync(AddUserWorkScheduleRequest request)
    {
        if (request.StartAt > request.FinishAt)
        {
            throw new BadRequestException("Дата початку не може бути більшою або дорівнювати даті завершення.");
        }

        var user = await _userRepository.GetUserByGuidAsync(request.UserId);
        if (user == null)
        {
            throw new BadRequestException("Не вірний userId");
        }

        var newSchedule = new UserWorkSchedule()
        {
            FinishAt = request.FinishAt,
            StartAt = request.StartAt,
            UserId = user.UserId
        };
        await _userWorkScheduleRepository.AddUserWorkScheduleAsync(newSchedule);
        return _mapper.Map<UserWorkScheduleDto>(newSchedule);
    }
}