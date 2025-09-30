using SkillShare.API.Models;

namespace SkillShare.API.Repositories.Interfaces;

public interface IEndorsementRepository
{
    Task<Endorsement?> GetByIdAsync(Guid id);
    Task<IEnumerable<Endorsement>> GetAllAsync();
    Task<Endorsement?> GetByCompositeAsync(Guid fromUserId, Guid toUserId, Guid skillId);
    Task AddAsync(Endorsement endorsement);
    Task<IEnumerable<Endorsement>> GetByUserAsync(Guid userId);
    Task<IEnumerable<Endorsement>> GetBySkillForUserAsync(Guid userId, Guid skillId);
}