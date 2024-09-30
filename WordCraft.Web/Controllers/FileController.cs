using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WordCraft.Companies.Services;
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
    private readonly ICompanyService _companyService;
    private readonly IUserService _userService;
    
    public FileController(IUserFilesService userFilesService, IUserService userService, ICompanyService companyService)
    {
        _userFilesService = userFilesService;
        _userService = userService;
        _companyService = companyService;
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
    public async Task<UploadFileResponse> UploadAvatar(IFormFile file)
    {
        var userGuid = this.GetUserGuidFromHttpContext();
        var uploadedFileResponse = await _userFilesService.UploadUserFileAsync(file, userGuid, FileTypes.Avatar);
        await _userService.UpdateUserAvatarAsync(uploadedFileResponse.Key, userGuid);
        
        return new UploadFileResponse()
        {
            Message = $"{uploadedFileResponse.FileType} has being successfully uploaded.",
            Url = uploadedFileResponse.Key
        };
    }
    
    /// <summary>
    /// Uploads a new avatar image for the new user created by admin.
    /// </summary>
    /// <param name="file">The avatar image file to upload.</param>
    /// <returns>Information about the uploaded file.</returns>
    /// <response code="201">Created - The avatar image was uploaded successfully.</response>
    /// <response code="400">BadRequest - The request data is invalid (e.g., missing file or invalid format).</response>
    /// <response code="413">RequestEntityTooLarge - The uploaded file exceeds the size limit (default 5MB).</response>
    /// <response code="415">UnsupportedMediaType - The uploaded file format is not supported.</response>
    /// <remarks>
    /// Requires SuperAdmin or Admin role.
    /// The maximum file size allowed is 5MB.
    /// </remarks>
    [HttpPost]
    [Authorize(Roles = nameof(Roles.SuperAdmin) + "," + nameof(Roles.Admin))]
    [RequestFormLimits(MultipartBodyLengthLimit = 5242880)] // 5 mb
    [DisableRequestSizeLimit]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(UploadFileResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorHandlerResponse))]
    [ProducesResponseType(StatusCodes.Status413RequestEntityTooLarge, Type = typeof(ErrorHandlerResponse))]
    [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType, Type = typeof(ErrorHandlerResponse))]
    public async Task<UploadFileResponse> UploadAvatarForUser(IFormFile file)
    {
        var userGuid = this.GetUserGuidFromHttpContext();
        var uploadedFileResponse = await _userFilesService.UploadUserFileAsync(file, userGuid, FileTypes.AdminAvatar);
        
        return new UploadFileResponse()
        {
            Message = $"{uploadedFileResponse.FileType} has being successfully uploaded.",
            Url = uploadedFileResponse.Key
        };
    }

    [HttpGet]
    [Authorize(Roles = nameof(Roles.SuperAdmin) + "," + nameof(Roles.Admin))]
    public async Task<IActionResult> GetResponsiblePersonQrCode(int companyId)
    {
        var qrBytes = await _companyService.GetQrCodeForCompanyAsync(companyId);
        return File(qrBytes, "image/png");
    }
}