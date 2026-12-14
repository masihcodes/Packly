namespace Packly.Models.DTOs;

public record ErrResDto
{
    public required string Message { get; set; }
    public DateTimeOffset Timestamp { get; set; } = DateTimeOffset.UtcNow;
}
