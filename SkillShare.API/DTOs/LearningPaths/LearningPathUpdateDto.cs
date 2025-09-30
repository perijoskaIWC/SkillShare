using System.ComponentModel.DataAnnotations;

namespace SkillShare.API.DTOs.LearningPaths;

public class LearningPathUpdateDto
{
    [Required]
    [StringLength(100, MinimumLength = 3)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(500)]
    public string Description { get; set; } = string.Empty;

    [Required]
    public List<Guid> SkillIds { get; set; } = new();
}