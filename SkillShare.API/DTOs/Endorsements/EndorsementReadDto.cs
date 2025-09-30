using System;

namespace SkillShare.API.DTOs.Endorsements;

public class EndorsementReadDto
{
    public Guid Id { get; set; }
    public Guid FromUserId { get; set; }
    public Guid ToUserId { get; set; }
    public Guid SkillId { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}