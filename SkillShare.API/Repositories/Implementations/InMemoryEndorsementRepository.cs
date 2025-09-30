using SkillShare.API.Models;
using SkillShare.API.Repositories.Interfaces;

namespace SkillShare.API.Repositories.Implementations;

public class InMemoryEndorsementRepository : IEndorsementRepository
{
    private static readonly List<Endorsement> _endorsements = new();
    private static readonly object _lock = new();

    public Task<Endorsement?> GetByIdAsync(Guid id)
    {
        lock (_lock)
        {
            return Task.FromResult(_endorsements.FirstOrDefault(e => e.Id == id));
        }
    }

    public Task<IEnumerable<Endorsement>> GetAllAsync()
    {
        lock (_lock)
        {
            return Task.FromResult(_endorsements.AsEnumerable());
        }
    }

    public Task<Endorsement?> GetByCompositeAsync(Guid fromUserId, Guid toUserId, Guid skillId)
    {
        lock (_lock)
        {
            return Task.FromResult(_endorsements.FirstOrDefault(e => 
                e.FromUserId == fromUserId && 
                e.ToUserId == toUserId && 
                e.SkillId == skillId));
        }
    }

    public Task AddAsync(Endorsement endorsement)
    {
        if (endorsement == null)
            throw new ArgumentNullException(nameof(endorsement));

        lock (_lock)
        {
            endorsement.Id = Guid.NewGuid();
            _endorsements.Add(endorsement);
            return Task.CompletedTask;
        }
    }

    public Task<IEnumerable<Endorsement>> GetByUserAsync(Guid userId)
    {
        lock (_lock)
        {
            return Task.FromResult(_endorsements.Where(e => e.ToUserId == userId));
        }
    }

    public Task<IEnumerable<Endorsement>> GetBySkillForUserAsync(Guid userId, Guid skillId)
    {
        lock (_lock)
        {
            return Task.FromResult(_endorsements.Where(e => 
                e.ToUserId == userId && e.SkillId == skillId));
        }
    }
}