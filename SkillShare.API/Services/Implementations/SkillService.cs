using SkillShare.API.DTOs.Skills;
using SkillShare.API.Models;
using SkillShare.API.Repositories.Interfaces;
using SkillShare.API.Services.Interfaces;

namespace SkillShare.API.Services.Implementations;

public class SkillService : ISkillService
{
    private readonly ISkillRepository _repository;
    private readonly ILogger<SkillService> _logger;

    public SkillService(ISkillRepository repository, ILogger<SkillService> logger)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<IEnumerable<SkillReadDto>> GetAllAsync()
    {
        var skills = await _repository.GetAllAsync();
        return skills.Select(MapToReadDto);
    }

    public async Task<SkillReadDto?> GetByIdAsync(Guid id)
    {
        var skill = await _repository.GetByIdAsync(id);
        return skill == null ? null : MapToReadDto(skill);
    }

    public async Task<SkillReadDto> CreateAsync(SkillCreateDto dto)
    {
        var skill = new Skill
        {
            Name = dto.Name.Trim(),
            Description = dto.Description?.Trim()
        };
        await _repository.AddAsync(skill);
        _logger.LogInformation("Skill created with Id {SkillId}", skill.Id);
        return MapToReadDto(skill);
    }

    public async Task<bool> UpdateAsync(Guid id, SkillUpdateDto dto)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing == null)
        {
            return false;
        }
        existing.Name = dto.Name.Trim();
        existing.Description = dto.Description?.Trim();
        await _repository.UpdateAsync(existing);
        _logger.LogInformation("Skill updated with Id {SkillId}", id);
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
        _logger.LogInformation("Skill deleted with Id {SkillId}", id);
        return true;
    }

    private static SkillReadDto MapToReadDto(Skill skill) => new()
    {
        Id = skill.Id,
        Name = skill.Name,
        Description = skill.Description
    };
}
