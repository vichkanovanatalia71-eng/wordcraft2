using System.Text;

namespace WordCraft.Users.Helpers;

public static class PasswordGenerator
{
    private static Random _random = new();

    public static string GeneratePassword(int minLength = 14, int maxLength = 20)
    {
        const string uppercaseLetters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        const string digits = "0123456789";
        const string symbols = "@!%$";
        const string allChars = "abcdefghijklmnopqrstuvwxyz" + uppercaseLetters + digits + symbols;

        if (minLength < 8 || maxLength > 20 || minLength > maxLength)
        {
            throw new ArgumentException("Password length must be between 8 and 20 characters.");
        }

        var password = new StringBuilder();

        password.Append(uppercaseLetters[_random.Next(uppercaseLetters.Length)]);
        password.Append(digits[_random.Next(digits.Length)]);
        password.Append(symbols[_random.Next(symbols.Length)]);

        var remainingLength = _random.Next(minLength, maxLength + 1) - password.Length;
        for (var i = 0; i < remainingLength; i++)
        {
            password.Append(allChars[_random.Next(allChars.Length)]);
        }
        
        return new string(password.ToString().OrderBy(c => _random.Next()).ToArray());
    }
}