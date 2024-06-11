using Microsoft.AspNetCore.Cryptography.KeyDerivation;

namespace WordCraft.Constants;

public static class PasswordHashSettings
{
    public const int SaltSize = 128 / 8;
    public const int NumBytesRequested = 256 / 8;
    public const int IterCount = 1000;
    public const KeyDerivationPrf Prf = KeyDerivationPrf.HMACSHA1;
}
