using WordCraft.Models.Mailer;

namespace WordCraft.Mailer.Services;

/// <summary>
/// Provides functionalities to send emails using the configured mail settings.
/// </summary>
public interface IMailerService
{  
    /// <summary>
    /// Sends an email asynchronously using the provided email details.
    /// </summary>
    /// <param name="emailDetails">The details of the email to be sent, including the recipient, subject, and body.</param>
    /// <param name="attachment">Attachment.</param>
    Task<bool> SendEmailAsync(SendEmailModel emailDetails, byte[]? attachment = null);
}
