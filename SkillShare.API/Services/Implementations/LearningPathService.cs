using SkillShare.API.DTOs.LearningPaths;
using SkillShare.API.DTOs.Skills;
using SkillShare.API.Models;
using SkillShare.API.Repositories.Interfaces;
using SkillShare.API.Services.Interfaces;

namespace SkillShare.API.Services.Implementations;

public class LearningPathService : ILearningPathService
{
    private readonly ILearningPathRepository _learningPathRepository;
    private readonly ISkillRepository _skillRepository;
    private readonly IUserRepository _userRepository;
    private readonly ILogger<LearningPathService> _logger;

    public LearningPathService(
        ILearningPathRepository learningPathRepository,
        ISkillRepository skillRepository,
        IUserRepository userRepository,
        ILogger<LearningPathService> logger)
    {
        _learningPathRepository = learningPathRepository ?? throw new ArgumentNullException(nameof(learningPathRepository));
        _skillRepository = skillRepository ?? throw new ArgumentNullException(nameof(skillRepository));
        _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<LearningPathReadDto> CreateAsync(LearningPathCreateDto dto)
    {
        // Validate skills exist
        foreach (var skillId in dto.SkillIds)
        {
            if (await _skillRepository.GetByIdAsync(skillId) == null)
                throw new KeyNotFoundException($"Skill with ID {skillId} not found");
        }

        var learningPath = new LearningPath
        {
            Name = dto.Name,
            Description = dto.Description,
            SkillIds = dto.SkillIds
        };

        var created = await _learningPathRepository.AddAsync(learningPath);
        return await MapToReadDtoAsync(created);
    }

    public async Task<LearningPathReadDto?> GetAsync(Guid id)
    {
        var learningPath = await _learningPathRepository.GetByIdAsync(id);
        if (learningPath == null)
            return null;

        return await MapToReadDtoAsync(learningPath);
    }

    public async Task<IEnumerable<LearningPathReadDto>> GetAllAsync()
    {
        var learningPaths = await _learningPathRepository.GetAllAsync();
        var dtos = new List<LearningPathReadDto>();

        foreach (var learningPath in learningPaths)
        {
            dtos.Add(await MapToReadDtoAsync(learningPath));
        }

        return dtos;
    }

    public async Task UpdateAsync(Guid id, LearningPathUpdateDto dto)
    {
        var existingPath = await _learningPathRepository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Learning path with ID {id} not found");

        // Validate skills exist
        foreach (var skillId in dto.SkillIds)
        {
            if (await _skillRepository.GetByIdAsync(skillId) == null)
                throw new KeyNotFoundException($"Skill with ID {skillId} not found");
        }

        existingPath.Name = dto.Name;
        existingPath.Description = dto.Description;
        existingPath.SkillIds = dto.SkillIds;

        await _learningPathRepository.UpdateAsync(existingPath);
    }

    public async Task DeleteAsync(Guid id)
    {
        await _learningPathRepository.DeleteAsync(id);
    }

    public async Task AssignToUserAsync(Guid learningPathId, Guid userId)
    {
        // Validate user exists
        if (await _userRepository.GetByIdAsync(userId) == null)
            throw new KeyNotFoundException($"User with ID {userId} not found");

        await _learningPathRepository.AssignToUserAsync(learningPathId, userId);
    }

    public async Task<IEnumerable<LearningPathReadDto>> GetForUserAsync(Guid userId)
    {
        var learningPaths = await _learningPathRepository.GetByUserAsync(userId);
        var dtos = new List<LearningPathReadDto>();

        foreach (var learningPath in learningPaths)
        {
            dtos.Add(await MapToReadDtoAsync(learningPath));
        }

        return dtos;
    }

    private async Task<LearningPathReadDto> MapToReadDtoAsync(LearningPath learningPath)
    {
        var skills = new List<SkillReadDto>();
        foreach (var skillId in learningPath.SkillIds)
        {
            var skill = await _skillRepository.GetByIdAsync(skillId);
            if (skill != null)
            {
                skills.Add(new SkillReadDto
                {
                    Id = skill.Id,
                    Name = skill.Name,
                    Description = skill.Description
                });
            }
        }

        return new LearningPathReadDto
        {
            Id = learningPath.Id,
            Name = learningPath.Name,
            Description = learningPath.Description,
            Skills = skills,
            AssignedUserIds = learningPath.AssignedUserIds,
            CreatedAt = learningPath.CreatedAt,
            UpdatedAt = learningPath.UpdatedAt
        };
    }
}