using System.ComponentModel.DataAnnotations;

namespace NoteWithAKey.Api.Dtos;

public record CreateTextDto( [MaxLength(5000, ErrorMessage = "The note can have a maximum of 5000 characters")] string TextContent);