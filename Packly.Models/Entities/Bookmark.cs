using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Packly.Models.Entities;

[Table("bookmarks")]
[PrimaryKey(nameof(UserId), nameof(LibraryId))]
public class Bookmark
{
    [Column("personal_notes")]
    [MaxLength(500, ErrorMessage = "Personal notes cannot exceed 500 characters.")]
    public string? PersonalNotes { get; set; }



    [Column("user_id")]
    [ForeignKey(nameof(User))]
    public Guid UserId { get; set; }

    // [DeleteBehavior(DeleteBehavior.Restrict)]
    public User User { get; set; } = null!; // Navigation property for the user who created this bookmark.


    [Column("library_id")]
    [ForeignKey(nameof(Library))]
    public Guid LibraryId { get; set; }

    // [DeleteBehavior(DeleteBehavior.Restrict)]
    public Library Library { get; set; } = null!; // Navigation property for the library associated with this bookmark.
}