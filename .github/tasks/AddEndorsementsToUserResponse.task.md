# Task: Add Endorsements Display to User Response

## Overview
Enhance the User API response to include received endorsements in the user details, following the project's layered architecture pattern: Controller → Service → Repository.

## Technical Design

### Data Structure Changes
```csharp
// DTOs/Users/UserReadDto.cs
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
```

### API Endpoints
Existing endpoints to be enhanced (no URL changes required):
```http
GET /api/users/{id}     → Returns enhanced UserReadDto
GET /api/users         → Returns List<UserReadDto>
```

## Implementation Tasks

### 1. Service Layer Updates
```csharp
// Services/Implementations/UserService.cs
public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IEndorsementRepository _endorsementRepository;

    public UserService(
        IUserRepository userRepository,
        IEndorsementRepository endorsementRepository)
    {
        _userRepository = userRepository;
        _endorsementRepository = endorsementRepository;
    }

    private async Task<UserReadDto> MapToReadDto(User user)
    {
        var endorsements = await _endorsementRepository.GetByUserAsync(user.Id);
        return new UserReadDto
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            Skills = user.Skills,
            ReceivedEndorsements = endorsements.Select(e => 
                new EndorsementReadDto
                {
                    Id = e.Id,
                    FromUserId = e.FromUserId,
                    SkillId = e.SkillId,
                    CreatedAtUtc = e.CreatedAtUtc
                }).ToList()
        };
    }
}
```

### 2. Repository Integration
Use existing methods from InMemoryEndorsementRepository:
```csharp
// Already implemented:
Task<IEnumerable<Endorsement>> GetByUserAsync(Guid userId);
```

### 3. Program.cs Updates
```csharp
// Program.cs - Already configured, verify:
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IEndorsementRepository, InMemoryEndorsementRepository>();
```

## Example Responses

### Single User
```json
{
    "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "name": "John Doe",
    "email": "john@example.com",
    "skills": ["C#", "ASP.NET"],
    "receivedEndorsements": [
        {
            "id": "1fa85f64-5717-4562-b3fc-2c963f66afa7",
            "fromUserId": "2fa85f64-5717-4562-b3fc-2c963f66afa8",
            "skillId": "4fa85f64-5717-4562-b3fc-2c963f66afa9",
            "createdAtUtc": "2025-09-30T10:00:00Z"
        }
    ]
}
```



## Documentation Updates

### Swagger Annotations
```csharp
// Controllers/UsersController.cs
/// <summary>
/// Gets a user by their ID including their endorsements
/// </summary>
/// <param name="id">The ID of the user to retrieve</param>
/// <returns>The user details including received endorsements</returns>
/// <response code="200">Returns the user with endorsements</response>
/// <response code="404">If the user is not found</response>
[ProducesResponseType(typeof(UserReadDto), StatusCodes.Status200OK)]
[ProducesResponseType(StatusCodes.Status404NotFound)]
[HttpGet("{id}")]
public async Task<ActionResult<UserReadDto>> GetById(Guid id)
```

## Success Criteria
- [ ] UserReadDto correctly includes endorsements
- [ ] GetById and GetAll endpoints return complete data
- [ ] Unit tests pass with >90% coverage
- [ ] Integration tests verify endorsement inclusion
- [ ] Swagger documentation accurately reflects changes
- [ ] Thread-safe implementation confirmed
- [ ] Clean code standards maintained
- [ ] Async/await used consistently

## Dependencies
- Existing Endorsement feature (Models, DTOs, Repository)
- User Service
- InMemory storage implementation

## Notes
- Follow project's layered architecture
- Maintain async/await pattern
- Use dependency injection
- Ensure thread-safe operations
- Reset data on application restart