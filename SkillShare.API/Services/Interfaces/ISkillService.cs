using SkillShare.API.DTOs.Skills;

namespace SkillShare.API.Services.Interfaces;

public interface ISkillService
{
    Task<IEnumerable<SkillReadDto>> GetAllAsync();
    Task<SkillReadDto?> GetByIdAsync(Guid id);
    Task<SkillReadDto> CreateAsync(SkillCreateDto dto);
    Task<bool> UpdateAsync(Guid id, SkillUpdateDto dto);
    Task<bool> DeleteAsync(Guid id);
}
