using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using MimeKit.Text;
using WordCraft.Constants;
using WordCraft.Models.Mailer;
using SmtpClient = MailKit.Net.Smtp.SmtpClient;

namespace WordCraft.Mailer.Services;

/// <summary>
/// Implements the <see cref="IMailerService"/> interface.
/// </summary>
public class MailService : IMailerService
{
    private readonly MailSettings _mailSettings;

    public MailService(IOptions<MailSettings> mailSettings)
    {
        _mailSettings = mailSettings.Value;
    }

    public async Task<bool> SendEmailAsync(SendEmailModel emailDetails)
    {
        try
        {
            var email = new MimeMessage();
            email.From.Add(MailboxAddress.Parse(_mailSettings.Mail));
            email.To.Add(MailboxAddress.Parse(emailDetails.MailTo));
            email.Subject = emailDetails.Subject;
            email.Body = new TextPart(TextFormat.Html) { Text = emailDetails.Body };
        
            using var smtp = new SmtpClient();
            await smtp.ConnectAsync(_mailSettings.Host, _mailSettings.Port, SecureSocketOptions.SslOnConnect);
            await smtp.AuthenticateAsync(_mailSettings.Mail, _mailSettings.Password);
            await smtp.SendAsync(email);
            await smtp.DisconnectAsync(true);

            return true;
        }
        catch
        {
            return false;
        }
    }
}
