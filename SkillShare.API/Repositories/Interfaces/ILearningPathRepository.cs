using SkillShare.API.Models;

namespace SkillShare.API.Repositories.Interfaces;

public interface ILearningPathRepository
{
    Task<LearningPath?> GetByIdAsync(Guid id);
    Task<IEnumerable<LearningPath>> GetAllAsync();
    Task<LearningPath> AddAsync(LearningPath learningPath);
    Task UpdateAsync(LearningPath learningPath);
    Task DeleteAsync(Guid id);
    Task AssignToUserAsync(Guid learningPathId, Guid userId);
    Task<IEnumerable<LearningPath>> GetByUserAsync(Guid userId);
}