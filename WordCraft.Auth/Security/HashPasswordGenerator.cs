using System.Security.Cryptography;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using WordCraft.Constants;

namespace WordCraft.Auth.Security;

public static class HashPasswordGenerator
{
    /// <summary>
    /// Function generates hash from password and returns it as String. To verify use VerifyHash function.
    /// </summary>
    public static string GenerateHash(string rawString)
    {
        var salt = new byte[PasswordHashSettings.SaltSize];
        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(salt);
        }

        var subKey = KeyDerivation.Pbkdf2(
            password: rawString,
            salt: salt,
            prf: PasswordHashSettings.Prf,
            iterationCount: PasswordHashSettings.IterCount,
            numBytesRequested: PasswordHashSettings.NumBytesRequested
        );
        
        var outputBytes = new byte[1 + PasswordHashSettings.SaltSize + PasswordHashSettings.NumBytesRequested];
        outputBytes[0] = 0x00;
        Buffer.BlockCopy(salt, 0, outputBytes, 1, PasswordHashSettings.SaltSize);
        Buffer.BlockCopy(subKey, 0, outputBytes, 1 + PasswordHashSettings.SaltSize, PasswordHashSettings.NumBytesRequested);

        return Convert.ToBase64String(outputBytes);
    }

    /// <summary>
    /// Function check if password hash equal to password. Returns bool.
    /// </summary>
    public static bool VerifyHash(string hashedPasswordString, string password)
    {
        var hashedPassword = Convert.FromBase64String(hashedPasswordString);

        if (hashedPassword.Length != 1 + PasswordHashSettings.SaltSize + PasswordHashSettings.NumBytesRequested)
        {
            return false;
        }

        var salt = new byte[PasswordHashSettings.SaltSize];
        Buffer.BlockCopy(hashedPassword, 1, salt, 0, salt.Length);

        var expectedSubKey = new byte[PasswordHashSettings.NumBytesRequested];
        Buffer.BlockCopy(hashedPassword, 1 + salt.Length, expectedSubKey, 0, expectedSubKey.Length);

        var actualSubKey = KeyDerivation.Pbkdf2(password, salt, PasswordHashSettings.Prf, PasswordHashSettings.IterCount, PasswordHashSettings.NumBytesRequested);
        
        return CryptographicOperations.FixedTimeEquals(actualSubKey, expectedSubKey);
    }
}