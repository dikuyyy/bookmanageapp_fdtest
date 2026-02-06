using System.ComponentModel.DataAnnotations;

namespace BookManageApp.Application.DTOs.Auth;

public class RegisterDto
{
    [Required(ErrorMessage = "Name is required")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Name is required")]
    public string LastName { get; set; } = string.Empty;


    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email format")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 and at most 100 characters long")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Confirm Password is required")]
    [Compare("Password", ErrorMessage = "Passwords do not match")]
    public string ConfirmPassword { get; set; } = string.Empty;
}