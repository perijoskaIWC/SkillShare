using SkillShare.API.DTOs.Endorsements;
using SkillShare.API.Models;
using SkillShare.API.Repositories.Interfaces;
using SkillShare.API.Services.Interfaces;

namespace SkillShare.API.Services.Implementations;

public class EndorsementService : IEndorsementService
{
    private readonly IEndorsementRepository _endorsementRepository;
    private readonly IUserRepository _userRepository;
    private readonly ISkillRepository _skillRepository;

    public EndorsementService(
        IEndorsementRepository endorsementRepository,
        IUserRepository userRepository,
        ISkillRepository skillRepository)
    {
        _endorsementRepository = endorsementRepository ?? throw new ArgumentNullException(nameof(endorsementRepository));
        _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
        _skillRepository = skillRepository ?? throw new ArgumentNullException(nameof(skillRepository));
    }

    public async Task<EndorsementReadDto> CreateAsync(EndorsementCreateDto dto)
    {
        if (dto.FromUserId == dto.ToUserId)
        {
            throw new InvalidOperationException("Users cannot endorse themselves");
        }

        var fromUser = await _userRepository.GetByIdAsync(dto.FromUserId);
        if (fromUser == null)
        {
            throw new KeyNotFoundException($"Endorser user with ID {dto.FromUserId} not found");
        }

        var toUser = await _userRepository.GetByIdAsync(dto.ToUserId);
        if (toUser == null)
        {
            throw new KeyNotFoundException($"Endorsed user with ID {dto.ToUserId} not found");
        }

        var skill = await _skillRepository.GetByIdAsync(dto.SkillId);
        if (skill == null)
        {
            throw new KeyNotFoundException($"Skill with ID {dto.SkillId} not found");
        }

        var existing = await _endorsementRepository.GetByCompositeAsync(
            dto.FromUserId, dto.ToUserId, dto.SkillId);
        if (existing != null)
        {
            throw new InvalidOperationException("This endorsement already exists");
        }

        var endorsement = new Endorsement
        {
            FromUserId = dto.FromUserId,
            ToUserId = dto.ToUserId,
            SkillId = dto.SkillId,
            CreatedAtUtc = DateTime.UtcNow
        };

        await _endorsementRepository.AddAsync(endorsement);

        return MapToDto(endorsement);
    }

    public async Task<EndorsementReadDto?> GetAsync(Guid id)
    {
        var endorsement = await _endorsementRepository.GetByIdAsync(id);
        return endorsement != null ? MapToDto(endorsement) : null;
    }

    public async Task<IEnumerable<EndorsementReadDto>> GetAllAsync()
    {
        var endorsements = await _endorsementRepository.GetAllAsync();
        return endorsements.Select(MapToDto);
    }

    public async Task<IEnumerable<EndorsementReadDto>> GetForUserAsync(Guid userId)
    {
        var endorsements = await _endorsementRepository.GetByUserAsync(userId);
        return endorsements.Select(MapToDto);
    }

    public async Task<IEnumerable<EndorsementReadDto>> GetForUserSkillAsync(Guid userId, Guid skillId)
    {
        var endorsements = await _endorsementRepository.GetBySkillForUserAsync(userId, skillId);
        return endorsements.Select(MapToDto);
    }

    private static EndorsementReadDto MapToDto(Endorsement endorsement)
    {
        return new EndorsementReadDto
        {
            Id = endorsement.Id,
            FromUserId = endorsement.FromUserId,
            ToUserId = endorsement.ToUserId,
            SkillId = endorsement.SkillId,
            CreatedAtUtc = endorsement.CreatedAtUtc
        };
    }
}