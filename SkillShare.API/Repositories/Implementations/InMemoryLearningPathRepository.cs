using SkillShare.API.Models;
using SkillShare.API.Repositories.Interfaces;

namespace SkillShare.API.Repositories.Implementations;

public class InMemoryLearningPathRepository : ILearningPathRepository
{
    private static readonly List<LearningPath> _learningPaths = new();
    private static readonly object _lock = new();

    public Task<LearningPath?> GetByIdAsync(Guid id)
    {
        lock (_lock)
        {
            return Task.FromResult(_learningPaths.FirstOrDefault(lp => lp.Id == id));
        }
    }

    public Task<IEnumerable<LearningPath>> GetAllAsync()
    {
        lock (_lock)
        {
            return Task.FromResult(_learningPaths.AsEnumerable());
        }
    }

    public Task<LearningPath> AddAsync(LearningPath learningPath)
    {
        if (learningPath == null)
            throw new ArgumentNullException(nameof(learningPath));

        lock (_lock)
        {
            learningPath.Id = Guid.NewGuid();
            learningPath.CreatedAt = DateTime.UtcNow;
            _learningPaths.Add(learningPath);
            return Task.FromResult(learningPath);
        }
    }

    public Task UpdateAsync(LearningPath learningPath)
    {
        if (learningPath == null)
            throw new ArgumentNullException(nameof(learningPath));

        lock (_lock)
        {
            var index = _learningPaths.FindIndex(lp => lp.Id == learningPath.Id);
            if (index == -1)
                throw new KeyNotFoundException($"Learning path with ID {learningPath.Id} not found");

            learningPath.UpdatedAt = DateTime.UtcNow;
            _learningPaths[index] = learningPath;
            return Task.CompletedTask;
        }
    }

    public Task DeleteAsync(Guid id)
    {
        lock (_lock)
        {
            var index = _learningPaths.FindIndex(lp => lp.Id == id);
            if (index == -1)
                throw new KeyNotFoundException($"Learning path with ID {id} not found");

            _learningPaths.RemoveAt(index);
            return Task.CompletedTask;
        }
    }

    public Task AssignToUserAsync(Guid learningPathId, Guid userId)
    {
        lock (_lock)
        {
            var learningPath = _learningPaths.FirstOrDefault(lp => lp.Id == learningPathId)
                ?? throw new KeyNotFoundException($"Learning path with ID {learningPathId} not found");

            if (!learningPath.AssignedUserIds.Contains(userId))
            {
                learningPath.AssignedUserIds.Add(userId);
                learningPath.UpdatedAt = DateTime.UtcNow;
            }

            return Task.CompletedTask;
        }
    }

    public Task<IEnumerable<LearningPath>> GetByUserAsync(Guid userId)
    {
        lock (_lock)
        {
            return Task.FromResult(_learningPaths.Where(lp => lp.AssignedUserIds.Contains(userId)));
        }
    }
}