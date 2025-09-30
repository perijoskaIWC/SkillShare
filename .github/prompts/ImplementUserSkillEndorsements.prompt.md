# Implement User Skill Endorsements Feature

## Overview
Extend the User API to include endorsements in the user details response. This enhancement will allow users to view all endorsements they've received when accessing user information through the API endpoints.

## Technical Requirements

### Data Structure Updates
```csharp
public class UserReadDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public List<string> Skills { get; set; }
    public List<EndorsementReadDto> ReceivedEndorsements { get; set; }
}
```

### API Endpoints Affected
```http
GET /api/users
GET /api/users/{id}
```

### Implementation Requirements

#### Service Layer
1. Update UserService to:
   - Inject IEndorsementRepository
   - Fetch user endorsements
   - Map endorsements to UserReadDto
   - Handle null/empty endorsements gracefully

#### Repository Layer
- Use existing InMemoryEndorsementRepository
- Maintain thread-safety with _lock object
- Efficient endorsement retrieval by user ID

#### Controller Layer
- No changes required to UsersController
- Existing endpoints will return enhanced DTO

### Expected Behavior

#### Get User by ID
```http
GET /api/users/{id}
```

Response:
```json
{
    "id": "user-guid",
    "name": "John Doe",
    "email": "john@example.com",
    "skills": ["C#", "ASP.NET"],
    "receivedEndorsements": [
        {
            "id": "endorsement-guid",
            "fromUserId": "endorser-guid",
            "skillId": "skill-guid",
            "createdAtUtc": "2025-09-30T10:00:00Z"
        }
    ]
}
```

#### Get All Users
```http
GET /api/users
```

Response:
```json
[
    {
        "id": "user1-guid",
        "name": "John Doe",
        "email": "john@example.com",
        "skills": ["C#"],
        "receivedEndorsements": [...]
    },
    {
        "id": "user2-guid",
        "name": "Jane Smith",
        "email": "jane@example.com",
        "skills": ["Java"],
        "receivedEndorsements": [...]
    }
]
```

### Implementation Guidelines

1. **Code Organization**
   - Follow existing project structure
   - Maintain separation of concerns
   - Use dependency injection

2. **Performance Considerations**
   - Efficient endorsement retrieval
   - Minimize memory usage
   - Thread-safe operations

3. **Error Handling**
   - Handle null references
   - Validate user existence
   - Return appropriate status codes

### Documentation Updates

1. **Code Documentation**
   - XML comments on new methods
   - Clear method descriptions
   - Parameter documentation

2. **API Documentation**
   - Update Swagger annotations
   - Document response changes
   - Example responses

### Success Criteria

- [ ] UserReadDto includes endorsements
- [ ] Endpoints return correct data
- [ ] All tests pass
- [ ] Documentation complete
- [ ] Thread-safe implementation
- [ ] Efficient performance
- [ ] Clean code standards met

## Dependencies
- Existing Endorsement feature
- User Service
- Endorsement Repository

## Notes
- In-memory storage (no persistence)
- Reset on application restart
- Thread-safe operations required