using SkillShare.API.DTOs.Users;

namespace SkillShare.API.Services.Interfaces;

/// <summary>
/// Service for managing users in the SkillShare system.
/// </summary>
public interface IUserService
{
    /// <summary>
    /// Retrieves all users from the system.
    /// </summary>
    /// <returns>A collection of all users.</returns>
    Task<IEnumerable<UserReadDto>> GetAllAsync();

    /// <summary>
    /// Retrieves a specific user by their ID.
    /// </summary>
    /// <param name="id">The unique identifier of the user.</param>
    /// <returns>The user if found, otherwise null.</returns>
    Task<UserReadDto?> GetByIdAsync(Guid id);

    /// <summary>
    /// Creates a new user in the system.
    /// </summary>
    /// <param name="dto">The user creation data.</param>
    /// <returns>The created user.</returns>
    Task<UserReadDto> CreateAsync(UserCreateDto dto);

    /// <summary>
    /// Updates an existing user's information.
    /// </summary>
    /// <param name="id">The unique identifier of the user to update.</param>
    /// <param name="dto">The user update data.</param>
    /// <returns>True if the user was updated, false if not found.</returns>
    Task<bool> UpdateAsync(Guid id, UserUpdateDto dto);

    /// <summary>
    /// Deletes a user from the system.
    /// </summary>
    /// <param name="id">The unique identifier of the user to delete.</param>
    /// <returns>True if the user was deleted, false if not found.</returns>
    Task<bool> DeleteAsync(Guid id);
}