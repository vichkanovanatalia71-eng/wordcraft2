using Amazon;

namespace WordCraft.Constants;

/// <summary>
/// Configuration options related to storage.
/// </summary>
public class BucketOptions
{
    /// <summary>
    /// The configuration section name for bucket options.
    /// </summary>
    public const string SectionName = "S3Options";
    
    public string BucketName { get; set; }
    public string S3ServerUrl { get; set; }
    public string AccessKey { get; set; }
    public string SecretKey { get; set; }
    public string Region { get; set; }

    public RegionEndpoint GetS3RegionEndpoint()
    {
        return RegionEndpoint.GetBySystemName(Region);
    }
}
