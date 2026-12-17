using Packly.Models.DTOs.Library;
using Packly.Models.Enum;

namespace Packly.Models.DTOs.Bookmark;

// public record BookmarkResDto
// {
//     public Guid UserId { get; set; }
//     public Guid OwnerId { get; set; }
//     public Guid LibraryId { get; set; }

//     public required string LibraryName { get; set; }
//     public required Platform Platform { get; set; }
//     public string? Category { get; set; }
//     public required string Description { get; set; }
//     public string? InstallCommand { get; set; }
//     public string? DocUrl { get; set; }
//     public string? ImageUrl { get; set; }
//     public DateTimeOffset CreatedAt { get; set; }
//     public DateTimeOffset UpdatedAt { get; set; }
//     public Status Status { get; set; }
//     public required string OwnerName { get; set; }

//     public string? Note { get; set; }
// }


public record BookmarkResDto
{
    public Guid UserId { get; set; }
    public Guid LibraryId { get; set; }
    public string? Note { get; set; }
    public LibraryResDto? Library { get; set; }
}