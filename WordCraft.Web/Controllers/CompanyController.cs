using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WordCraft.Companies.Services;
using WordCraft.Extensions;
using WordCraft.Models;
using WordCraft.Models.Company;
using WordCraft.Models.Users.Dto;

namespace WordCraft.Web.Controllers;

[ApiController]
[Route("[controller]/[action]")]
public class CompanyController : ControllerBaseExtended
{
    private readonly ICompanyService _companyService;

    public CompanyController(ICompanyService companyService)
    {
        _companyService = companyService;
    }

    /// <summary>
    /// Gets company data by company ID.
    /// </summary>
    /// <param name="companyId">The unique identifier of the company.</param>
    /// <returns>The company data.</returns>
    /// <response code="200">OK - The company data was retrieved successfully.</response>
    /// <response code="400">BadRequest - Company not found or disabled.</response>
    /// <remarks>
    /// Requires any authenticated user role.
    /// </remarks>
    [HttpGet]
    [Authorize]
    [ProducesResponseType(typeof(CompanyDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorHandlerResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetCompanyData([FromQuery] int companyId)
    {
        var company = await _companyService.GetCompanyDataByIdAsync(companyId);
        return Ok(company);
    }

    /// <summary>
    /// Adds the currently authenticated user to a company.
    /// </summary>
    /// <param name="request">Contains the company ID and invite token.</param>
    /// <returns>No content (200) on success.</returns>
    /// <response code="200">OK - The user was successfully added to the company.</response>
    /// <response code="400">BadRequest - Invalid request data (e.g., invalid company ID, invite token, or user already in company).</response>
    /// <remarks>
    /// Requires any authenticated user role.
    /// </remarks>
    [HttpPost]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorHandlerResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> JoinCompany([FromBody] JoinCompanyRequest request)
    {
        var userId = this.GetCurrentUserGuid();
        await _companyService.AddUserToCompanyAsync(userId, request.CompanyId, request.InviteToken);
        return Ok();
    }
}