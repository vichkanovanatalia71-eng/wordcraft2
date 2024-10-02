using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WordCraft.Companies.Services;
using WordCraft.Constants.Enums;
using WordCraft.Data.Models.Plans;
using WordCraft.Extensions;
using WordCraft.Extensions.Pagination;
using WordCraft.Models;
using WordCraft.Models.Admin;
using WordCraft.Models.Calls.Dto;
using WordCraft.Models.Company;
using WordCraft.Models.Pagination;
using WordCraft.Models.UserPlans;
using WordCraft.Models.Users.Dto;
using WordCraft.Models.UsersWorkSchedule;
using WordCraft.StreamIo.Services;
using WordCraft.UserPlans.Services;
using WordCraft.Users.Services;

namespace WordCraft.Web.Controllers;

[ApiController]
[Route("[controller]/")]
public class AdminController : ControllerBaseExtended
{
    private const string ControllerScheduleNaming = "Schedule";
    private readonly IUserService _userService;
    private readonly IUserWorkScheduleService _userWorkScheduleService;
    private readonly ICompanyService _companyService;
    private readonly IPlanService _planService;
    private readonly ICallHistoryService _callHistoryService;
    
    public AdminController(IUserService userService, IUserWorkScheduleService userWorkScheduleService, ICompanyService companyService,
        IPlanService planService, ICallHistoryService callHistoryService)
    {
        _userService = userService;
        _userWorkScheduleService = userWorkScheduleService;
        _companyService = companyService;
        _planService = planService;
        _callHistoryService = callHistoryService;
    }

    /// <summary>
    /// Gets a paginated list of translators based on search criteria.
    /// </summary>
    /// <param name="request">The search criteria for filtering translators.</param>
    /// <param name="offset">Timezone offset.</param>
    /// <returns>A paginated list of translator data.</returns>
    /// <response code="200">OK - The list of translators was retrieved successfully.</response>
    /// <remarks>
    /// Requires SuperAdmin or Admin role. Possible order directions: `DESC`, `ASC`
    /// </remarks>
    [HttpPost]
    [Route("[Action]")]
    [Authorize(Roles = nameof(Roles.SuperAdmin) + "," + nameof(Roles.Admin))]
    [ProducesResponseType(typeof(PaginatedList<TranslatorDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTranslatorsList([FromBody] PaginatedListSearchRequest request, [FromQuery] int offset = 3)
    {
        var translatorsList = await _userService.GetTranslatorsListAsync(request, offset);
        return Ok(translatorsList);
    }
    
    /// <summary>
    /// Gets a paginated list of user plans.
    /// </summary>
    /// <param name="request">The search criteria for filtering user plans.</param>
    /// <returns>A paginated list of user plan data.</returns>
    /// <response code="200">OK - The list of user plans was retrieved successfully.</response>
    /// <remarks>
    /// Requires SuperAdmin or Admin role.
    /// </remarks>
    [HttpPost]
    [Route("[Action]")]
    [Authorize(Roles = nameof(Roles.SuperAdmin) + "," + nameof(Roles.Admin))]
    [ProducesResponseType(typeof(PaginatedList<UserPlanDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetClientsPlansList([FromBody] PaginatedListSearchRequest request)
    {
        var clientPlanList = await _userService.GetPlansListAsync(request);
        return Ok(clientPlanList);
    }
    
    /// <summary>
    /// Gets a paginated list of client plan requests.
    /// </summary>
    /// <param name="request">The search criteria for filtering plan requests.</param>
    /// <returns>A paginated list of user plan model data.</returns>
    /// <response code="200">OK - The list of plan requests was retrieved successfully.</response>
    /// <remarks>
    /// Requires SuperAdmin or Admin role.
    /// </remarks>
    [HttpPost]
    [Route("[Action]")]
    [Authorize(Roles = nameof(Roles.SuperAdmin) + "," + nameof(Roles.Admin))]
    [ProducesResponseType(typeof(PaginatedList<UserPlanModel>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetClientsPlanRequestsList([FromBody] PaginatedListSearchRequest request)
    {
        var list = await _userService.GetPlanRequestsListAsync(request);
        return Ok(list);
    }

    /// <summary>
    /// Gets a paginated list of clients based on search criteria.
    /// </summary>
    /// <param name="request">The search criteria for filtering clients.</param>
    /// <returns>A paginated list of client data.</returns>
    /// <response code="200">OK - The list of clients was retrieved successfully.</response>
    /// <remarks>
    /// Requires SuperAdmin or Admin role. Possible order directions: `DESC`, `ASC`
    /// </remarks>
    [HttpPost]
    [Route("[Action]")]
    [Authorize(Roles = nameof(Roles.SuperAdmin) + "," + nameof(Roles.Admin))]
    [ProducesResponseType(typeof(PaginatedList<ClientDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetClientsList([FromBody] PaginatedListSearchRequest request)
    {
        var clientsList = await _userService.GetClientListAsync(request);
        return Ok(clientsList);
    }
    
    /// <summary>
    /// Gets a paginated list of administrators.
    /// </summary>
    /// <param name="request">The search criteria for filtering administrators.</param>
    /// <returns>A paginated list of administrator data.</returns>
    /// <response code="200">OK - The list of administrators was retrieved successfully.</response>
    /// <remarks>
    /// Requires SuperAdmin role.
    /// </remarks>
    [HttpPost]
    [Route("[Action]")]
    [Authorize(Roles = nameof(Roles.SuperAdmin))]
    [ProducesResponseType(typeof(PaginatedList<AdminDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAdminList([FromBody] PaginatedListSearchRequest request)
    {
        var adminList = await _userService.GetAdminListAsync(request);
        return Ok(adminList);
    }
    
    /// <summary>
    /// Gets a paginated list of companies.
    /// </summary>
    /// <param name="request">The search criteria for filtering companies.</param>
    /// <returns>A paginated list of company data.</returns>
    /// <response code="200">OK - The list of companies was retrieved successfully.</response>
    /// <remarks>
    /// Requires SuperAdmin or Admin role.
    /// </remarks>
    [HttpPost]
    [Route("[Action]")]
    [Authorize(Roles = nameof(Roles.SuperAdmin) + "," + nameof(Roles.Admin))]
    [ProducesResponseType(typeof(PaginatedList<CompanyDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCompanyList([FromBody] PaginatedListSearchRequest request)
    {
        var adminList = await _userService.GetCompanyListAsync(request);
        return Ok(adminList);
    }
    
    /// <summary>
    /// Gets a paginated list of workers for a specific company.
    /// </summary>
    /// <param name="request">The search criteria for filtering workers.</param>
    /// <returns>A paginated list of worker data.</returns>
    /// <response code="200">OK - The list of workers was retrieved successfully.</response>
    /// <remarks>
    /// Requires SuperAdmin or Admin role.
    /// </remarks>
    [HttpPost]
    [Route("[Action]")]
    [Authorize(Roles = nameof(Roles.SuperAdmin) + "," + nameof(Roles.Admin))]
    [ProducesResponseType(typeof(PaginatedList<WorkerDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetWorkerList([FromBody] CompanyWorkersSearchRequest request)
    {
        var workerList = await _userService.GetWorkersListAsync(request);
        return Ok(workerList);
    }
    
    /// <summary>
    /// Sets the responsible person for a user.
    /// </summary>
    /// <param name="request">Contains the user ID and the company ID of the responsible person.</param>
    /// <returns>No content (200) on success.</returns>
    /// <response code="200">OK - The responsible person was set successfully.</response>
    /// <response code="400">BadRequest - Invalid request data (e.g., user or company not found).</response>
    /// <remarks>
    /// Requires SuperAdmin or Admin role.
    /// </remarks>
    [HttpPatch]
    [Route("[Action]")]
    [Authorize(Roles = nameof(Roles.SuperAdmin) + "," + nameof(Roles.Admin))]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorHandlerResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> SetResponsiblePerson([FromBody] SetResponsibleRequest request)
    {
        await _userService.SetResponsiblePersonAsync(request.Id, request.CompanyId, request.IsResponsible);
        return Ok();
    }
    
    /// <summary>
    /// Gets a paginated list of call translation history.
    /// </summary>
    /// <param name="request">The search criteria for filtering call history.</param>
    /// <returns>A paginated list of call history data.</returns>
    /// <response code="200">OK - The list of call translation history was retrieved successfully.</response>
    /// <remarks>
    /// Requires SuperAdmin or Admin role. Order fields: client, translator, date
    /// </remarks>
    [HttpPost]
    [Route("[Action]")]
    [Authorize(Roles = nameof(Roles.SuperAdmin) + "," + nameof(Roles.Admin))]
    [ProducesResponseType(typeof(PaginatedList<CallHistoryDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCallTranslationHistoryList([FromBody] PaginatedListCallHistoryRequest request)
    {
        var list = await _callHistoryService.GetCallTranslationHistoryListAsync(request);
        return Ok(list);
    }
    
    /// <summary>
    /// Gets a paginated list of canceled call translations.
    /// </summary>
    /// <param name="request">The search criteria for filtering canceled translations.</param>
    /// <returns>A paginated list of canceled translation data.</returns>
    /// <response code="200">OK - The list of canceled call translations was retrieved successfully.</response>
    /// <remarks>
    /// Requires SuperAdmin or Admin role. Order fields: translator, date
    /// </remarks>
    [HttpPost]
    [Route("[Action]")]
    [Authorize(Roles = nameof(Roles.SuperAdmin) + "," + nameof(Roles.Admin))]
    [ProducesResponseType(typeof(PaginatedList<CallCancellationDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCallTranslationCancellationList([FromBody] PaginatedListCallHistoryRequest request)
    {
        var list = await _callHistoryService.GetCanceledTranslationsAsync(request);
        return Ok(list);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <remarks>
    /// Do not try it at home
    /// </remarks>
    [HttpPut]
    [Route("[Action]")]
    [Authorize(Roles = nameof(Roles.SuperAdmin))]
    public async Task<IActionResult> Insert1000Translators()
    {
        await _userService.Insert1000TranslatorsAsync();
        return Ok();
    }

    /// <summary>
    /// Gets the translator schedule for a specific translator.
    /// </summary>
    /// <param name="translatorId">The unique identifier of the translator.</param>
    /// <returns>A list of the translator's work schedules.</returns>
    /// <response code="200">OK - The translator schedule was retrieved successfully.</response>
    /// <remarks>
    /// Requires SuperAdmin or Admin role.
    /// </remarks>
    [HttpGet]
    [Route(ControllerScheduleNaming)]
    [ProducesResponseType(typeof(PaginatedList<TranslatorDto>), StatusCodes.Status200OK)]
    [Authorize(Roles = nameof(Roles.SuperAdmin) + "," + nameof(Roles.Admin))]
    public async Task<IActionResult> GetTranslatorSchedule([FromQuery] Guid translatorId)
    {
        var userWorkScheduleList = await _userWorkScheduleService.GetUserWorkScheduleByUserIdAsync(translatorId);
        return Ok(userWorkScheduleList);
    }

    /// <summary>
    /// Removes a translator schedule by its ID.
    /// </summary>
    /// <param name="scheduleId">The unique identifier of the schedule to remove.</param>
    /// <returns>No content (200) on success.</returns>
    /// <response code="200">OK - The translator schedule was removed successfully.</response>
    /// <response code="400">BadRequest - The schedule ID is invalid or not found.</response>
    /// <remarks>
    /// Requires SuperAdmin or Admin role.
    /// </remarks>
    [HttpDelete]
    [Route(ControllerScheduleNaming)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorHandlerResponse), StatusCodes.Status400BadRequest)]
    [Authorize(Roles = nameof(Roles.SuperAdmin) + "," + nameof(Roles.Admin))]
    public async Task<IActionResult> RemoveTranslatorSchedule([FromQuery] int scheduleId)
    {
        await _userWorkScheduleService.RemoveUserWorkScheduleByIdAsync(scheduleId);
        return Ok();
    }

    /// <summary>
    /// Adds a new translator schedule.
    /// </summary>
    /// <param name="request">The details of the new translator schedule.</param>
    /// <returns>The newly created translator schedule.</returns>
    /// <response code="200">OK - The translator schedule was added successfully.</response>
    /// <response code="400">BadRequest - The request data is invalid.</response>
    /// <remarks>
    /// Requires SuperAdmin or Admin role.
    /// </remarks>
    [HttpPut]
    [Route(ControllerScheduleNaming)]
    [ProducesResponseType(typeof(UserWorkScheduleDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorHandlerResponse), StatusCodes.Status400BadRequest)]
    [Authorize(Roles = nameof(Roles.SuperAdmin) + "," + nameof(Roles.Admin))]
    public async Task<IActionResult> AddTranslatorSchedule([FromBody] AddUserWorkScheduleRequest request)
    {
        var newSchedule = await _userWorkScheduleService.AddUserWorkScheduleAsync(request);
        return Ok(newSchedule);
    }
    
    /// <summary>
    /// Updates an existing translator schedule.
    /// </summary>
    /// <param name="request">The updated details of the translator schedule.</param>
    /// <returns>The updated translator schedule.</returns>
    /// <response code="200">OK - The translator schedule was updated successfully.</response>
    /// <response code="400">BadRequest - The request data is invalid.</response>
    /// <remarks>
    /// Requires SuperAdmin or Admin role.
    /// </remarks>
    [HttpPatch]
    [Route(ControllerScheduleNaming)]
    [ProducesResponseType(typeof(UserWorkScheduleDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorHandlerResponse), StatusCodes.Status400BadRequest)]
    [Authorize(Roles = nameof(Roles.SuperAdmin) + "," + nameof(Roles.Admin))]
    public async Task<IActionResult> UpdateTranslatorSchedule([FromBody] UserWorkScheduleDto request)
    {
        var newSchedule = await _userWorkScheduleService.UpdateUserWorkScheduleAsync(request);
        return Ok(newSchedule);
    }

    /// <summary>
    /// Adds a new translator to the system.
    /// </summary>
    /// <param name="request">The details of the new translator.</param>
    /// <param name="offset">Timezone offset.</param>
    /// <returns>The newly created translator data.</returns>
    /// <response code="200">OK - The translator was added successfully.</response>
    /// <response code="400">BadRequest - The request data is invalid.</response>
    /// <remarks>
    /// Requires SuperAdmin or Admin role.
    /// </remarks>
    [HttpPut]
    [Route("[Action]")]
    [Authorize(Roles = nameof(Roles.SuperAdmin) + "," + nameof(Roles.Admin))]
    public async Task<IActionResult> AddTranslator([FromBody] AddTranslatorRequest request, [FromQuery] int offset = 3)
    {
        var newTranslator = await _userService.AddTranslatorAsync(request, offset);
        return Ok(newTranslator);
    }
    
    /// <summary>
    /// Updates an existing translator's information.
    /// </summary>
    /// <param name="request">The updated details of the translator.</param>
    /// <param name="offset">Timezone offset.</param>
    /// <returns>The updated translator data.</returns>
    /// <response code="200">OK - The translator was updated successfully.</response>
    /// <response code="400">BadRequest - The request data is invalid.</response>
    /// <remarks>
    /// Requires SuperAdmin or Admin role.
    /// </remarks>
    [HttpPatch]
    [Route("[Action]")]
    [Authorize(Roles = nameof(Roles.SuperAdmin) + "," + nameof(Roles.Admin))]
    public async Task<IActionResult> UpdateTranslator([FromBody] UpdateTranslatorRequest request, [FromQuery] int offset = 3)
    {
        var newTranslator = await _userService.UpdateTranslatorAsync(request, offset);
        return Ok(newTranslator);
    }
    
    /// <summary>
    /// Updates company information.
    /// </summary>
    /// <param name="request">The updated company details.</param>
    /// <returns>The updated company data.</returns>
    /// <response code="200">OK - The company was updated successfully.</response>
    /// <remarks>
    /// Requires SuperAdmin or Admin role.
    /// </remarks>
    [HttpPatch]
    [Route("[Action]")]
    [Authorize(Roles = nameof(Roles.SuperAdmin) + "," + nameof(Roles.Admin))]
    public async Task<IActionResult> UpdateCompany([FromBody] UpdateCompanyRequest request)
    {
        var newCompany = await _userService.UpdateCompanyAsync(request);
        return Ok(newCompany);
    }
    
    /// <summary>
    /// Updates a client's plan.
    /// </summary>
    /// <param name="request">Contains the client ID and the new plan ID.</param>
    /// <returns>No content (200) on success.</returns>
    /// <response code="200">OK - Client's plan updated successfully.</response>
    /// <remarks>
    /// Requires SuperAdmin or Admin role.
    /// </remarks>
    [HttpPatch]
    [Route("[Action]")]
    [Authorize(Roles = nameof(Roles.SuperAdmin) + "," + nameof(Roles.Admin))]
    public async Task<IActionResult> UpdateClientPlan([FromBody] UpdatePlanRequest request)
    {
        await _userService.UpdateClientPlanAsync(request);
        return Ok();
    }
    
    /// <summary>
    /// Removes a client's plan.
    /// </summary>
    /// <param name="clientId">The ID of the client.</param>
    /// <returns>No content (200) on success.</returns>
    /// <response code="200">OK - Client's plan removed successfully.</response>
    /// <remarks>
    /// Requires SuperAdmin or Admin role.
    /// </remarks>
    [HttpDelete]
    [Route("[Action]")]
    [Authorize(Roles = nameof(Roles.SuperAdmin) + "," + nameof(Roles.Admin))]
    public async Task<IActionResult> RemoveClientPlan([FromQuery] Guid clientId)
    {
        var request = new UpdatePlanRequest()
        {
            PlanId = null,
            ClientId = clientId,
            ContractNumber = null,
            ContractFinishAt = null,
            ContractStartAt = null
        };
        await _userService.UpdateClientPlanAsync(request);
        return Ok();
    }
    
    /// <summary>
    /// Disables a translator by ID.
    /// </summary>
    /// <param name="translatorId">The unique identifier of the translator to disable.</param>
    /// <returns>No content (200) on success.</returns>
    /// <response code="200">OK - The translator was disabled successfully.</response>
    /// <remarks>
    /// Requires SuperAdmin or Admin role.
    /// </remarks>
    [HttpDelete]
    [Route("[Action]")]
    [Authorize(Roles = nameof(Roles.SuperAdmin) + "," + nameof(Roles.Admin))]
    public async Task<IActionResult> RemoveTranslator([FromQuery] Guid translatorId)
    {
        await _userService.DisableTranslatorAsync(translatorId);
        return Ok();
    }
    
    /// <summary>
    /// Disables a company.
    /// </summary>
    /// <param name="companyId">The ID of the company to disable.</param>
    /// <returns>No content (200) on success.</returns>
    /// <response code="200">OK - The company was disabled successfully.</response>
    /// <remarks>
    /// Requires SuperAdmin or Admin role.
    /// </remarks>
    [HttpDelete]
    [Route("[Action]")]
    [Authorize(Roles = nameof(Roles.SuperAdmin) + "," + nameof(Roles.Admin))]
    public async Task<IActionResult> RemoveCompany([FromQuery] Guid companyId)
    {
        await _userService.DisableCompanyAsync(companyId);
        return Ok();
    }
    
    /// <summary>
    /// Disables a client by ID.
    /// </summary>
    /// <param name="clientId">The unique identifier of the client to disable.</param>
    /// <returns>No content (200) on success.</returns>
    /// <response code="200">OK - The client was disabled successfully.</response>
    /// <remarks>
    /// Requires SuperAdmin or Admin role.
    /// </remarks>
    [HttpDelete]
    [Route("[Action]")]
    [Authorize(Roles = nameof(Roles.SuperAdmin) + "," + nameof(Roles.Admin))]
    public async Task<IActionResult> RemoveClient([FromQuery] Guid clientId)
    {
        await _userService.DisableClientAsync(clientId);
        return Ok();
    }
    
    /// <summary>
    /// Disables an administrator.
    /// </summary>
    /// <param name="adminId">The ID of the administrator to disable.</param>
    /// <returns>No content (200) on success.</returns>
    /// <response code="200">OK - The administrator was disabled successfully.</response>
    /// <remarks>
    /// Requires SuperAdmin role.
    /// </remarks>
    [HttpDelete]
    [Route("[Action]")]
    [Authorize(Roles = nameof(Roles.SuperAdmin))]
    public async Task<IActionResult> RemoveAdmin([FromQuery] Guid adminId)
    {
        await _userService.DisableAdminAsync(adminId);
        return Ok();
    }
    
    /// <summary>
    /// Removes a plan request.
    /// </summary>
    /// <param name="requestPlanId">The ID of the plan request to remove.</param>
    /// <returns>No content (200) on success.</returns>
    /// <response code="200">OK - The plan request was removed successfully.</response>
    /// <remarks>
    /// Requires SuperAdmin or Admin role.
    /// </remarks>
    [HttpDelete]
    [Route("[Action]")]
    [Authorize(Roles = nameof(Roles.SuperAdmin) + "," + nameof(Roles.Admin))]
    public async Task<IActionResult> RemovePlanRequest([FromQuery] Guid requestPlanId)
    {
        await _planService.RemovePlanRequestAsync(requestPlanId);
        return Ok();
    }
    
    /// <summary>
    /// Removes a worker from a company.
    /// </summary>
    /// <param name="workerId">The ID of the worker to remove.</param>
    /// <param name="companyId">The ID of the company.</param>
    /// <returns>No content (200) on success.</returns>
    /// <response code="200">OK - The worker was successfully removed from the company.</response>
    /// <response code="400">BadRequest - Invalid request data (e.g., worker or company not found).</response>
    /// <remarks>
    /// Requires SuperAdmin or Admin role.
    /// </remarks>
    [HttpDelete]
    [Route("[Action]")]
    [Authorize(Roles = nameof(Roles.SuperAdmin) + "," + nameof(Roles.Admin))]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorHandlerResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RemoveWorkerFromCompany([FromQuery] Guid workerId, [FromQuery] Guid companyId)
    {
        await _companyService.RemoveWorkerFromCompanyAsync(workerId, companyId);
        return Ok();
    }

    /// <summary>
    /// Adds a new administrator.
    /// </summary>
    /// <param name="request">The details of the new administrator.</param>
    /// <returns>The newly created administrator data.</returns>
    /// <response code="200">OK - The administrator was added successfully.</response>
    /// <remarks>
    /// Requires SuperAdmin role.
    /// </remarks>
    [HttpPut]
    [Route("[Action]")]
    [Authorize(Roles = nameof(Roles.SuperAdmin))]
    [ProducesResponseType(typeof(AdminDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> AddAdmin([FromBody] AddAdminRequest request)
    {
        var newAdmin = await _userService.AddAdminAsync(request);
        return Ok(newAdmin);
    }

    /// <summary>
    /// Adds a new company.
    /// </summary>
    /// <param name="request">The details of the new company.</param>
    /// <returns>The newly created company data.</returns>
    /// <response code="200">OK - The company was added successfully.</response>
    /// <remarks>
    /// Requires SuperAdmin or Admin role.
    /// </remarks>
    [HttpPut]
    [Route("[Action]")]
    [Authorize(Roles = nameof(Roles.SuperAdmin) + "," + nameof(Roles.Admin))]
    public async Task<IActionResult> AddCompany([FromBody] AddCompanyRequest request)
    {
        var newCompany = await _userService.AddCompanyAsync(request);
        return Ok(newCompany);
    }
    
    /// <summary>
    /// Resends the password and QR code for a company.
    /// </summary>
    /// <param name="request">Contains the company ID.</param>
    /// <returns>No content (200) on success.</returns>
    /// <response code="200">OK - Password and QR code resent successfully.</response>
    /// <remarks>
    /// Requires SuperAdmin or Admin role.
    /// </remarks>
    [HttpPost]
    [Route("[Action]")]
    [Authorize(Roles = nameof(Roles.SuperAdmin) + "," + nameof(Roles.Admin))]
    public async Task<IActionResult> ResendCompanyPasswordAndQr([FromBody] ResendCompanyPasswordAndQrRequest request)
    {
        await _userService.ResendCompanyPasswordAndQr(request);
        return Ok();
    }
}