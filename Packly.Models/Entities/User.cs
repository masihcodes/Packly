using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Packly.Models.Enum;

namespace Packly.Models.Entities;


[Table("users")]
[Index(nameof(Email), IsUnique = true)]
public class User
{
    [Key]
    [Column("id")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid Id { get; set; }

    [Column("name")]
    [Required(ErrorMessage = "Name is required")]
    [MaxLength(50, ErrorMessage = "Name must be less than 50 characters")]
    [MinLength(3, ErrorMessage = "Name must be at least 3 characters")]
    public required string Name { get; set; }

    [Column("email")]
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Email is not valid")]
    [MaxLength(100, ErrorMessage = "Email must be less than 100 characters")]
    [MinLength(8, ErrorMessage = "Password must be at least 8 characters")]
    public required string Email { get; set; }

    [Column("password")]
    [Required(ErrorMessage = "Password is required")]
    [MaxLength(100, ErrorMessage = "Password must be less than 100 characters")]
    [MinLength(8, ErrorMessage = "Password must be at least 8 characters")]
    public required string Password { get; set; }

    [Column("role")]
    [EnumDataType(typeof(Role), ErrorMessage = "Role is not valid")]
    public Role Role { get; set; } = Role.User;

    [Column("created_at")]
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    [Column("updated_at")]
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

    [Column("is_deleted")]
    public bool IsDeleted { get; set; } = false;

    // Navigation properties
    public ICollection<Library> OwnedLibraries { get; set; } = [];
    public ICollection<Bookmark> Bookmarks { get; set; } = [];

}
