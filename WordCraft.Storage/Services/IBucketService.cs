using Microsoft.AspNetCore.Http;

namespace WordCraft.Storage.Services;

public interface IBucketService
{
    /// <summary>
    /// Uploads a file to S3 bucket.
    /// </summary>
    /// <param name="file">The file to upload.</param>
    /// <param name="key">S3 object key.</param>
    Task UploadFileAsync(IFormFile file, string key);

    /// <summary>
    /// Downloads file by object key.
    /// </summary>
    /// <param name="key">S3 object key.</param>
    /// <returns>A stream representing file content.</returns>
    Task<Stream> DownloadFileAsync(string key);
}
