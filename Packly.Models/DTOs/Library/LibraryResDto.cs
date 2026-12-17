using Packly.Models.Enum;

namespace Packly.Models.DTOs.Library;

public record LibraryResDto
{
    public required Guid Id { get; set; }
    public required string Name { get; set; }
    public required Platform Platform { get; set; }
    public string? Category { get; set; }
    public required string Description { get; set; }
    public string? InstallCommand { get; set; }
    public string? DocUrl { get; set; }
    public string? ImageUrl { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public Status Status { get; set; }
    public Guid OwnerId { get; set; }
    public required string OwnerName { get; set; }

    public DateTimeOffset? DeletedAt { get; set; }
    public bool? IsDeleted { get; set; }
}
