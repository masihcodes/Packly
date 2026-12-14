namespace Packly.Models.DTOs.User;

public record AuthResDto
{
    public required string AccessToken { get; set; } = string.Empty;
    public required int ExpiresIn { get; set; }
    public required DateTime ExpiresAt { get; set; }
}
