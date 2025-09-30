using SkillShare.API.DTOs.Endorsements;

namespace SkillShare.API.Services.Interfaces;

public interface IEndorsementService
{
    Task<EndorsementReadDto> CreateAsync(EndorsementCreateDto dto);
    Task<EndorsementReadDto?> GetAsync(Guid id);
    Task<IEnumerable<EndorsementReadDto>> GetAllAsync();
    Task<IEnumerable<EndorsementReadDto>> GetForUserAsync(Guid userId);
    Task<IEnumerable<EndorsementReadDto>> GetForUserSkillAsync(Guid userId, Guid skillId);
}