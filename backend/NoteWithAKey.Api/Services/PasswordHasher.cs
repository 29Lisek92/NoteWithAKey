using System.Security.Cryptography;
using System.Text;

namespace NoteWithAKey.Api.Services;

public class PasswordHasher(IConfiguration configuration)
{
    private const string AllowedChars = "0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ!@$^*_-+=";

    private readonly string _pepper = configuration["Security:Pepper"] ?? throw new InvalidOperationException("Security:Pepper is not configured.");

    public string GeneratePass(int length = 20)
    {
        return RandomNumberGenerator.GetString(AllowedChars, length);
    }


    public string HashPassword(string password)
    {
        
        byte[] keyBytes = Encoding.UTF8.GetBytes(_pepper);
        byte[] passwordBytes = Encoding.UTF8.GetBytes(password);

        byte[] hashBytes = HMACSHA256.HashData(keyBytes, passwordBytes);
        return Convert.ToHexString(hashBytes);
    }
}