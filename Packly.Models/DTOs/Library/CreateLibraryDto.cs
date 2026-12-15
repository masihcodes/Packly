using System.ComponentModel.DataAnnotations;
using Packly.Models.Enum;

namespace Packly.Models.DTOs.Library;

public record CreateLibraryDto
{
    [Required(ErrorMessage = "Name is required")]
    [MaxLength(50, ErrorMessage = "Name must be less than 50 characters")]
    [MinLength(3, ErrorMessage = "Name must be at least 3 characters")]
    public required string Name { get; set; }

    [Required(ErrorMessage = "Platform is required")]
    [EnumDataType(typeof(Platform))]
    public required Platform Platform { get; set; }

    [MaxLength(50, ErrorMessage = "Category must be less than 50 characters")]
    public string? Category { get; set; }

    [Required(ErrorMessage = "Description is required")]
    [MaxLength(500, ErrorMessage = "Description must be less than 500 characters")]
    [MinLength(8, ErrorMessage = "Description must be at least 8 characters")]
    public required string Description { get; set; }

    [MaxLength(200, ErrorMessage = "Install Command must be less than 200 characters")]
    public string? InstallCommand { get; set; }

    [MaxLength(500, ErrorMessage = "Doc Url must be less than 500 characters")]
    [Url(ErrorMessage = "Doc Url must be a valid URL")]
    public string? DocUrl { get; set; }

    [MaxLength(500, ErrorMessage = "Image Url must be less than 500 characters")]
    [Url(ErrorMessage = "Image Url must be a valid URL")]
    public string? ImageUrl { get; set; }
}
