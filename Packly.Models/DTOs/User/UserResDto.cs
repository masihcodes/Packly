using Packly.Models.Enum;

namespace Packly.Models.DTOs.User;

public record UserResDto
{
    public required Guid Id { get; set; }
    public required string Name { get; set; }
    public required string Email { get; set; }
    public required Role Role { get; set; }
    public int? OwnedLibrariesCount { get; set; }
}
