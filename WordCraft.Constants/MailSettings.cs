namespace WordCraft.Constants;

/// <summary>
/// Represents the mail settings configuration for the application.
/// </summary>
public class MailSettings
{
    /// <summary>
    /// The name of the configuration section in appsettings.json or other configuration providers.
    /// </summary>
    public const string SectionName = "MailSettings";
    
    /// <summary>
    /// Gets or sets the host name or IP address of the mail server.
    /// </summary>
    public string Host { get; set; }
    
    /// <summary>
    /// Gets or sets the port number used by the mail server.
    /// </summary>
    public int Port { get; set; }
    
    /// <summary>
    /// Login email.
    /// </summary>
    public string Mail { get; set; }
    
    /// <summary>
    /// Gets or sets the email address that will be used to send emails.
    /// </summary>
    public string MailFrom { get; set; }
    
    /// <summary>
    /// Gets or sets the password for the email account.
    /// </summary>
    public string Password { get; set; }    
    
    /// <summary>
    /// Gets or sets the email for interview request sending.
    /// </summary>
    public string InterviewRequestEmailReceiver { get; set; }
}
