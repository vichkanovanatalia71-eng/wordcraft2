using System.Security.Claims;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using WordCraft.Exceptions.Exceptions;

namespace WordCraft.Extensions;

[ApiController]
[Route("[controller]/[action]")]
public class ControllerBaseExtended : ControllerBase
{
    protected Guid GetCurrentUserGuid()
    {
        return this.GetUserGuidFromHttpContext();
    }
    protected Guid? GetCurrentUserGuidOrDefault()
    {
        return this.GetUserGuidOrDefaultFromHttpContext();
    }
}

public static class ControllerUtil
{
    public static Guid GetUserGuidFromHttpContext(this ControllerBase controllerBase)
    {
        var userId = controllerBase.User.Claims.Where(c => c.Type == ClaimTypes.Sid).Select(c => c.Value).SingleOrDefault();
        if (userId == null)
        {
            throw new BadRequestException("Wrong user. Try relogin");
        }
        var stringGuidIsCorrect = Guid.TryParse(userId, out var userGuid);
        if (!stringGuidIsCorrect)
        {
            throw new BadRequestException("Wrong user id");
        }

        return userGuid;
    }
    
    public static Guid? GetUserGuidOrDefaultFromHttpContext(this ControllerBase controllerBase)
    {
        var userId = controllerBase.User.Claims.Where(c => c.Type == ClaimTypes.Sid).Select(c => c.Value).SingleOrDefault();
        if (userId == null)
        {
            return null;
        }
        var stringGuidIsCorrect = Guid.TryParse(userId, out var userGuid);
        if (!stringGuidIsCorrect)
        {
            return null;
        }

        return userGuid;
    }

    public static string? GetUserEmailOrDefaultFromHttpContext(this ControllerBase controllerBase)
    {
        var email = controllerBase.User.Claims.Where(c => c.Type == ClaimTypes.Email).Select(c => c.Value).SingleOrDefault();
        return email ?? null;
    }
}