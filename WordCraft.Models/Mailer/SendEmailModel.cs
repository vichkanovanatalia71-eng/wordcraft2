namespace WordCraft.Models.Mailer;

public class SendEmailModel
{
    public string Body { get; set; }
    public string Subject { get; set; }
    public string MailTo { get; set; }
}
