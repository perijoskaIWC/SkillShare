using System;
using System.Collections.Generic;

namespace SkillShare.API.Models;

public class LearningPath
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<Guid> SkillIds { get; set; } = new();
    public List<Guid> AssignedUserIds { get; set; } = new();
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}