using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NoteWithAKey.Api.Models;
using Microsoft.AspNetCore.RateLimiting;
using NoteWithAKey.Api.Dtos;
using NoteWithAKey.Api.Services;

namespace NoteWithAKey.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[EnableRateLimiting("fixed")]
public class TextController(PasswordHasher passwordHasher) : ControllerBase
{
    private static readonly List<Text> _texts = [];
    private static int _nextId = 1;

    [HttpPost]
    public ActionResult<CreateTextResponseDto> Create([FromBody] CreateTextDto dto)
    {
        string plainPassword = passwordHasher.GeneratePass(20);
        string hashedPassword = passwordHasher.HashPassword(plainPassword)
            ; 
        var newText = new Text
        {
            Id = _nextId++,
            TextPasswordHash =  hashedPassword,
            TextContent = dto.TextContent ?? string.Empty
        };

        _texts.Add(newText);
        
        var response = new CreateTextResponseDto(newText.Id, plainPassword, newText.CreatedAt);

        return StatusCode(StatusCodes.Status201Created, response);
    }


    [HttpPost("Read")]
    
    public ActionResult<ReadTextResponseDto> ReadNote([FromBody] ReadTextRequestDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Password))
        {
            return BadRequest("Password is required");
        }
        string incomingHash = passwordHasher.HashPassword(dto.Password);
        var text = _texts.FirstOrDefault(t => t.TextPasswordHash == incomingHash);
        
        if (text is null)
        {
            return NotFound("Couldn't find any text for this password");
        }

        if (DateTime.UtcNow - text.CreatedAt > TimeSpan.FromHours(24))
        {
            _texts.Remove(text);
            return NotFound("This note has expired and was deleted.");
        }
        
        Response.Headers.CacheControl = "no-store";
        
        return Ok(new ReadTextResponseDto(text.TextContent, text.CreatedAt));
    }

    public static void RemoveExpiredNotes(TimeSpan maxAge)
    {
        var cutoff = DateTime.UtcNow - maxAge;
        _texts.RemoveAll(t => t.CreatedAt < cutoff);
    }
        
}