using WordCraft.Constants.Enums;

namespace WordCraft.Storage.Helpers;

/// <summary>
/// Helper class for file-related operations such as size validation, content type recognition, and random filename generation.
/// </summary>
public static class FileHelper
{
    private static readonly long MaxImageSize = GetSizeInBytes(5);
    
    private static readonly string[] ValidImageContentTypes =
    {
        "image/jpeg",
        "image/png"
    };
    private static long GetSizeInBytes(int mb)
    {
        return mb * 1024 * 1024;
    }
    
    private static readonly Dictionary<string, string> ContentTypeToExtensionMap = new ()
    {
        { "image/jpeg", ".jpg" },
        { "image/png", ".png" }
    };
    
    /// <summary>
    /// Checks if a file size is valid based on its type.
    /// </summary>
    /// <param name="size">The size of the file in bytes.</param>
    /// <param name="fileType">The type of the file.</param>
    /// <returns>True if the file size is within the allowed limit for the given type; otherwise, false.</returns>
    public static bool IsFileSizeValid(long size, FileTypes fileType)
    {
        return fileType switch
        {
            FileTypes.Avatar => size <= MaxImageSize,
            FileTypes.AdminAvatar => size <= MaxImageSize,
            _ => false
        };
    }
    
    /// <summary>
    /// Checks whether a given content type is valid for a specific file type.
    /// </summary>
    /// <param name="contentType">The content type to check.</param>
    /// <param name="fileType">The file type to validate against.</param>
    /// <returns>
    ///   <c>true</c> if the content type is valid for the specified file type; otherwise, <c>false</c>.
    /// </returns>
    public static bool IsContentTypeValid(string contentType, FileTypes fileType)
    {
        return fileType switch
        {
            FileTypes.Avatar => ValidImageContentTypes.Contains(contentType),
            FileTypes.AdminAvatar => ValidImageContentTypes.Contains(contentType),
            _ => false
        };
    }
    
    /// <summary>
    /// Generates object key for s3 storage.
    /// </summary>
    public static string GenerateFileKey(Guid userId, string contentType, FileTypes? fileType)
    {
        var tempKey = "";
        if (fileType == FileTypes.AdminAvatar)
        {
            tempKey = Guid.NewGuid() + "/";
        }
        return $"{userId.ToString()}/{tempKey}{fileType.ToString()}{ContentTypeToExtensionMap[contentType]}";
    }
}