using System.ComponentModel.DataAnnotations;

namespace NoteWithAKey.Api.Dtos;

    public record CreateTextDto([MaxLength(5000)] string? TextContent);

    public record CreateTextResponseDto(int Id, string TextPassword, DateTime CreatedAt);

    public record ReadTextRequestDto(string? Password);

    public record ReadTextResponseDto(string TextContent, DateTime CreatedAt);
