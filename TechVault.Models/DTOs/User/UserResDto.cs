using TechVault.Models.Enum;

namespace TechVault.Models.DTOs.User;

public record UserResDto
{
    public required Guid Id { get; set; }
    public required string Name { get; set; }
    public required string Email { get; set; }
    public required Role UserRole { get; set; }
    public int? SelfCreatedLibrariesCount { get; set; }
}
