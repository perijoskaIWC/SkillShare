using SkillShare.API.DTOs.LearningPaths;

namespace SkillShare.API.Services.Interfaces;

public interface ILearningPathService
{
    Task<LearningPathReadDto> CreateAsync(LearningPathCreateDto dto);
    Task<LearningPathReadDto?> GetAsync(Guid id);
    Task<IEnumerable<LearningPathReadDto>> GetAllAsync();
    Task UpdateAsync(Guid id, LearningPathUpdateDto dto);
    Task DeleteAsync(Guid id);
    Task AssignToUserAsync(Guid learningPathId, Guid userId);
    Task<IEnumerable<LearningPathReadDto>> GetForUserAsync(Guid userId);
}