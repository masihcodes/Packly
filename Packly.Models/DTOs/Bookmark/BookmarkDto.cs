using System.ComponentModel.DataAnnotations;

namespace Packly.Models.DTOs.Bookmark;

public record BookmarkDto
{
    public required Guid LibraryId { get; set; }

    [MaxLength(500, ErrorMessage = "Personal notes cannot exceed 500 characters.")]
    public string? Note { get; set; }
}
