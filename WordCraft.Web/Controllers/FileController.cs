using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WordCraft.Constants.Enums;
using WordCraft.Extensions;
using WordCraft.Models;
using WordCraft.Models.Files;
using WordCraft.Users.Services;

namespace WordCraft.Web.Controllers;

[ApiController]
[Route("[controller]/[action]")]
public class FileController : ControllerBaseExtended
{
    private readonly IUserFilesService _userFilesService;
    private readonly IUserService _userService;
    
    public FileController(IUserFilesService userFilesService, IUserService userService)
    {
        _userFilesService = userFilesService;
        _userService = userService;
    }
    
    /// <summary>
    /// Handles request for uploading Avatar with authorization and size/content type validation.
    /// </summary>
    /// <param name="file">The file to upload.</param>
    /// <remarks>
    /// Available content types: "image/jpeg", "image/png"
    /// </remarks>
    /// <returns>
    /// A response indicating success (201 Created) with an UploadFileResponse or error (400 Bad Request, 413 Request Entity Too Large,
    /// 415 Unsupported Media Type) with an ErrorHandlerResponse.
    /// </returns>
    [HttpPost]
    [Authorize]
    [RequestFormLimits(MultipartBodyLengthLimit = 5242880)] // 5 mb
    [DisableRequestSizeLimit]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(UploadFileResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorHandlerResponse))]
    [ProducesResponseType(StatusCodes.Status413RequestEntityTooLarge, Type = typeof(ErrorHandlerResponse))]
    [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType, Type = typeof(ErrorHandlerResponse))]
    public async Task<IActionResult> UploadAvatar(IFormFile file)
    {
        var userGuid = this.GetUserGuidFromHttpContext();
        var uploadedFileResponse = await _userFilesService.UploadUserFileAsync(file, userGuid, FileTypes.Avatar);
        await _userService.UpdateUserAvatarAsync(uploadedFileResponse.Url, userGuid);
        return Ok(uploadedFileResponse);
    }
}