using SkillShare.API.DTOs.Endorsements;
using SkillShare.API.DTOs.Users;
using SkillShare.API.Models;
using SkillShare.API.Repositories.Interfaces;
using SkillShare.API.Services.Interfaces;

namespace SkillShare.API.Services.Implementations;

public class UserService : IUserService
{
    private readonly IUserRepository _repository;
    private readonly IEndorsementRepository _endorsementRepository;
    private readonly ILogger<UserService> _logger;

    public UserService(
        IUserRepository repository,
        IEndorsementRepository endorsementRepository,
        ILogger<UserService> logger)
    {
        _repository = repository;
        _endorsementRepository = endorsementRepository;
        _logger = logger;
    }

    public async Task<IEnumerable<UserReadDto>> GetAllAsync()
    {
        var users = await _repository.GetAllAsync();
        var userDtos = new List<UserReadDto>();
        
        foreach (var user in users)
        {
            userDtos.Add(await MapToReadDto(user));
        }
        
        return userDtos;
    }

    public async Task<UserReadDto?> GetByIdAsync(Guid id)
    {
        var user = await _repository.GetByIdAsync(id);
        return user == null ? null : await MapToReadDto(user);
    }

    public async Task<UserReadDto> CreateAsync(UserCreateDto dto)
    {
        var user = new User
        {
            Name = dto.Name.Trim(),
            Email = dto.Email.Trim(),
            Skills = dto.Skills?.ToList() ?? new List<string>()
        };
        await _repository.AddAsync(user);
        _logger.LogInformation("User created with Id {UserId}", user.Id);
        return await MapToReadDto(user);
    }

    public async Task<bool> UpdateAsync(Guid id, UserUpdateDto dto)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing == null)
        {
            return false;
        }
        existing.Name = dto.Name.Trim();
        existing.Email = dto.Email.Trim();
        existing.Skills = dto.Skills?.ToList() ?? new List<string>();
        await _repository.UpdateAsync(existing);
        _logger.LogInformation("User updated with Id {UserId}", id);
        return true;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing == null)
        {
            return false;
        }
        await _repository.DeleteAsync(id);
        _logger.LogInformation("User deleted with Id {UserId}", id);
        return true;
    }

    private async Task<UserReadDto> MapToReadDto(User user)
    {
        var endorsements = await _endorsementRepository.GetByUserAsync(user.Id);
        return new UserReadDto
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            Skills = user.Skills,
            ReceivedEndorsements = endorsements.Select(e => new EndorsementReadDto
            {
                Id = e.Id,
                FromUserId = e.FromUserId,
                SkillId = e.SkillId,
                CreatedAtUtc = e.CreatedAtUtc
            }).ToList()
        };
    }
}