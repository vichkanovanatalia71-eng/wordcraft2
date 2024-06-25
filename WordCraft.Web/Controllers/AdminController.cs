using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WordCraft.Constants.Enums;
using WordCraft.Extensions;
using WordCraft.Extensions.Pagination;
using WordCraft.Models;
using WordCraft.Models.Pagination;
using WordCraft.Models.Users.Dto;
using WordCraft.Users.Services;

namespace WordCraft.Web.Controllers;

public class AdminController : ControllerBaseExtended
{
    private readonly IUserService _userService;
    
    public AdminController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpPost]
    [Authorize(Roles = nameof(Roles.SuperAdmin) + "," + nameof(Roles.Admin))]
    [ProducesResponseType(typeof(PaginatedList<TranslatorDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorHandlerResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorHandlerResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetTranslatorsList([FromBody] PaginatedListSearchRequest request)
    {
        var translatorsList = await _userService.GetTranslatorsListAsync(request);
        return Ok(translatorsList);
    }

    [HttpPut]
    [Authorize(Roles = nameof(Roles.SuperAdmin))]
    public async Task<IActionResult> Insert1000Translators()
    {
        await _userService.Insert1000TranslatorsAsync();
        return Ok();
    }
}