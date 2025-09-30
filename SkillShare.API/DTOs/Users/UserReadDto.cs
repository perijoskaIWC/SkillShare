using SkillShare.API.DTOs.Endorsements;

namespace SkillShare.API.DTOs.Users;

public class UserReadDto
{
    /// <summary>
    /// Unique identifier of the user
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Full name of the user
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Email address of the user
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// List of user's skills
    /// </summary>
    public List<string> Skills { get; set; } = new();

    /// <summary>
    /// List of endorsements received by the user
    /// </summary>
    public List<EndorsementReadDto> ReceivedEndorsements { get; set; } = new();
}