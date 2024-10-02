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
    
    private const string NewCompanyTemplateSubject = @"Договір про надання послуг перекладу жестової мови підписано.";
    private const string NewCompanyTemplate = @"<!DOCTYPE html>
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
        .highlight {
            font-weight: bold;
            color: #28A745;
        }
        .message {
            font-size: 16px;
            color: #555555;
            margin-bottom: 20px;
        }
        .code {
            font-size: 24px;
            font-weight: bold;
            color: #FF5733;
            text-align: center;
            margin: 20px 0;
        }
        .footer {
            font-size: 14px;
            color: #888888;
            text-align: center;
        }
        .contact-info {
            font-size: 14px;
            color: #555555;
            margin-top: 20px;
            text-align: center;
        }
    </style>
</head>
<body>
    <div class=""container"">
        <h1>ВІТАЄМО З ПОЧАТКОМ ПАРТНЕРСТВА!</h1>
        <p class=""message"">Шановний(а) <strong>{{userName}}</strong>, раді повідомити про успішне підписання Договору про надання послуг перекладу жестової мови. Тепер ми готові забезпечити вас якісними послугами через наш мобільний додаток.</p>
        <p class=""message"">Ви маєте можливість отримувати послуги перекладу жестової мови ще зручніше та ефективніше. Для цього вам необхідно завантажити наш мобільний додаток, який надає такі можливості:</p>
        <ul class=""message"">
            <li>Миттєва та ефективна комунікація з нашими досвідченими перекладачами жестової мови;</li>
            <li>Замовлення або планування перекладу одним дотиком – швидко та без зайвих турбот;</li>
            <li>Гарантована конфіденційність всіх дзвінків завдяки захисту двостороннім шифруванням останнього покоління;</li>
            <li>Внутрішня відеомережа для комунікації між колегами всередині організацій, що забезпечує надійний і безпечний зв'язок;</li>
            <li>Зручний доступ до наших менеджерів для зв'язку та консультацій.</li>
        </ul>
        <p class=""message"">Акаунт, зареєстрований на дану електронну адресу <strong>{{email}}</strong>, призначений для керівника закладу, якому надано статус керівника компанії. Ви маєте можливість переглядати підключених працівників та видаляти звільнених співробітників.</p>
        
        <h2 class=""highlight"">Ваш пароль:</h2>
        <div class=""code"">{{password}}</div>

        <p class=""message"">Зверніть увагу: QR-код, який ви отримали, є унікальним та призначений виключно для вашої організації. Якщо ви скануєте QR-код, але на вашому мобільному пристрої ще не встановлено наш додаток, ви автоматично перейдете на сторінку для його завантаження. Після встановлення додатку вам потрібно буде ще раз сканувати QR-код, щоб приєднатися до вашої організації. Якщо додаток вже встановлено, сканування коду відразу доєднає вас до вашої організації та надасть доступ до всіх можливостей додатку.</p>
        
        <p class=""message"">Просимо забезпечити обов'язкове приєднання всіх працівників вашої організації до додатку через даний QR-код. Це гарантує, що всі співробітники матимуть доступ до наших послуг. Просимо не допускати розповсюдження даного коду третім особам, щоб зберегти конфіденційність і безпеку вашої організації.</p>
        
        <p class=""message"">Для завантаження додатку або приєднання до вашої організації, будь ласка, відскануйте доданий QR-код.</p>

        <p class=""message"">Сподіваємося на плідну співпрацю та готові забезпечити високий рівень сервісу.</p>

        <p class=""footer"">З повагою, команда WordCraft!</p>

        <div class=""contact-info"">
            <p>У разі додаткових питань, звертайтеся:</p>
            <p>Електронна скринька: <strong>surdo.translater@gmail.com</strong><br>Телефон: <strong>+380 (50) 540 54 11</strong></p>
        </div>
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

    public static string GetNewCompanyTemplate(string userName, string email, string password)
    {
        var template = NewCompanyTemplate.Replace("{{userName}}", userName);
        template = template.Replace("{{email}}", email);
        template = template.Replace("{{password}}", password);
        
        return template;
    }

    public static string GetOtpTemplateSubject(TemplateType templateType)
    {
        switch (templateType)
        {
            case TemplateType.EmailUpdateTemplate : return EmailUpdateTemplateSubject; break;
            case TemplateType.ResetPasswordTemplate : return ResetPasswordTemplateSubject; break;
            case TemplateType.SignUpTemplate : return SignUpTemplateSubject; break;
            case TemplateType.NewPasswordTemplate : return NewPasswordTemplateSubject; break;
            case TemplateType.NewCompanyTemplate : return NewCompanyTemplateSubject; break;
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