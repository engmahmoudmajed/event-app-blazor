// Models/User.cs - User model for session management
using System.ComponentModel.DataAnnotations;

namespace blazor_app.Models;

public class User
{
    [Required(ErrorMessage = "Name is required")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email format")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Company is required")]
    [StringLength(100, ErrorMessage = "Company name cannot exceed 100 characters")]
    public string Company { get; set; } = string.Empty;

    public DateTime LoginTime { get; set; } = DateTime.Now;
    public List<int> RegisteredEventIds { get; set; } = new();
}
