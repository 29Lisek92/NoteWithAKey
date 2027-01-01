using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NoteWithAKey.Api.Models;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using NoteWithAKey.Api.Dtos;
using NoteWithAKey.Api.Data;
using NoteWithAKey.Api.Services;

namespace NoteWithAKey.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[EnableRateLimiting("fixed")]
public class TextController(PasswordHasher passwordHasher, AppDbContext db) : ControllerBase
{

    [HttpPost]
    public async Task<ActionResult<CreateTextResponseDto>> Create([FromBody] CreateTextDto dto, CancellationToken cancellationToken)
    {
        string plainPassword = passwordHasher.GeneratePass(20);
        string hashedPassword = passwordHasher.HashPassword(plainPassword)
            ; 
        var newText = new Text
        {
            TextPasswordHash =  hashedPassword,
            TextContent = dto.TextContent ?? string.Empty,
            CreatedAt = DateTime.UtcNow
        };
        
        db.Texts.Add(newText);
        await db.SaveChangesAsync(cancellationToken);
        
        var response = new CreateTextResponseDto(newText.Id, plainPassword, newText.CreatedAt);

        return StatusCode(StatusCodes.Status201Created, response);
    }


    [HttpPost("Read")]

    public async Task<ActionResult<ReadTextResponseDto>> ReadNote([FromBody] ReadTextRequestDto dto,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(dto.Password))
        {
            return BadRequest("Password is required");
        }

        string incomingHash = passwordHasher.HashPassword(dto.Password);
        var text = await db.Texts.FirstOrDefaultAsync(t => t.TextPasswordHash == incomingHash, cancellationToken);

        if (text is null)
        {
            return NotFound("Couldn't find any text for this password");
        }

        if (DateTime.UtcNow - text.CreatedAt > TimeSpan.FromHours(24))
        {
            db.Texts.Remove(text);
            await db.SaveChangesAsync(cancellationToken);
            return NotFound("This note has expired and was deleted.");
        }

        Response.Headers.CacheControl = "no-store";

        return Ok(new ReadTextResponseDto(text.TextContent, text.CreatedAt));
    }

}