using Amazon.S3;
using Amazon.S3.Model;
using Amazon.S3.Transfer;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using WordCraft.Constants;

namespace WordCraft.Storage.Services;

public class BucketService : IBucketService
{
    private readonly AmazonS3Client _amazonS3Client;
    private readonly BucketOptions _bucketOptions;
    
    public BucketService(AmazonS3Client amazonS3Client, IOptions<BucketOptions> bucketOptions)
    {
        _amazonS3Client = amazonS3Client;
        _bucketOptions = bucketOptions.Value;
    }
    
    public async Task UploadFileAsync(IFormFile file, string key)
    {
        await using (var memoryStream = new MemoryStream())
        {
            await file.CopyToAsync(memoryStream);

            var fileTransferUtility = new TransferUtility(_amazonS3Client);
            await fileTransferUtility.UploadAsync(new TransferUtilityUploadRequest()
            {
                InputStream = memoryStream,
                BucketName = _bucketOptions.BucketName,
                Key = key,
                CannedACL = S3CannedACL.PublicRead
            });
        }
    }

    public async Task<Stream> DownloadFileAsync(string key)
    {
        var request = new GetObjectRequest
        {
            BucketName = _bucketOptions.BucketName,
            Key = key
        };
        
        var responseStream = await _amazonS3Client.GetObjectAsync(request);
        return responseStream.ResponseStream;
    }
}