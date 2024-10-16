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

    public async Task<bool> SendEmailAsync(SendEmailModel emailDetails, byte[]? attachment = null)
    {
        try
        {
            var email = new MimeMessage();
            email.From.Add(MailboxAddress.Parse(_mailSettings.MailFrom));
            email.To.Add(MailboxAddress.Parse(emailDetails.MailTo));
            email.Subject = emailDetails.Subject;

            var builder = new BodyBuilder();
            builder.HtmlBody = emailDetails.Body;

            if (attachment != null)
            {
                builder.Attachments.Add("QRCode.png", attachment, ContentType.Parse("image/png"));
            }

            email.Body = builder.ToMessageBody();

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
