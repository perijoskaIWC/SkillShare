using SkillShare.API.Models;
using SkillShare.API.Repositories.Interfaces;

namespace SkillShare.API.Repositories.Implementations;

public class InMemorySkillRepository : ISkillRepository
{
    private readonly List<Skill> _skills = new();
    private readonly object _lock = new();

    public Task<IEnumerable<Skill>> GetAllAsync()
    {
        lock (_lock)
        {
            return Task.FromResult(_skills.AsEnumerable());
        }
    }

    public Task<Skill?> GetByIdAsync(Guid id)
    {
        lock (_lock)
        {
            return Task.FromResult(_skills.FirstOrDefault(s => s.Id == id));
        }
    }

    public Task AddAsync(Skill skill)
    {
        lock (_lock)
        {
            _skills.Add(skill);
            return Task.CompletedTask;
        }
    }

    public Task UpdateAsync(Skill skill)
    {
        lock (_lock)
        {
            var index = _skills.FindIndex(s => s.Id == skill.Id);
            if (index >= 0)
            {
                _skills[index] = skill;
            }
            return Task.CompletedTask;
        }
    }

    public Task DeleteAsync(Guid id)
    {
        lock (_lock)
        {
            var existing = _skills.FirstOrDefault(s => s.Id == id);
            if (existing != null)
            {
                _skills.Remove(existing);
            }
            return Task.CompletedTask;
        }
    }
}
