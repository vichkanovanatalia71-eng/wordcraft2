using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using WordCraft.Constants.Enums;
using WordCraft.Extensions;
using WordCraft.Models;

namespace WordCraft.Web.Controllers;

[ApiController]
[Route("[controller]/[action]")]
public class PlansController : ControllerBaseExtended
{
    /// <summary>
    /// Gets a list of available plans with their values and names.
    /// </summary>
    /// <returns>A list of plan value and name pairs.</returns>
    /// <response code="200">OK - The list of plans was retrieved successfully.</response>
    [HttpGet]
    [EnableCors("AllowSpecificEndpoint")]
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
}