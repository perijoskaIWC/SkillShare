# Feature: Endorsements (User → User for a Skill)

## Purpose
Add the ability for one user to endorse another user for a specific skill. Each endorsement records:
- Endorser (FromUser)
- Endorsed (ToUser)
- Skill
- Timestamp (UTC)

## Current Project Context
- Tech: .NET 9 Web API (in-memory repositories)
- Existing Layers: Controllers → Services → Repositories → In-memory storage
- Existing Entities: User, Skill
- Need to add: Endorsement entity + related DTOs, repository, service, controller.
- Follow existing coding style (async methods, DTO mapping pattern, thin controllers, validation attributes).
## Requirements

### 1. Data Model
Create `Models/Endorsement.cs`:
- Properties:
  - `int Id`
  - `int FromUserId`
  - `int ToUserId`
  - `int SkillId`
  - `DateTime CreatedAtUtc`
- No circular references.
- Basic invariants:
  - `FromUserId != ToUserId`
  - User IDs must exist
  - Skill must exist
  - Prevent duplicate (FromUserId, ToUserId, SkillId) pair

### 2. DTOs
In `DTOs/Endorsements/`:
- `EndorsementCreateDto`:
  - `int FromUserId` (Required)
  - `int ToUserId` (Required)
  - `int SkillId` (Required)
- `EndorsementReadDto`:
  - `int Id`
  - `int FromUserId`
  - `int ToUserId`
  - `int SkillId`
  - `DateTime CreatedAtUtc`

### 3. Repository
Interface: `IEndorsementRepository`
Methods (async):
- `Task<Endorsement?> GetByIdAsync(int id)`
- `Task<IEnumerable<Endorsement>> GetAllAsync()`
- `Task<Endorsement?> GetByCompositeAsync(int fromUserId, int toUserId, int skillId)`
- `Task AddAsync(Endorsement endorsement)`
- `Task<IEnumerable<Endorsement>> GetByUserAsync(int userId)` (endorsements received)
- `Task<IEnumerable<Endorsement>> GetBySkillForUserAsync(int userId, int skillId)`

Implementation: `InMemoryEndorsementRepository`
- Backing store: private static `List<Endorsement>`
- Thread-safe access (use simple lock object)
- Auto-increment Id

### 4. Service
Interface: `IEndorsementService`
Methods:
- `Task<EndorsementReadDto> CreateAsync(EndorsementCreateDto dto)`
- `Task<EndorsementReadDto?> GetAsync(int id)`
- `Task<IEnumerable<EndorsementReadDto>> GetAllAsync()`
- `Task<IEnumerable<EndorsementReadDto>> GetForUserAsync(int userId)`
- `Task<IEnumerable<EndorsementReadDto>> GetForUserSkillAsync(int userId, int skillId)`

Implementation rules:
- Validate users exist via `IUserRepository`
- Validate skill exists via `ISkillRepository`
- Reject duplicate combinations
- Map entity → DTO manually (no AutoMapper)
- Set `CreatedAtUtc = DateTime.UtcNow`

### 5. Controller
`EndorsementsController` (route: `api/endorsements`)
Endpoints:
- `POST /api/endorsements` → create
  - 201 with location header `/api/endorsements/{id}`
  - 400 on validation errors
  - 409 if duplicate
- `GET /api/endorsements` → list all
- `GET /api/endorsements/{id}` → by id (404 if not found)
- `GET /api/endorsements/user/{userId}` → endorsements received
- `GET /api/endorsements/user/{userId}/skill/{skillId}` → endorsements for a specific skill

Return consistent problem responses (reuse existing error handling middleware approach).

### 6. Validation & Errors
Cases:
- Same user endorsing themselves → 400
- Missing user/skill → 404
- Duplicate endorsement → 409
- Negative/zero IDs → 400

### 7. Registration
Add DI registrations in `Program.cs`:
- `builder.Services.AddSingleton<IEndorsementRepository, InMemoryEndorsementRepository>();`
- `builder.Services.AddScoped<IEndorsementService, EndorsementService>();`

### 8. Tests (Outline)
(If test project exists; otherwise skip for now.)
- Service tests:
  - Create success
  - Duplicate prevention
  - Nonexistent user/skill
  - Self-endorsement rejection
  - Retrieval filters
Use in-memory repos directly (no mocking unless pattern established).

### 9. Swagger / Docs
- Ensure XML comments or standard summary comments
- Example request for create endpoint

### 10. Style & Conventions
- Async suffix on async methods
- PascalCase for public members
- Keep methods <30 lines
- Keep controller thin (delegate to service)

### 11. Output Format Instructions
Provide full code blocks for ALL new/changed files.
Use this exact fenced format