using System;

namespace SkillShare.API.Models;

public class Endorsement
{
    public Guid Id { get; set; }
    public Guid FromUserId { get; set; }
    public Guid ToUserId { get; set; }
    public Guid SkillId { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}