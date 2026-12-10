using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TechVault.Models.Enum;

namespace TechVault.Models.Entities;

[Table("libraries")]
public record Library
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

    [Column("category")]
    [Required(ErrorMessage = "Category is required")]
    [MaxLength(50, ErrorMessage = "Category must be less than 50 characters")]
    [MinLength(3, ErrorMessage = "Category must be at least 3 characters")]
    public string Category { get; set; } = string.Empty;

    [Column("description")]
    [Required(ErrorMessage = "Description is required")]
    [MaxLength(500, ErrorMessage = "Description must be less than 500 characters")]
    [MinLength(3, ErrorMessage = "Description must be at least 3 characters")]
    public string Description { get; set; } = string.Empty;

    [Column("install_command")]
    [Required(ErrorMessage = "Install Command is required")]
    [MaxLength(200, ErrorMessage = "Install Command must be less than 200 characters")]
    [MinLength(3, ErrorMessage = "Install Command must be at least 3 characters")]
    public string InstallCommand { get; set; } = string.Empty;

    [Column("doc_url")]
    [Required(ErrorMessage = "Doc Url is required")]
    [MaxLength(500, ErrorMessage = "Doc Url must be less than 500 characters")]
    [MinLength(3, ErrorMessage = "Doc Url must be at least 3 characters")]
    [Url(ErrorMessage = "Doc Url must be a valid URL")]
    public string DocUrl { get; set; } = string.Empty;

    [Column("image_url")]
    [Required(ErrorMessage = "Image Url is required")]
    [MaxLength(500, ErrorMessage = "Image Url must be less than 500 characters")]
    [MinLength(3, ErrorMessage = "Image Url must be at least 3 characters")]
    [Url(ErrorMessage = "Image Url must be a valid URL")]
    public string ImageUrl { get; set; } = string.Empty;

    [Column("created_at")]
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    [Column("updated_at")]
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

    [Column("deleted_at")]
    public DateTimeOffset? DeletedAt { get; set; }

    [Column("is_deleted")]
    public bool IsDeleted { get; set; } = false;

    [Column("creator_id")]
    [ForeignKey(nameof(CreatedBy))]
    public Guid CreatorId { get; set; }

    public User CreatedBy { get; set; } = null!; //Navigation property for the user who created this library.

    [Column("status")]
    [EnumDataType(typeof(Status))]
    public Status Status { get; set; } = Status.Pending;


    public ICollection<Bookmark> Bookmarks { get; set; } = []; //Navigation property for bookmarks associated with this library.
}
