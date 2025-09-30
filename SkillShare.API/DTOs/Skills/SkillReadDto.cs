namespace SkillShare.API.DTOs.Skills;

public class SkillReadDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}
