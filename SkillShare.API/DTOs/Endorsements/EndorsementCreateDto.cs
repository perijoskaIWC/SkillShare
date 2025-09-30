using System;
using System.ComponentModel.DataAnnotations;

namespace SkillShare.API.DTOs.Endorsements;

public class EndorsementCreateDto
{
    [Required]
    public Guid FromUserId { get; set; }

    [Required]
    public Guid ToUserId { get; set; }

    [Required]
    public Guid SkillId { get; set; }
}