using System.ComponentModel.DataAnnotations;

namespace Packly.Models.DTOs.User;

public record LoginDto
{
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Email is not valid")]
    [MaxLength(100, ErrorMessage = "Email must be less than 100 characters")]
    [MinLength(8, ErrorMessage = "Password must be at least 8 characters")]
    public required string Email { get; set; }

    [Required(ErrorMessage = "Password is required")]
    [MaxLength(100, ErrorMessage = "Password must be less than 100 characters")]
    [MinLength(8, ErrorMessage = "Password must be at least 8 characters")]
    public required string Password { get; set; }
}
