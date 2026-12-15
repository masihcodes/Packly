using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Packly.Models.Enum;

namespace Packly.Models.Entities;

[Table("libraries")]
public class Library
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

    [Column("platform")]
    [Required(ErrorMessage = "Platform is required")]
    [EnumDataType(typeof(Platform))]
    public required Platform Platform { get; set; }

    [Column("category")]
    [MaxLength(50, ErrorMessage = "Category must be less than 50 characters")]
    public string? Category { get; set; }

    [Column("description")]
    [Required(ErrorMessage = "Description is required")]
    [MaxLength(500, ErrorMessage = "Description must be less than 500 characters")]
    [MinLength(8, ErrorMessage = "Description must be at least 8 characters")]
    public required string Description { get; set; }

    [Column("install_command")]
    [MaxLength(200, ErrorMessage = "Install Command must be less than 200 characters")]
    public string? InstallCommand { get; set; }

    [Column("doc_url")]
    [MaxLength(500, ErrorMessage = "Doc Url must be less than 500 characters")]
    [Url(ErrorMessage = "Doc Url must be a valid URL")]
    public string? DocUrl { get; set; }

    [Column("image_url")]
    [MaxLength(500, ErrorMessage = "Image Url must be less than 500 characters")]
    [Url(ErrorMessage = "Image Url must be a valid URL")]
    public string? ImageUrl { get; set; }

    [Column("created_at")]
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    [Column("updated_at")]
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

    [Column("deleted_at")]
    public DateTimeOffset? DeletedAt { get; set; }

    [Column("is_deleted")]
    public bool IsDeleted { get; set; } = false;

    [Column("status")]
    [EnumDataType(typeof(Status))]
    public Status Status { get; set; } = Status.Pending;



    [Column("owner_id")]
    [ForeignKey(nameof(Owner))]
    public Guid OwnerId { get; set; }

    // [DeleteBehavior(DeleteBehavior.Restrict)]
    public User Owner { get; set; } = null!; //Navigation property for the user who created this library.


    public ICollection<Bookmark> Bookmarks { get; set; } = []; //Navigation property for bookmarks associated with this library.
}
