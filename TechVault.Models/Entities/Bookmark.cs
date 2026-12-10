using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TechVault.Models.Entities;

[Table("bookmarks")]
[PrimaryKey(nameof(UserId), nameof(LibraryId))]
public record Bookmark
{
    [Column("user_id")]
    [ForeignKey(nameof(UserId))]
    public Guid UserId { get; set; }

    public User User { get; set; } = null!;

    [Column("library_id")]
    [ForeignKey(nameof(LibraryId))]
    public Guid LibraryId { get; set; }

    public Library Library { get; set; } = null!;


    [Column("personal_notes")]
    [MaxLength(500, ErrorMessage = "Personal notes cannot exceed 500 characters.")]
    public string PersonalNotes { get; set; } = string.Empty;
}