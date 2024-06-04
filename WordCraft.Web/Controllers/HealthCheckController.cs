using Microsoft.AspNetCore.Mvc;

namespace WordCraft.Web.Controllers;

[ApiController]
[Route("[controller]")]
public class HealthCheckController : ControllerBase
{
    [HttpGet]
    public string Get()
    {
        return "It is alive";
    }
}
