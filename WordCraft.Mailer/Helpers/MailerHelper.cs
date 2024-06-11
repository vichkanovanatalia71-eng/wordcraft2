using RazorEngine;
using RazorEngine.Templating;
using WordCraft.Constants.Enums;

namespace WordCraft.Mailer.Helpers;

public static class MailerHelper
{
    /// <summary>
    /// Gets email template by type.
    /// </summary>
    /// <param name="emailTemplateType">The type of the email template to be sent.</param>
    /// <param name="model">The model for email template.</param>
    public static async Task<string> GetEmailTemplateAsync<T>(EmailTemplateType emailTemplateType, T model)
    {
        var templatePath = "";
        var currentDirectory = AppDomain.CurrentDomain.BaseDirectory;
        
        switch (emailTemplateType)
        {
            /*case EmailTemplateType.SendEmailRequest:
                templatePath = Path.Combine(currentDirectory, "EmailTemplates/InterviewRequestTemplate.cshtml");
                break;*/
            case EmailTemplateType.ConfirmEmail:
                break;
            case EmailTemplateType.ResetPassword:
                break;
        }

        if (File.Exists(templatePath))
        {
            var template = await File.ReadAllTextAsync(templatePath);
            return Engine.Razor.RunCompile(template, "templateKey", null, model);
        }

        throw new FileNotFoundException();
    }
}