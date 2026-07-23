using System.Security.Cryptography;

namespace StoreProERP.Shared.Utilities;

public static class PasswordHasher
{
    public static string HashPassword(string password)
    {
        return Convert.ToBase64String(
            Rfc2898DeriveBytes.Pbkdf2(
                password,
                RandomNumberGenerator.GetBytes(16),
                100000,
                HashAlgorithmName.SHA256,
                32));
    }
}