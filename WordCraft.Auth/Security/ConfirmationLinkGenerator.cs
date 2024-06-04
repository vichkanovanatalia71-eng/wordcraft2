using System.Security.Cryptography;

namespace WordCraft.Auth.Security;

public class ConfirmationLinkGenerator
{
    // Confirmation link token default length
    private const int DefaultLength = 50;
    
    public static string GenerateToken(int length = DefaultLength)
    {
        var tokenBytes = new byte[length];
        RandomNumberGenerator.Fill(tokenBytes);
        return Convert.ToBase64String(tokenBytes);
    }
}