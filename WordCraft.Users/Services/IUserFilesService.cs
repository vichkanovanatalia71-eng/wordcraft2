using Microsoft.AspNetCore.Http;
using WordCraft.Constants.Enums;
using WordCraft.Data.Models.Files;

namespace WordCraft.Users.Services;

public interface IUserFilesService
{
    Task<UserFile> UploadUserFileAsync(IFormFile file, Guid userId, FileTypes fileType);
}