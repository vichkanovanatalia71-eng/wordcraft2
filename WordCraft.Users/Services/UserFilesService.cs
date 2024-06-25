using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using WordCraft.Constants;
using WordCraft.Constants.Enums;
using WordCraft.Data.Access.Repositories.Users;
using WordCraft.Data.Models.Files;
using WordCraft.Exceptions.Exceptions;
using WordCraft.Models.Files;
using WordCraft.Storage.Helpers;
using WordCraft.Storage.Services;

namespace WordCraft.Users.Services;

public class UserFilesService : IUserFilesService
{
    private readonly IUserFilesRepository _userFilesRepository;
    private readonly IUserRepository _userRepository;
    private readonly IBucketService _bucketService;
    private readonly BucketOptions _bucketOptions;
    
    public UserFilesService(
        IBucketService bucketService,
        IOptions<BucketOptions> bucketOptions,
        IUserRepository userRepository,
        IUserFilesRepository userFilesRepository
        )
    {
        _bucketOptions = bucketOptions.Value;
        _bucketService = bucketService;
        _userRepository = userRepository;
        _userFilesRepository = userFilesRepository;
    }
    
    public async Task<UploadFileResponse> UploadUserFileAsync(IFormFile file, Guid userId, FileTypes fileType)
    {
        var contentType = file.ContentType;
        
        // check content type
        if (!FileHelper.IsContentTypeValid(contentType, fileType))
            throw new UnsupportedMediaTypeException();
        
        // check size
        if (!FileHelper.IsFileSizeValid(file.Length, fileType))
            throw new RequestEntityTooLargeException();
        
        // check if user exists
        var user = await _userRepository.GetUserByGuidAsync(userId);
        if (user == null)
            throw new BadRequestException("Wrong user");

        // Generate file key
        var key = FileHelper.GenerateFileKey(userId, contentType, fileType);

        // upload file
        await _bucketService.UploadFileAsync(file, key);
        
        // insert into database
        var userFile = new UserFile
        {
            ContentType = contentType,
            Key = key,
            UserId = user.UserId,
            FileType = fileType.ToString()
        };
        await _userFilesRepository.AddUserFileAsync(userFile);
        
        return new UploadFileResponse()
        {
            Message = $"{fileType.ToString()} has being successfully uploaded.",
            Url = $"{_bucketOptions.S3ServerUrl}/{_bucketOptions.BucketName}/{key}"
        };
    }
}