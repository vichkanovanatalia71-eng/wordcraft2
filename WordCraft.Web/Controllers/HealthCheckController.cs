using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WordCraft.RabbitMq.Services;

namespace WordCraft.Web.Controllers;

[ApiController]
[Route("[controller]")]
public class HealthCheckController : ControllerBase
{
    private readonly IRabbitMqService _rabbitMqService;
    public HealthCheckController(IRabbitMqService rabbitMqService)
    {
        _rabbitMqService = rabbitMqService;
    }
    
    [HttpGet]
    [Route("[Action]")]
    public async Task SSS()
    {
        await _rabbitMqService.SendMessage("DA??", "", TimeSpan.FromSeconds(10));
    }
    
    [HttpDelete]
    [Route("[Action]")]
    public async Task SSS2()
    {
        
        await _rabbitMqService.ClearDelayQueueAsync();
    }
    
    [HttpGet]
    public string Get()
    {
        return "It is alive";
    }
    
    [HttpGet("[action]")]
    [Authorize]
    public string GetForAuthorized()
    {
        return "It is alive and authorized";
    }
}
