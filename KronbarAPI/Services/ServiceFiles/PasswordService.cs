using System.Security.Cryptography;
using System.Text;

namespace KronbarAPI.Services;

public class HashingService : IHashingService
{
    public string GenerateSalt()
    {
        using (var rng = new RNGCryptoServiceProvider())
        {
            var saltBytes = new byte[64];
            rng.GetNonZeroBytes(saltBytes);
            return Convert.ToBase64String(saltBytes);
        }
    }

    public string HashPassword(string password, string salt)
    {
        using (var sha256 = SHA256.Create())
        {
            var saltedPassword = $"{salt}{password}";
            var saltedPasswordBytes = Encoding.UTF8.GetBytes(saltedPassword);
            var hashBytes = sha256.ComputeHash(saltedPasswordBytes);
            return BitConverter.ToString(hashBytes).Replace("-", "").ToLowerInvariant();
        }
    }
    
    public bool VerifyPassword(string hash, string salt, string password)
    {
        var hashedPassword = HashPassword(password, salt);
        return hashedPassword == hash;
    }
}