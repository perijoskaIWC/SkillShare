using System.ComponentModel.DataAnnotations;

namespace SkillShare.API.DTOs.Users;

public class UserUpdateDto
{
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(255)]
    public string Email { get; set; } = string.Empty;

    public List<string>? Skills { get; set; }
}