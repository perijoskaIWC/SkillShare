using SkillShare.API.DTOs.Skills;

namespace SkillShare.API.DTOs.LearningPaths;

public class LearningPathReadDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<SkillReadDto> Skills { get; set; } = new();
    public List<Guid> AssignedUserIds { get; set; } = new();
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}