using Microsoft.AspNetCore.Mvc;
using NoteWithAKey.Api.Dtos;
using NoteWithAKey.Api.Models;
using Microsoft.AspNetCore.RateLimiting; 

namespace NoteWithAKey.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[EnableRateLimiting("fixed")]
public class TextController : ControllerBase
{
    private static readonly List<Text> _texts = [];
    private static int _nextId = 1;

    public record CreateTextDto(string? TextContent);

    [HttpPost]
    public ActionResult<Text> Create([FromBody] CreateTextDto dto)
    {
        var newText = new Text
        {
            Id = _nextId++,
            TextContent = dto.TextContent ?? string.Empty
        };

        _texts.Add(newText);

        return CreatedAtAction(nameof(GetByPassword), new { password = newText.TextPassword }, newText);
    }


    [HttpGet("{password}")]
    
    public ActionResult<Text> GetByPassword(string password)
    {
        var text = _texts.FirstOrDefault(t => t.TextPassword == password);
        
        if (text is null)
        {
            return NotFound("Couldn't find any text for this password");
        }

        if (DateTime.UtcNow - text.CreatedAt > TimeSpan.FromHours(24))
        {
            _texts.Remove(text);
            return NotFound("This note has expired and was deleted.");
        }
        return Ok(text);
    }

    public static void RemoveExpiredNotes(TimeSpan maxAge)
    {
        var cutoff = DateTime.UtcNow - maxAge;
        _texts.RemoveAll(t => t.CreatedAt < cutoff);
    }
        
}