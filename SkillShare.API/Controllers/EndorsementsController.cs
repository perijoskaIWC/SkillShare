using Microsoft.AspNetCore.Mvc;
using SkillShare.API.DTOs.Endorsements;
using SkillShare.API.Services.Interfaces;

namespace SkillShare.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EndorsementsController : ControllerBase
{
    private readonly IEndorsementService _endorsementService;

    public EndorsementsController(IEndorsementService endorsementService)
    {
        _endorsementService = endorsementService ?? throw new ArgumentNullException(nameof(endorsementService));
    }

    /// <summary>
    /// Creates a new endorsement
    /// </summary>
    /// <param name="dto">The endorsement details</param>
    /// <returns>The created endorsement</returns>
    /// <response code="201">Returns the newly created endorsement</response>
    /// <response code="400">If the request is invalid</response>
    /// <response code="404">If the user or skill is not found</response>
    /// <response code="409">If the endorsement already exists</response>
    [HttpPost]
    [ProducesResponseType(typeof(EndorsementReadDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] EndorsementCreateDto dto)
    {
        try
        {
            var result = await _endorsementService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    /// <summary>
    /// Gets all endorsements
    /// </summary>
    /// <returns>List of all endorsements</returns>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<EndorsementReadDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var endorsements = await _endorsementService.GetAllAsync();
        return Ok(endorsements);
    }

    /// <summary>
    /// Gets an endorsement by ID
    /// </summary>
    /// <param name="id">The endorsement ID</param>
    /// <returns>The endorsement if found</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(EndorsementReadDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id)
    {
        var endorsement = await _endorsementService.GetAsync(id);
        if (endorsement == null)
        {
            return NotFound();
        }
        return Ok(endorsement);
    }

    /// <summary>
    /// Gets endorsements received by a specific user
    /// </summary>
    /// <param name="userId">The user ID</param>
    /// <returns>List of endorsements received by the user</returns>
    [HttpGet("user/{userId}")]
    [ProducesResponseType(typeof(IEnumerable<EndorsementReadDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByUser(Guid userId)
    {
        var endorsements = await _endorsementService.GetForUserAsync(userId);
        return Ok(endorsements);
    }

    /// <summary>
    /// Gets endorsements for a specific user and skill combination
    /// </summary>
    /// <param name="userId">The user ID</param>
    /// <param name="skillId">The skill ID</param>
    /// <returns>List of endorsements for the user and skill</returns>
    [HttpGet("user/{userId}/skill/{skillId}")]
    [ProducesResponseType(typeof(IEnumerable<EndorsementReadDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByUserAndSkill(Guid userId, Guid skillId)
    {
        var endorsements = await _endorsementService.GetForUserSkillAsync(userId, skillId);
        return Ok(endorsements);
    }
}