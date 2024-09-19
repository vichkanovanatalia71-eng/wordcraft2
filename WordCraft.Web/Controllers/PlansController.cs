using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using WordCraft.Constants.Enums;
using WordCraft.Extensions;
using WordCraft.Models;
using WordCraft.Models.UserPlans;
using WordCraft.UserPlans.Services;

namespace WordCraft.Web.Controllers;

[ApiController]
[Route("[controller]/[action]")]
public class PlansController : ControllerBaseExtended
{
    private readonly IPlanService _planService;

    public PlansController(IPlanService planService)
    {
        _planService = planService;
    }
    
    /// <summary>
    /// Gets a list of available plans with their values and names.
    /// </summary>
    /// <returns>A list of plan value and name pairs.</returns>
    /// <response code="200">OK - The list of plans was retrieved successfully.</response>
    [HttpGet]
    //[EnableCors("AllowSpecificEndpoint")]
    [ProducesResponseType(typeof(List<ValueNameModel>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPlansList()
    {
        var planDescriptions = EnumExtension.GetEnumDescriptions<Plans>();
        var listOfPlans = planDescriptions
            .Select(entry => new ValueNameModel()
            {
                Value = entry.Value,
                Name = entry.Key
            })
            .ToList();

        return Ok(listOfPlans);
    }

    /// <summary>
    /// Orders a plan.
    /// </summary>
    /// <param name="request">Contains the plan ID and optional details.</param>
    /// <returns>No content (200) on success.</returns>
    /// <response code="200">OK - The plan was ordered successfully.</response>
    /// <response code="400">BadRequest - Invalid request data (e.g., plan not found or insufficient funds).</response>
    /// <remarks>
    /// Allows CORS from specific origins (configured in 'AllowSpecificEndpoint').
    /// </remarks>
    [HttpPost]
    [EnableCors("AllowSpecificEndpoint")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorHandlerResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> OrderPlan([FromBody] OrderPlanRequest request)
    {
        await _planService.AddPlanRequestAsync(request);
        return Ok();
    }
    
}