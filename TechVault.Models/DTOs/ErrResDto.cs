namespace TechVault.Models.DTOs;

public record class ErrResDto
{
    public required string Message { get; set; }
    public DateTimeOffset Timestamp { get; set; } = DateTimeOffset.UtcNow;
}
