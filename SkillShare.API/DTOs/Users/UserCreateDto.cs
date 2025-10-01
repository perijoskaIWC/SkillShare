using System.ComponentModel.DataAnnotations;

namespace SkillShare.API.DTOs.Users;

/// <summary>
/// Data transfer object for creating a new user.
/// </summary>
public class UserCreateDto
{
    /// <summary>
    /// The full name of the user. Must not exceed 100 characters.
    /// </summary>
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// The email address of the user. Must be a valid email format and not exceed 255 characters.
    /// </summary>
    [Required]
    [EmailAddress]
    [StringLength(255)]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Optional list of initial skills for the user.
    /// </summary>
    public List<string>? Skills { get; set; }
}