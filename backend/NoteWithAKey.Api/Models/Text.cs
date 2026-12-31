using System.Security.Cryptography;
using System.Text;


namespace NoteWithAKey.Api.Models;

public class Text
{
    public int Id { get; set; }

    public string TextPasswordHash { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public string TextContent { get; set; } = string.Empty;
}