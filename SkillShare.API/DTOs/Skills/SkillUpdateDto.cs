using System.ComponentModel.DataAnnotations;

namespace SkillShare.API.DTOs.Skills;

public class SkillUpdateDto
{
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }
}
