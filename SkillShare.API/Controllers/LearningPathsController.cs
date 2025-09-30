using Microsoft.AspNetCore.Mvc;
using SkillShare.API.DTOs.LearningPaths;
using SkillShare.API.Services.Interfaces;

namespace SkillShare.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LearningPathsController : ControllerBase
{
    private readonly ILearningPathService _learningPathService;
    private readonly ILogger<LearningPathsController> _logger;

    public LearningPathsController(
        ILearningPathService learningPathService,
        ILogger<LearningPathsController> logger)
    {
        _learningPathService = learningPathService ?? throw new ArgumentNullException(nameof(learningPathService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Creates a new learning path
    /// </summary>
    /// <param name="dto">The learning path details</param>
    /// <returns>The created learning path</returns>
    /// <response code="201">Returns the newly created learning path</response>
    /// <response code="400">If the request is invalid</response>
    /// <response code="404">If any of the skills are not found</response>
    [HttpPost]
    [ProducesResponseType(typeof(LearningPathReadDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Create([FromBody] LearningPathCreateDto dto)
    {
        try
        {
            var result = await _learningPathService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    /// <summary>
    /// Gets all learning paths
    /// </summary>
    /// <returns>List of all learning paths</returns>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<LearningPathReadDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var learningPaths = await _learningPathService.GetAllAsync();
        return Ok(learningPaths);
    }

    /// <summary>
    /// Gets a learning path by ID
    /// </summary>
    /// <param name="id">The learning path ID</param>
    /// <returns>The learning path if found</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(LearningPathReadDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id)
    {
        var learningPath = await _learningPathService.GetAsync(id);
        if (learningPath == null)
        {
            return NotFound();
        }
        return Ok(learningPath);
    }

    /// <summary>
    /// Updates a learning path
    /// </summary>
    /// <param name="id">The learning path ID</param>
    /// <param name="dto">The updated learning path details</param>
    /// <returns>No content if successful</returns>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] LearningPathUpdateDto dto)
    {
        try
        {
            await _learningPathService.UpdateAsync(id, dto);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    /// <summary>
    /// Deletes a learning path
    /// </summary>
    /// <param name="id">The learning path ID</param>
    /// <returns>No content if successful</returns>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            await _learningPathService.DeleteAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    /// <summary>
    /// Assigns a learning path to a user
    /// </summary>
    /// <param name="id">The learning path ID</param>
    /// <param name="userId">The user ID</param>
    /// <returns>No content if successful</returns>
    [HttpPost("{id}/assign/{userId}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AssignToUser(Guid id, Guid userId)
    {
        try
        {
            await _learningPathService.AssignToUserAsync(id, userId);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    /// <summary>
    /// Gets learning paths assigned to a user
    /// </summary>
    /// <param name="userId">The user ID</param>
    /// <returns>List of learning paths assigned to the user</returns>
    [HttpGet("user/{userId}")]
    [ProducesResponseType(typeof(IEnumerable<LearningPathReadDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByUser(Guid userId)
    {
        var learningPaths = await _learningPathService.GetForUserAsync(userId);
        return Ok(learningPaths);
    }
}