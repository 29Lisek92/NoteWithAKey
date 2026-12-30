using System.Security.Cryptography;
namespace NoteWithAKey.Api.Models;

public class Text
{
    public int Id { get; set; }

    public string TextPassword { get; set; } = GeneratePass(20);

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public string TextContent { get; set; } = string.Empty;

    private static string GeneratePass(int length)
    {
        const string AllowedChars = "0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ!@#$%^&*_-+=";
        return RandomNumberGenerator.GetString(AllowedChars, length);

    }
    
}