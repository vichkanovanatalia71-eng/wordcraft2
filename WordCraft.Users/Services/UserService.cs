using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using WordCraft.Auth.Security;
using WordCraft.Constants.Enums;
using WordCraft.Data.Access.Repositories.Companies;
using WordCraft.Data.Access.Repositories.Tags;
using WordCraft.Data.Access.Repositories.UserPlans;
using WordCraft.Data.Access.Repositories.Users;
using WordCraft.Data.Access.Repositories.WorkSchedules;
using WordCraft.Data.Models.Companies;
using WordCraft.Data.Models.Plans;
using WordCraft.Data.Models.Tags;
using WordCraft.Data.Models.Users;
using WordCraft.Data.Models.WorkSchedule;
using WordCraft.Exceptions.Exceptions;
using WordCraft.Extensions;
using WordCraft.Extensions.Pagination;
using WordCraft.Extensions.QrCodeGenerator;
using WordCraft.Mailer.EmailTemplates;
using WordCraft.Mailer.Services;
using WordCraft.Models.Admin;
using WordCraft.Models.Company;
using WordCraft.Models.Mailer;
using WordCraft.Models.Pagination;
using WordCraft.Models.UserPlans;
using WordCraft.Models.Users.Dto;
using WordCraft.Models.UsersWorkSchedule;
using WordCraft.Users.Helpers;

namespace WordCraft.Users.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IUserRoleRepository _userRoleRepository;
    private readonly IUserWorkScheduleRepository _userWorkScheduleRepository;
    private readonly ICompanyRepository _companyRepository;
    private readonly ICompanyUserRepository _companyUserRepository;
    private readonly IMapper _mapper;
    private readonly IMailerService _mailerService;
    private readonly ITagRepository _tagRepository;
    private readonly IPlanRequestRepository _planRequestRepository;
    
    public UserService(IUserRepository userRepository, IMapper mapper, IUserRoleRepository userRoleRepository,
        IUserWorkScheduleRepository userWorkScheduleRepository, IMailerService mailerService,
        ICompanyRepository companyRepository, ICompanyUserRepository companyUserRepository, ITagRepository tagRepository,
        IPlanRequestRepository planRequestRepository)
    {
        _userRepository = userRepository;
        _userRoleRepository = userRoleRepository;
        _userWorkScheduleRepository = userWorkScheduleRepository;
        _mapper = mapper;
        _mailerService = mailerService;
        _companyRepository = companyRepository;
        _companyUserRepository = companyUserRepository;
        _tagRepository = tagRepository;
        _planRequestRepository = planRequestRepository;
    }

    public async Task UpdateUserAvatarAsync(string url, Guid userGuid)
    {
        var user = await _userRepository.GetUserByGuidAsync(userGuid);
        if (user == null)
        {
            throw new BadRequestException("Не вірний користувач");
        }

        user.AvatarUrl = url;
        await _userRepository.UpdateUserAsync(user);
    }

    public async Task<ExtendedUserDto> GetUserByGuidAsync(Guid id)
    {
        var user = await _userRepository.GetUserByGuidAsync(id);
        if (user == null)
        {
            throw new BadRequestException("Не вірний userId");
        }
        
        var mappedUser = _mapper.Map<ExtendedUserDto>(user);
        var userCompanies = await _companyUserRepository.GetCompanyUserAsync()
            .Where(s => s.UserId == user.Id)
            .ToListAsync();

        mappedUser.Companies = userCompanies.Select(compUser => _mapper.Map<UserCompanyDto>(compUser.Company)).ToList();

        return mappedUser;
    }

    public async Task<TranslatorDto> AddTranslatorAsync(AddTranslatorRequest request, int offset)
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
            throw new BadRequestException("Користувач уже існує");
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
        return await GetTranslatorByGuidAsync(newUser.Id, offset);
    }

    public async Task<AdminDto> AddAdminAsync(AddAdminRequest request)
    {
        var user = await _userRepository.GetUserByEmailAsync(request.Email);
        if (user != null)
        {
            throw new BadRequestException("Користувач уже існує");
        }

        // generate password
        var password = PasswordGenerator.GeneratePassword();
        var newUser = new User()
        {
            UserName = request.UserName,
            Email = request.Email,
            AvatarUrl = request.AvatarUrl,
            Password = HashPasswordGenerator.GenerateHash(password),
            EmailConfirmed = true
        };

        // create user
        await CreateUserWithRoleAsync(newUser, Roles.Admin);
        
        // send password via email
        Task.Run(() => SendPasswordToEmailAsync(request.Email, password));

        var adminDto = _mapper.Map<AdminDto>(newUser);
        return adminDto;
    }

    public async Task<CompanyDto> AddCompanyAsync(AddCompanyRequest request)
    {
        //check duplicates
        CheckForDuplicateDaysOfTheWeek(request.WorkTime);
        // check if user exists
        var user = await _userRepository.GetUserByEmailAsync(request.UserData.Email);
        if (user != null)
        {
            throw new BadRequestException("Користувач уже існує");
        }
        // check if tag ids are correct
        if (!await AreAllTagIdsRealAsync(request.TagIds))
        {
            throw new BadRequestException("Не вірні ідентифікатори тегів", "9002");
        }
        
        request.ContractNumber ??= "";
        var password = PasswordGenerator.GeneratePassword();
        var newUser = new User()
        {
            UserName = request.UserData.UserName,
            Email = request.UserData.Email,
            AvatarUrl = request.UserData.AvatarUrl,
            Password = HashPasswordGenerator.GenerateHash(password),
            EmailConfirmed = true,
            Phone = request.UserData.Phone,
            ContractNumber = request.ContractNumber
        };
        
        // create user
        await CreateUserWithRoleAsync(newUser, Roles.Company);
        
        // add company
        var newCompany = new Company()
        {
            OwnerId = newUser.Id,
            Edrpou = request.Edrpou,
            Name = request.Name,
            Website = request.Website,
            DirectorPosition = request.DirectorPosition,
            IBAN = request.IBAN,
            DirectorUserName = request.UserData.UserName
        };

        await _companyRepository.AddCompanyAsync(newCompany);
        
        // send password via email
        var text = $"{QrCodeGenerator.QrPrefix}CompanyId={newCompany.Id}&InviteToken={newCompany.InviteToken}";
        Task.Run(() => SendPasswordWithQrCodeToEmailAsync(request.UserData.Email, password, newUser.ContractNumber, request.UserData.UserName, text));

        // add company times
        var listOfTimes = _mapper.Map<List<CompanyWorkTime>>(request.WorkTime);
        foreach (var time in listOfTimes)
        {
            time.CompanyId = newCompany.Id;
        }

        await _companyRepository.AddCompanyTimesAsync(listOfTimes);

        // add tags
        if (request.TagIds != null && request.TagIds.Any())
        {
            var companyTagList = request.TagIds.Select(tagId => new CompanyTag() { CompanyId = newCompany.Id, TagId = tagId }).ToList();
            await _tagRepository.AddCompanyTagsAsync(companyTagList);
        }

        // get new company
        var company = await _companyRepository.GetCompanyByIdAsync(newCompany.Id);
        var companyDto = _mapper.Map<CompanyDto>(company);
        return companyDto;
    }

    public async Task<TranslatorDto> UpdateTranslatorAsync(UpdateTranslatorRequest request, int offset)
    {
        var user = await _userRepository.GetUserByGuidAsync(request.UserData.Id);
        if (user == null)
        {
            throw new BadRequestException("Не вірний translatorId");
        }

        user = user.GetUpdatedUser(_mapper.Map<User>(request.UserData));
        await _userRepository.UpdateUserAsync(user);
        return await GetTranslatorByGuidAsync(user.Id, offset);
    }

    public async Task<CompanyDto> UpdateCompanyAsync(UpdateCompanyRequest request)
    {
        var user = await _userRepository.GetUserByGuidAsync(request.UserData.Id);
        if (user == null || user.Disabled)
        {
            throw new BadRequestException("Не вірний companyId");
        }
        
        var company = await _companyRepository.GetAllCompanyDataByGuidAsync(request.UserData.Id);
        if (company == null)
        {
            throw new BadRequestException("У користувача немає компаній");
        }
        
        if (!await AreAllTagIdsRealAsync(request.TagIds))
        {
            throw new BadRequestException("Не вірні ідентифікатори тегів", "9003");
        }

        if (user.Email != request.UserData.Email)
        {
            var userToCheck = await _userRepository.GetUserByEmailAsync(request.UserData.Email);
            if (userToCheck != null)
            {
                throw new BadRequestException("Користувач із таким імейло уже існує");
            }
        }
        
        user = user.GetUpdatedUser(_mapper.Map<User>(request.UserData));
        await _userRepository.UpdateUserAsync(user);

        company.Edrpou = request.Edrpou;
        company.Name = request.Name;
        company.Website = request.Website;
        company.DirectorPosition = request.DirectorPosition;
        company.IBAN = request.IBAN;
        company.DirectorUserName = request.UserData.UserName;
        await _companyRepository.UpdateCompanyAsync(company);

        // company times
        await _companyRepository.RemoveCompanyTimesAsync(company.Id);
        var listOfTimes = _mapper.Map<List<CompanyWorkTime>>(request.WorkTime);
        foreach (var time in listOfTimes)
        {
            time.CompanyId = company.Id;
        }
        await _companyRepository.AddCompanyTimesAsync(listOfTimes);

        // tags
        await _tagRepository.RemoveCompanyTagsAsync(company.Id);
        if (request.TagIds != null && request.TagIds.Any())
        {
            var companyTagList = request.TagIds.Select(tagId => new CompanyTag() { CompanyId = company.Id, TagId = tagId }).ToList();
            await _tagRepository.AddCompanyTagsAsync(companyTagList);
        }
        

        return await GetCompanyByGuidAsync(user.Id);
    }

    public async Task UpdateClientPlanAsync(UpdatePlanRequest request)
    {
        if (request.PlanId != null)
        {
            var planIds = EnumExtension.GetIntEnumIds<Plans>();
            if (request.PlanId != null && !planIds.Contains((int)request.PlanId))
            {
                throw new BadRequestException("Не вірний planId", "9004");
            }
        }

        var user = await _userRepository.GetUserByGuidAsync(request.ClientId);
        if (user == null)
        {
            throw new BadRequestException("Не вірний userId", "9005");
        }

        user.PlanId = request.PlanId;
        user.ContractNumber = request.ContractNumber;
        user.ContractStartAt = request.ContractStartAt;
        user.ContractFinishAt = request.ContractFinishAt;
        
        await _userRepository.UpdateUserAsync(user);
    }

    public async Task ResendCompanyPasswordAndQr(ResendCompanyPasswordAndQrRequest request)
    {
        var company = await _companyRepository.GetAllCompanyDataByGuidAsync(request.Id);
        if (company == null || company.Owner.Disabled)
        {
            throw new BadRequestException("Не вірний companyId");
        }
        
        var password = PasswordGenerator.GeneratePassword();
        company.Owner.Password = HashPasswordGenerator.GenerateHash(password);
        await _companyRepository.UpdateCompanyAsync(company);
        
        var text = $"{QrCodeGenerator.QrPrefix}CompanyId={company.Id}&InviteToken={company.InviteToken}";
        Task.Run(() => SendPasswordWithQrCodeToEmailAsync(company.Owner.Email, password, company.Owner.ContractNumber, company.Owner.UserName, text));
    }

    public async Task DisableTranslatorAsync(Guid translatorId)
    {
        await DisableUserByRoleAsync(translatorId, Roles.Translator);
    }

    public async Task DisableClientAsync(Guid clientId)
    {
        await DisableUserByRoleAsync(clientId, Roles.User);
    }

    public async Task DisableAdminAsync(Guid adminId)
    {
        await DisableUserByRoleAsync(adminId, Roles.Admin);
    }

    public async Task DisableCompanyAsync(Guid companyId)
    {
        await DisableUserByRoleAsync(companyId, Roles.Company);
    }

    private async Task DisableUserByRoleAsync(Guid userId, Roles userRole)
    {
        var user = await _userRepository.GetUserWithAllDataByGuidAsync(userId);
        if (user == null || user.UserRoles.Select(s => s.Roles).All(r => r.Id != (int)userRole))
        {
            throw new BadRequestException("Не вірний userId");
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
            Subject = Templates.GetOtpTemplateSubject(TemplateType.NewPasswordTemplate),
            Body = Templates.GetEmailTemplate(password, TemplateType.NewPasswordTemplate)
        });
        
        Console.WriteLine(res);
    }
    
    private async Task SendPasswordWithQrCodeToEmailAsync(string email, string password, string contractNumber, string username, string qrCodeString)
    {
        var emailModel = new SendEmailModel()
        {
            MailTo = email,
            Subject = Templates.GetOtpTemplateSubject(TemplateType.NewCompanyTemplate, contractNumber),
            Body = Templates.GetNewCompanyTemplate(username, email, password, contractNumber)
        };
        var qrCodeBytes = QrCodeGenerator.GenerateQrCode(qrCodeString);
        var res = await _mailerService.SendEmailAsync(emailModel, qrCodeBytes);
        
        Console.WriteLine(res);
    }

    public async Task SetResponsiblePersonAsync(Guid userId, Guid companyOwnerId, bool isResponsible)
    {
        var userCompany = await _companyUserRepository.GetCompanyUserAsync()
            .Where(s => s.UserId == userId && s.Company.Owner.Id == companyOwnerId)
            .FirstOrDefaultAsync();

        if (userCompany == null)
        {
            throw new BadRequestException("Не вірний userId", "9015");
        }
        
        userCompany.IsResponsible = isResponsible;
        await _companyUserRepository.UpdateCompanyUserAsync(userCompany);
    }
    

    public async Task<TranslatorDto> GetTranslatorByGuidAsync(Guid id, int offset)
    {
        var user = await _userRepository.GetUserWithAllDataByGuidAsync(id);
        
        if (user == null || user.UserRoles.Select(s => s.Roles).All(r => r.Id != (int)Roles.Translator))
        {
            throw new BadRequestException("Не вірний userId");
        }
        var translatorDto = _mapper.Map<TranslatorDto>(user);
      
        var weeklySchedule = GetWeeklyWorkSchedule(translatorDto.UserWorkSchedule, offset);
        translatorDto.WeeklyWorkSchedule = weeklySchedule;

        return translatorDto;
    }
    
    public async Task<PaginatedList<TranslatorDto>> GetTranslatorsListAsync(PaginatedListSearchRequest request, int offset)
    {
        var users = await GetUserListByRoleAsync(request, new List<Roles> { Roles.Translator });
        return await GetTranslatorListAsync(users, request, offset);
    }
    
    public async Task<PaginatedList<ClientDto>> GetClientListAsync(PaginatedListSearchRequest request)
    {
        var users =  await GetUserListByRoleAsync(request, new List<Roles> { Roles.User });
        return await GetClientListAsync(users, request);
    }
    
    public async Task<PaginatedList<UserPlanDto>> GetPlansListAsync(PaginatedListSearchRequest request)
    {
        var users =  await GetUserListByRoleAsync(request, new List<Roles> { Roles.User, Roles.Company });
        return await GetPlansListAsync(users, request);
    }

    public async Task<PaginatedList<UserPlanModel>> GetPlanRequestsListAsync(PaginatedListSearchRequest request)
    {
        var requests = _planRequestRepository.GetAllPlanRequests()
            .Where(u => u.UserName.ToLower().Contains(request.SearchString.ToLower()));
        var users =  await GetUserListByRoleAsync(request, new List<Roles> { Roles.User, Roles.Company });
        var res = requests.GroupJoin(users, r => r.Email, u => u.Email, (req, usr) => new { req, usr })
            .SelectMany(
                x => x.usr.DefaultIfEmpty(),
                (x, usr) => new UserPlanModel()
                {
                    OldPlanId = usr != null ? usr.PlanId : (byte?)null,
                    NewPlanId = x.req.PlanId,
                    AvatarUrl = usr != null ? usr.AvatarUrl : null,
                    DirectorPosition = x.req.DirectorPosition,
                    IBAN = x.req.IBAN,
                    Edrpou = x.req.Edrpou,
                    Name = x.req.Name,
                    Email = x.req.Email,
                    UserId = usr != null ? usr.Id : null,
                    RequestId = x.req.Id,
                    Phone = x.req.Phone,
                    UserName = x.req.UserName,
                    CreatedAt = x.req.CreatedAt,
                    OldPlan = usr != null && usr.PlanId.HasValue ? EnumExtension.GetEnumDescription((Plans)usr.PlanId.Value) : null,
                    NewPlan = EnumExtension.GetEnumDescription((Plans)x.req.PlanId)
                }
            );
        
        if (request.OrderDirection.Equals("DESC", StringComparison.CurrentCultureIgnoreCase))
        {
            res = res
                .OrderBy(s => s.UserId)
                .ThenByDescending(u => u.UserName);
        }
        else if (request.OrderDirection.Equals("ASC", StringComparison.CurrentCultureIgnoreCase))
        {
            res = res
                .OrderBy(s => s.UserId)
                .ThenBy(u => u.UserName);
        }
        
        if (request.SearchString.IsNullOrEmpty() && request.OrderDirection.IsNullOrEmpty())
        {
            res = res.OrderByDescending(s => s.CreatedAt);
        }
        
        return await res.ToPaginatedListAsync(request.PageIndex, request.PageSize);
    }
    
    public async Task<PaginatedList<AdminDto>> GetAdminListAsync(PaginatedListSearchRequest request)
    {
        var users =  await GetUserListByRoleAsync(request, new List<Roles> { Roles.Admin });
        return await GetAdminListAsync(users, request);
    }

    private async Task<PaginatedList<UserPlanDto>> GetPlansListAsync(IQueryable<User> users, PaginatedListSearchRequest request)
    {
        List<int> planIds = EnumExtension.GetIntEnumIds<Plans>();
        users = users.Where(s => s.PlanId != null && planIds.Contains((int)s.PlanId));
        if (request.SearchString.IsNullOrEmpty() && request.OrderDirection.IsNullOrEmpty())
        {
            users = users.OrderByDescending(s => s.CreatedAt);
        }
        var userPlanList = await users.ToPaginatedListAsync(request.PageIndex, request.PageSize);

        var userPlanListDto = _mapper.Map<PaginatedList<UserPlanDto>>(userPlanList);
        foreach (var client in userPlanListDto.Items.ToList())
        {
            var planEnum = (Plans)client.PlanId!;
            var plan = EnumExtension.GetEnumDescription(planEnum);
            if (plan == null)
            {
                userPlanListDto.Items.Remove(client);
            }
            else
            {
                client.Plan = plan;
            }
        }

        return userPlanListDto;
    }
    
    public async Task<PaginatedList<WorkerDto>> GetWorkersListAsync(CompanyWorkersSearchRequest request)
    {
        request.SearchString ??= "";
        var users = _companyUserRepository.GetCompanyUserAsync()
            .Where(u => u.User.Disabled == false
                        && u.Company.Owner.Id == request.CompanyId
                        && u.User.UserName.ToLower().Contains(request.SearchString.ToLower()));
        
        if (request.OrderDirection.Equals("DESC", StringComparison.CurrentCultureIgnoreCase))
        {
            users = users.OrderByDescending(u => u.User.UserName);
        }
        else if (request.OrderDirection.Equals("ASC", StringComparison.CurrentCultureIgnoreCase))
        {
            users = users.OrderBy(u => u.User.UserName);
        }

        users = users.OrderByDescending(u => u.IsResponsible);
        
        var userList = await users.ToPaginatedListAsync(request.PageIndex, request.PageSize);
        
        var clientListDto = _mapper.Map<PaginatedList<WorkerDto>>(userList);
        
        return clientListDto;
    }

    public async Task<PaginatedList<CompanyDto>> GetCompanyListAsync(PaginatedListSearchRequest request)
    {
        request.SearchString ??= "";
        var company = _companyRepository.GetCompaniesAsync()
            .Where(u => u.Owner.Disabled == false
                        && u.Name.ToLower().Contains(request.SearchString.ToLower()));
        
        if (request.OrderDirection.Equals("DESC", StringComparison.CurrentCultureIgnoreCase))
        {
            company = company.OrderByDescending(u => u.Name);
        }
        
        if (request.OrderDirection.Equals("ASC", StringComparison.CurrentCultureIgnoreCase))
        {
            company = company.OrderBy(u => u.Name);
        }
        
        var companyList = await company.ToPaginatedListAsync(request.PageIndex, request.PageSize);
        
        var companyListDto = _mapper.Map<PaginatedList<CompanyDto>>(companyList);
        
        foreach (var companyItem in companyListDto.Items)
        {
            if (companyItem.PlanId != null)
            {
                var planEnum = (Plans)companyItem.PlanId!;
                var plan = EnumExtension.GetEnumDescription(planEnum);
                if (plan == null)
                {
                    companyItem.Plan = "Без тарифу";
                    companyItem.PlanId = null;
                }
                else
                {
                    companyItem.Plan = plan;
                }
            }
            else
            {
                companyItem.Plan = "Без тарифу";
            }
        }
        
        return companyListDto;
    }

    private async Task<CompanyDto> GetCompanyByGuidAsync(Guid id)
    {
        var company = await _companyRepository.GetAllCompanyDataByGuidAsync(id);
        if (company == null || company.Owner.Disabled)
        {
            throw new BadRequestException("Не вірний companyId");
        }

        return _mapper.Map<CompanyDto>(company);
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

    private async Task<IQueryable<User>> GetUserListByRoleAsync(PaginatedListSearchRequest request, List<Roles>? roles = null)
    {
        request.SearchString ??= "";
        IQueryable<User> users = _userRepository.GetAllUsersWithAllDataAsync()
            .Where(u => u.Disabled == false && (u.UserName.ToLower().Contains(request.SearchString.ToLower()) || u.Company.Name.ToLower().Contains(request.SearchString.ToLower())));

        if (roles != null && roles.Count != 0)
        {
            var roleIds = roles.Select(r => (int)r).ToList();
            
            if (roles.Contains(Roles.User))
            {
                users = users.Where(u => !u.CompanyUsers.Any());
            }
            
            users = users.Where(u => u.UserRoles.Any(ur => roleIds.Contains(ur.RoleId)));
        }

        if (request.OrderDirection.Equals("DESC", StringComparison.CurrentCultureIgnoreCase))
        {
            users = users.OrderByDescending(u => u.UserName);
        }
        else if (request.OrderDirection.Equals("ASC", StringComparison.CurrentCultureIgnoreCase))
        {
            users = users.OrderBy(u => u.UserName);
        }

        return users;
    }


    private async Task<PaginatedList<TranslatorDto>> GetTranslatorListAsync(IQueryable<User> users, PaginatedListSearchRequest request, int offset)
    {
        var userList = await users.ToPaginatedListAsync(request.PageIndex, request.PageSize);
        
        var translatorListDto = _mapper.Map<PaginatedList<TranslatorDto>>(userList);
        foreach (var translator in translatorListDto.Items)
        {
            var weeklySchedule = GetWeeklyWorkSchedule(translator.UserWorkSchedule, offset);
            translator.WeeklyWorkSchedule = weeklySchedule;
        }
        
        return translatorListDto;
    }

    private async Task<PaginatedList<ClientDto>> GetClientListAsync(IQueryable<User> users, PaginatedListSearchRequest request)
    {
        users = users.Where(s => s.UserRoles.Count < 2 && s.CompanyUsers.Count == 0);
        
        var userList = await users.ToPaginatedListAsync(request.PageIndex, request.PageSize);
        
        var clientListDto = _mapper.Map<PaginatedList<ClientDto>>(userList);
        foreach (var client in clientListDto.Items)
        {
            if (client.PlanId != null)
            {
                var planEnum = (Plans)client.PlanId!;
                var plan = EnumExtension.GetEnumDescription(planEnum);
                if (plan == null)
                {
                    client.Plan = "Без тарифу";
                    client.PlanId = null;
                }
                else
                {
                    client.Plan = plan;
                }
            }
            else
            {
                client.Plan = "Без тарифу";
            }
        }
        
        return clientListDto;
    }

    private async Task<PaginatedList<AdminDto>> GetAdminListAsync(IQueryable<User> users, PaginatedListSearchRequest request)
    {
        var userList = await users.ToPaginatedListAsync(request.PageIndex, request.PageSize);
        
        var adminListDto = _mapper.Map<PaginatedList<AdminDto>>(userList);
        
        return adminListDto;
    }
    
    private WeeklyWorkScheduleDto GetWeeklyWorkSchedule(List<UserWorkScheduleDto> schedules, int timeOffset)
    {
        var weeklyWorkSchedule = new WeeklyWorkScheduleDto();
        var now = DateTime.UtcNow;
        var nowWithTimeZero = new DateTime(now.Year, now.Month, now.Day, 0, 0, 0, DateTimeKind.Utc);
        var nextWeek = nowWithTimeZero.AddDays(7);

        var next7DaysSchedules = schedules.Where(s => s.StartAt.AddHours(timeOffset) >= nowWithTimeZero && s.StartAt.AddHours(timeOffset) <= nextWeek);

        foreach (var schedule in next7DaysSchedules)
        {
            switch (schedule.StartAt.AddHours(timeOffset).DayOfWeek)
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
    
    private async Task<bool> AreAllTagIdsRealAsync(List<int>? tagIds)
    {
        if (tagIds == null || !tagIds.Any())
        {
            return true;
        }
        
        var existingTagCount = await _tagRepository.GetAllTags()
            .Where(t => tagIds.Contains(t.Id))
            .CountAsync();

        return existingTagCount == tagIds.Count;
    }
    
    private static void CheckForDuplicateDaysOfTheWeek(List<CompanyWorkTimeDto> workTimes)
    {
        var duplicateDays = workTimes
            .GroupBy(wt => wt.DayOfTheWeek)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .ToList();

        if (duplicateDays.Count != 0)
        {
            throw new BadRequestException($"Знайдено дублікати днів: {string.Join(", ", duplicateDays)}");
        }
    }
}