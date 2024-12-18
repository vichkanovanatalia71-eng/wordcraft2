using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using WordCraft.Constants.Enums;
using WordCraft.Exceptions.Exceptions;

namespace WordCraft.Extensions;

[ApiController]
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

    protected List<Roles>? GetCurrentUserRoles()
    {
        return this.GetUserRolesFromHttpContext();
    }
}

public static class ControllerUtil
{
    public static Guid GetUserGuidFromHttpContext(this ControllerBase controllerBase)
    {
        var userId = controllerBase.User.Claims.Where(c => c.Type == ClaimTypes.Sid).Select(c => c.Value).SingleOrDefault();
        if (userId == null)
        {
            throw new BadRequestException("Не вірний користувач");
        }
        var stringGuidIsCorrect = Guid.TryParse(userId, out var userGuid);
        if (!stringGuidIsCorrect)
        {
            throw new BadRequestException("Не вірний userId");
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

    public static List<Roles>? GetUserRolesFromHttpContext(this ControllerBase controllerBase)
    {
        var rawRoles = controllerBase.User.Claims.Where(c => c.Type == ClaimTypes.Role).Select(c => c.Value).ToList();
        if (rawRoles.Count == 0)
        {
            return null;
        }

        var parsedRoleList = new List<Roles>();
        foreach (var rawRole in rawRoles)
        {
            if (Enum.TryParse(rawRole, out Roles parsedRole))
            {
                parsedRoleList.Add(parsedRole);
            }
        }
        return parsedRoleList;
    }
}