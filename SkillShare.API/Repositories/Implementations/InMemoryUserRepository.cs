using SkillShare.API.Models;
using SkillShare.API.Repositories.Interfaces;

namespace SkillShare.API.Repositories.Implementations;

public class InMemoryUserRepository : IUserRepository
{
    private readonly List<User> _users = new();
    private readonly object _lock = new();

    public Task<IEnumerable<User>> GetAllAsync()
    {
        lock (_lock)
        {
            return Task.FromResult(_users.AsEnumerable());
        }
    }

    public Task<User?> GetByIdAsync(Guid id)
    {
        lock (_lock)
        {
            return Task.FromResult(_users.FirstOrDefault(u => u.Id == id));
        }
    }

    public Task AddAsync(User user)
    {
        lock (_lock)
        {
            _users.Add(user);
            return Task.CompletedTask;
        }
    }

    public Task UpdateAsync(User user)
    {
        lock (_lock)
        {
            var index = _users.FindIndex(u => u.Id == user.Id);
            if (index >= 0)
            {
                _users[index] = user;
            }
            return Task.CompletedTask;
        }
    }

    public Task DeleteAsync(Guid id)
    {
        lock (_lock)
        {
            var user = _users.FirstOrDefault(u => u.Id == id);
            if (user != null)
            {
                _users.Remove(user);
            }
            return Task.CompletedTask;
        }
    }
}