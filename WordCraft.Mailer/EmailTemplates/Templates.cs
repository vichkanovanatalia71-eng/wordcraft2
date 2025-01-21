namespace WordCraft.Mailer.EmailTemplates;

public static class Templates
{
    private const string SignUpTemplateSubject = @"Підтвердьте свою реєстрацію в WordCraft 🎉";
    private const string SignUpTemplate = @"<!DOCTYPE html>
<html lang=""uk"">
<head>
    <meta charset=""UTF-8"">
    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
    <style>
        body {
            font-family: Arial, sans-serif;
            background-color: #f4f4f9;
            margin: 0;
            padding: 0;
        }
        .container {
            max-width: 600px;
            margin: 20px auto;
            background-color: #ffffff;
            padding: 20px;
            border-radius: 10px;
            box-shadow: 0 4px 8px rgba(0, 0, 0, 0.1);
        }
        h1 {
            color: #333333;
            text-align: center;
        }
        .code {
            font-size: 24px;
            font-weight: bold;
            color: #007BFF;
            text-align: center;
            margin: 20px 0;
        }
        .message {
            font-size: 16px;
            color: #555555;
            margin-bottom: 20px;
        }
        .footer {
            font-size: 14px;
            color: #888888;
            text-align: center;
        }
    </style>
</head>
<body>
    <div class=""container"">
        <h1>Привіт, друже! 👋</h1>
        <p class=""message"">Вітаємо в <strong>WordCraft</strong>! Щоб завершити реєстрацію, введіть цей код підтвердження:</p>
        <div class=""code"">{{confirmation_code}}</div>
        <p class=""message"">Ми вже з нетерпінням чекаємо на спілкування в нашому додатку!</p>
        <p class=""message"">Якщо ви не реєструвалися, просто ігноруйте цей лист.</p>
        <p class=""footer"">З найкращими побажаннями,<br>Команда WordCraft 💙</p>
    </div>
</body>
</html>";
    
    private const string ResetPasswordTemplateSubject = @"Відновлення паролю в WordCraft 🔑";
    private const string ResetPasswordTemplate = @"<!DOCTYPE html>
<html lang=""uk"">
<head>
    <meta charset=""UTF-8"">
    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
    <style>
        body {
            font-family: Arial, sans-serif;
            background-color: #f4f4f9;
            margin: 0;
            padding: 0;
        }
        .container {
            max-width: 600px;
            margin: 20px auto;
            background-color: #ffffff;
            padding: 20px;
            border-radius: 10px;
            box-shadow: 0 4px 8px rgba(0, 0, 0, 0.1);
        }
        h1 {
            color: #333333;
            text-align: center;
        }
        .code {
            font-size: 24px;
            font-weight: bold;
            color: #FF5733;
            text-align: center;
            margin: 20px 0;
        }
        .message {
            font-size: 16px;
            color: #555555;
            margin-bottom: 20px;
        }
        .footer {
            font-size: 14px;
            color: #888888;
            text-align: center;
        }
    </style>
</head>
<body>
    <div class=""container"">
        <h1>Привіт, друже! 👋</h1>
        <p class=""message"">Не хвилюйся, ми допоможемо тобі відновити пароль до <strong>WordCraft</strong>. Введи цей код, щоб змінити пароль:</p>
        <div class=""code"">{{confirmation_code}}</div>
        <p class=""message"">Якщо ти не запитував відновлення паролю, просто ігноруй цей лист.</p>
        <p class=""footer"">З турботою,<br>Команда WordCraft 💙</p>
    </div>
</body>
</html>";

    private const string EmailUpdateTemplate = @"<!DOCTYPE html>
<html lang=""uk"">
<head>
    <meta charset=""UTF-8"">
    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
    <style>
        body {
            font-family: Arial, sans-serif;
            background-color: #f4f4f9;
            margin: 0;
            padding: 0;
        }
        .container {
            max-width: 600px;
            margin: 20px auto;
            background-color: #ffffff;
            padding: 20px;
            border-radius: 10px;
            box-shadow: 0 4px 8px rgba(0, 0, 0, 0.1);
        }
        h1 {
            color: #333333;
            text-align: center;
        }
        .code {
            font-size: 24px;
            font-weight: bold;
            color: #28A745;
            text-align: center;
            margin: 20px 0;
        }
        .message {
            font-size: 16px;
            color: #555555;
            margin-bottom: 20px;
        }
        .footer {
            font-size: 14px;
            color: #888888;
            text-align: center;
        }
    </style>
</head>
<body>
    <div class=""container"">
        <h1>Привіт, друже! 👋</h1>
        <p class=""message"">Твій email було оновлено для облікового запису <strong>WordCraft</strong>. Щоб підтвердити нову адресу, введи цей код:</p>
        <div class=""code"">{{confirmation_code}}</div>
        <p class=""message"">Якщо ти не запитував зміну email, просто ігноруй цей лист.</p>
        <p class=""footer"">З найкращими побажаннями,<br>Команда WordCraft 💙</p>
    </div>
</body>
</html>
";
    private const string EmailUpdateTemplateSubject = @"Зміна email адреси в WordCraft 📩";

    private const string NewPasswordTemplate = @"<!DOCTYPE html>
<html lang=""uk"">
<head>
    <meta charset=""UTF-8"">
    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
    <style>
        body {
            font-family: Arial, sans-serif;
            background-color: #f4f4f9;
            margin: 0;
            padding: 0;
        }
        .container {
            max-width: 600px;
            margin: 20px auto;
            background-color: #ffffff;
            padding: 20px;
            border-radius: 10px;
            box-shadow: 0 4px 8px rgba(0, 0, 0, 0.1);
        }
        h1 {
            color: #333333;
            text-align: center;
        }
        .code {
            font-size: 24px;
            font-weight: bold;
            color: #28A745;
            text-align: center;
            margin: 20px 0;
        }
        .message {
            font-size: 16px;
            color: #555555;
            margin-bottom: 20px;
        }
        .footer {
            font-size: 14px;
            color: #888888;
            text-align: center;
        }
    </style>
</head>
<body>
    <div class=""container"">
        <h1>Привіт, друже! 👋</h1>
        <p class=""message"">Твій новий пароль до <strong>WordCraft</strong>:</p>
        <div class=""code"">{{new_password}}</div>
        <p class=""message"">Рекомендуємо змінити цей пароль після входу в систему для забезпечення безпеки.</p>
        <p class=""message"">Якщо ти не запитував зміну паролю, просто ігноруй цей лист.</p>
        <p class=""footer"">З найкращими побажаннями,<br>Команда WordCraft 💙</p>
    </div>
</body>
</html>
";
    private const string NewPasswordTemplateSubject = @"Новий пароль в WordCraft 🔑";
    
    private const string NewCompanyTemplateSubject = @"Доступ до застосунку WordCraft згідно Договору надання послуг перекладу жестової мови №{{contractNumber}}";
    private const string NewCompanyTemplate = @"<!DOCTYPE html>
<html lang=""uk"">
<head>
  <meta charset=""UTF-8"">
  <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
  <title>Лист доступу до мобільного додатку WordCraft</title>
  <style>
      body {
        line-height: 1.15;
        margin: 0;
        padding: 0 20px;
      }
      
      .header {
        text-align: center;
        margin: 20px 0;
      }

      .content {
        max-width: 800px;
        margin: auto;
      }

      a {
        color: blue;
        text-decoration: none;
      }

      a:hover {
        text-decoration: underline;
      }

      .image-container {
        text-align: center;
        margin-top: 20px;
      }

      table {
        margin: auto;
        border-collapse: collapse;
        font-size: 10px;
      }

      td {
        text-align: center;
      }
  </style>
</head>
<body>

<div class=""image-container"">
  <table>
    <tr>
      <td><a href=""https://www.surdo.org.ua""><img src=""https://sos-bg-sof-1.exo.io/word-craft-bucket-prod/reserved/image004.png"" alt=""WordCraft Logo""></a></td>
      <td><img src=""https://sos-bg-sof-1.exo.io/word-craft-bucket-prod/reserved/image002.png"" alt=""Telegram-bot QR Code""></td>
      <td><img src=""https://sos-bg-sof-1.exo.io/word-craft-bucket-prod/reserved/image001.png"" alt=""Download App QR Code""></td>
      <td><img src=""https://sos-bg-sof-1.exo.io/word-craft-bucket-prod/reserved/image003.png"" alt=""Наші QR Code""></td>
    </tr>
    <tr>
      <td></td>
      <td><strong><i>Telegram-бот</i></strong></td>
      <td><strong><i>Завантажити додаток</i></strong></td>
      <td><strong><i>Наші контакти</i></strong></td>
    </tr>
  </table>
</div>

<img src=""https://sos-bg-sof-1.exo.io/word-craft-bucket-prod/reserved/image005.png"" width=""100%"">

<div class=""header"">
  <p>ВІТАЄМО З ПОЧАТКОМ НАШОГО ПАРТНЕРСТВА!</p>
</div>

<div class=""content"">
  <p style=""text-indent: 2em;"">Шановний(а) {{userName}}, ми раді повідомити, що згідно з підписаним Договором про надання послуг перекладу жестової мови №{{contractNumber}}, 
    ви отримуєте доступ до нашого мобільного додатку <a href=""https://pglt.me/sCRJBPYNVK"" target=""_blank"">WordCraft</a>.
    Цей додаток створений для максимальної зручності та ефективності у використанні наших послуг.
  </p>

  <p><strong>Що ви отримуєте з нашим додатком?</strong></p>
  <ul>
    <li>Миттєвий доступ до професійних перекладачів жестової мови.</li>
    <li>Зручне замовлення або планування перекладу всього в кілька дотиків.</li>
    <li>Гарантовану конфіденційність завдяки сучасному двосторонньому шифруванню.</li>
    <li>Простий зв’язок із нашими менеджерами для консультацій.</li>
  </ul>

  <p><strong>Як отримати доступ до додатку?</strong></p>
  <ol>
    <li><strong>Завантажте додаток</strong> <a href=""https://pglt.me/sCRJBPYNVK"" target=""_blank"">WordCraft</a>, 
      відкривши <a href=""https://pglt.me/sCRJBPYNVK"" target=""_blank"">посилання</a> <i><u>(або відсканувавши QR-код вище)</i></u>.
    </li>
    <li><strong>Зареєструйтеся у додатку</strong>, використовуючи ваші облікові дані.</li>
    <li><strong>Відскануйте QR-код через додаток </strong><i><u>(який розміщений у вкладенні до даного листа)</i></u>:
      <ul>
        <li>Відкрийте додаток WordCraft.</li>
        <li>Перейдіть у <strong>Налаштування</strong>.</li>
        <li>Оберіть опцію сканування QR-коду та наведіть камеру на ваш унікальний код <i><u>(який розміщений у вкладенні до даного листа)</i></u>.</li>
      </ul>
    </li>
  </ol>
  <p>Після цього ви автоматично приєднаєтеся до вашої організації та отримаєте доступ до всіх можливостей додатку.</p>

  <p style=""text-indent: 2em;""><span style=""color: red;""><strong>Важливо:</strong></span> QR-код є унікальним і створений виключно для вашої організації. 
    Просимо не передавати його стороннім особам, щоб гарантувати конфіденційність і безпеку.
  </p>

  <p style=""text-indent: 2em;""><strong>Рекомендація:</strong><br/>
    <span style=""margin-left: 2em;"">Ми рекомендуємо, щоб усі працівники вашої організації доєдналися до мобільного додатку 
      <a href=""https://pglt.me/sCRJBPYNVK"" target=""_blank"">WordCraft</a> та використовували його функціонал у будь-який час і з будь-якого місця. Це забезпечить 
      ефективну комунікацію, зручний доступ до послуг та підвищить загальну продуктивність вашої команди.
    </span>
  </p>

  <p style=""text-indent: 2em;"">Цим листом ми офіційно надаємо доступ до мобільного додатку WordCraft відповідно до умов нашого договору. 
    Ми впевнені, що додаток зробить ваш досвід співпраці з нами ще зручнішим і продуктивнішим.
  </p>

  <p>Дякуємо, що обрали нас, і сподіваємося на плідну співпрацю!</p>

  <p>Просимо не використовувати електронну скриньку {{email}} для реєстрації в додатку WordCraft, оскільки вона призначена для компанії, а не для окремого користувача. Для авторизації рекомендуємо використовувати особисті електронні скриньки працівників, що забезпечить зручний та індивідуальний доступ.
де {{email}} це електронна скринька яка зазначена при створення компанії.</p>

  <p>З найкращими побажаннями,<br><strong>Команда <a href=""https://www.surdo.org.ua"" target=""_blank"">WordCraft</a></strong> 💙💛</p>

</div>

</body>
</html>
";
    

    public static string GetEmailTemplate(string replaceData, TemplateType templateType)
    {
        switch (templateType)
        {
            case TemplateType.EmailUpdateTemplate : return EmailUpdateTemplate.Replace("{{confirmation_code}}", replaceData); break;
            case TemplateType.ResetPasswordTemplate : return ResetPasswordTemplate.Replace("{{confirmation_code}}", replaceData); break;
            case TemplateType.SignUpTemplate : return SignUpTemplate.Replace("{{confirmation_code}}", replaceData); break;
            case TemplateType.NewPasswordTemplate : return NewPasswordTemplate.Replace("{{new_password}}", replaceData); break;
            default: return null;
        }
    }

    public static string GetNewCompanyTemplate(string userName, string email, string password, string contractNumber)
    {
        var template = NewCompanyTemplate.Replace("{{userName}}", userName);
        template = template.Replace("{{email}}", email);
        template = template.Replace("{{password}}", password);
        template = template.Replace("{{contractNumber}}", contractNumber);
        return template;
    }

    public static string GetOtpTemplateSubject(TemplateType templateType, string? contractNumber = "")
    {
        switch (templateType)
        {
            case TemplateType.EmailUpdateTemplate : return EmailUpdateTemplateSubject; break;
            case TemplateType.ResetPasswordTemplate : return ResetPasswordTemplateSubject; break;
            case TemplateType.SignUpTemplate : return SignUpTemplateSubject; break;
            case TemplateType.NewPasswordTemplate : return NewPasswordTemplateSubject; break;
            case TemplateType.NewCompanyTemplate : return NewCompanyTemplateSubject.Replace("{{contractNumber}}", contractNumber); break;
            default: return null;
        }
    }
}

public enum TemplateType
{
    EmailUpdateTemplate = 1,
    ResetPasswordTemplate = 2,
    SignUpTemplate = 3,
    NewPasswordTemplate = 4,
    NewCompanyTemplate = 5,
}