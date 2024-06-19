using Microsoft.AspNetCore.Http;
using WordCraft.Constants.Enums;
using WordCraft.Models.Files;

namespace WordCraft.Users.Services;

public interface IUserFilesService
{
    Task<UploadFileResponse> UploadUserFileAsync(IFormFile file, Guid userId, FileTypes fileType);
}