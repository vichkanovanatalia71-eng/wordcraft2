namespace WordCraft.Constants;

/// <summary>
/// Configuration options related to authentication.
/// </summary>
public class AuthOptions
{
    /// <summary>
    /// The configuration section name for authentication options.
    /// </summary>
    public const string SectionName = "AuthOptions";
    
    /// <summary>
    /// The path to redirect to when a user needs to log in.
    /// </summary>
    public string LoginPath { get; set; }

    /// <summary>
    /// The path to redirect to when a user attempts to access a resource for which they are not authorized.
    /// </summary>
    public string AccessDeniedPath { get; set; }

    /// <summary>
    /// The name of the authentication cookie.
    /// </summary>
    public string CookieName { get; set; }
    
    /// <summary>
    /// The name of the base authentication cookie domain.
    /// </summary>
    public string BaseDomain { get; set; }

    /// <summary>
    /// The lifetime of the authentication cookie, in minutes.
    /// </summary>
    public int Lifetime { get; set; }

    /// <summary>
    /// Indicates if the authentication cookie expiration time will reset with each request.
    /// </summary>
    public bool SlidingExpiration { get; set; }
    
    /// <summary>
    /// Token Secret for auth validation.
    /// </summary>
    public string TokenSecret { get; set; }
}
