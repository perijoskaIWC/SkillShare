# Task: Implement User Skill Endorsements

## **Objective**
Enable users to endorse other users for specific skills. Each endorsement will record:
- The endorser (FromUser)
- The endorsed user (ToUser)
- The skill being endorsed
- A timestamp (UTC)

This feature enhances user interaction and skill validation within the platform.

---

## **Scope**
- **Tech Stack**: .NET 9 Web API with in-memory repositories.
- **Architecture**: Controllers → Services → Repositories → In-memory storage.
- **Existing Entities**: `User`, `Skill`.
- **New Additions**: `Endorsement` entity, related DTOs, repository, service, and controller.

---

## **Deliverables**
1. **Data Model**: `Endorsement` entity.
2. **DTOs**: Create and Read DTOs for endorsements.
3. **Repository**: Interface and in-memory implementation.
4. **Service**: Business logic for endorsements.
5. **Controller**: API endpoints for endorsements.
6. **Validation**: Input validation and error handling.
7. **Dependency Injection**: Register services and repositories in `Program.cs`.
8. **Tests**: Unit tests for service and controller layers.
9. **Documentation**: Update Swagger and XML comments.

---

## **Requirements**

### **1. Data Model**
Create `Models/Endorsement.cs`:
- **Properties**:
  - `int Id`
  - `int FromUserId`
  - `int ToUserId`
  - `int SkillId`
  - `DateTime CreatedAtUtc`
- **Validation Rules**:
  - `FromUserId` cannot equal `ToUserId`.
  - Both `FromUserId` and `ToUserId` must reference existing users.
  - `SkillId` must reference an existing skill.
  - Prevent duplicate endorsements for the same `(FromUserId, ToUserId, SkillId)` combination.

---

### **2. DTOs**
Create the following in `DTOs/Endorsements/`:
- **`EndorsementCreateDto`**:
  - `int FromUserId` (Required)
  - `int ToUserId` (Required)
  - `int SkillId` (Required)
- **`EndorsementReadDto`**:
  - `int Id`
  - `int FromUserId`
  - `int ToUserId`
  - `int SkillId`
  - `DateTime CreatedAtUtc`

---

### **3. Repository**
Define `IEndorsementRepository` with the following methods:
- `Task<Endorsement?> GetByIdAsync(int id)`
- `Task<IEnumerable<Endorsement>> GetAllAsync()`
- `Task<Endorsement?> GetByCompositeAsync(int fromUserId, int toUserId, int skillId)`
- `Task AddAsync(Endorsement endorsement)`
- `Task<IEnumerable<Endorsement>> GetByUserAsync(int userId)` (endorsements received)
- `Task<IEnumerable<Endorsement>> GetBySkillForUserAsync(int userId, int skillId)`

Implement `InMemoryEndorsementRepository`:
- Use a private static `List<Endorsement>` as the backing store.
- Ensure thread-safe access with a lock object.
- Auto-increment `Id` for new endorsements.

---

### **4. Service**
Define `IEndorsementService` with the following methods:
- `Task<EndorsementReadDto> CreateAsync(EndorsementCreateDto dto)`
- `Task<EndorsementReadDto?> GetAsync(int id)`
- `Task<IEnumerable<EndorsementReadDto>> GetAllAsync()`
- `Task<IEnumerable<EndorsementReadDto>> GetForUserAsync(int userId)`
- `Task<IEnumerable<EndorsementReadDto>> GetForUserSkillAsync(int userId, int skillId)`

Implement `EndorsementService`:
- Validate that `FromUserId`, `ToUserId`, and `SkillId` exist using `IUserRepository` and `ISkillRepository`.
- Reject duplicate endorsements.
- Map `Endorsement` to `EndorsementReadDto` manually (no AutoMapper).
- Set `CreatedAtUtc = DateTime.UtcNow`.

---

### **5. Controller**
Create `EndorsementsController` with the following endpoints:
- `POST /api/endorsements` → Create a new endorsement.
  - **Responses**:
    - `201 Created` with location header `/api/endorsements/{id}`.
    - `400 Bad Request` for validation errors.
    - `409 Conflict` for duplicate endorsements.
- `GET /api/endorsements` → Retrieve all endorsements.
- `GET /api/endorsements/{id}` → Retrieve an endorsement by ID.
  - **Response**: `404 Not Found` if the endorsement does not exist.
- `GET /api/endorsements/user/{userId}` → Retrieve endorsements received by a user.
- `GET /api/endorsements/user/{userId}/skill/{skillId}` → Retrieve endorsements for a specific skill.

---

### **6. Validation & Error Handling**
- **Validation Cases**:
  - Self-endorsement (`FromUserId == ToUserId`) → `400 Bad Request`.
  - Missing user or skill → `404 Not Found`.
  - Duplicate endorsement → `409 Conflict`.
  - Negative or zero IDs → `400 Bad Request`.
- Use the existing error-handling middleware for consistent problem responses.

---

### **7. Dependency Injection**
Register the following in `Program.cs`:
- `builder.Services.AddSingleton<IEndorsementRepository, InMemoryEndorsementRepository>();`
- `builder.Services.AddScoped<IEndorsementService, EndorsementService>();`

---
--

### **9. Documentation**
- Add XML comments for all public methods in the service and controller.
- Update Swagger documentation to include:
  - Example request/response for `POST /api/endorsements`.
  - Descriptions for all endpoints.

---

## **Timeline**
- **Day 1**: Implement data model, DTOs, and repository.
- **Day 2**: Implement service and controller.
- **Day 3**: Write tests and update Swagger documentation.

---

## **Success Criteria**
- All endpoints functional and passing tests.
- Validation rules enforced.
- Swagger documentation updated.
- Code reviewed and merged into the main branch.

---

## **Notes**
- This feature is a prerequisite for future analytics and user interaction features.
- Ensure proper error handling and consistent API responses.
- Follow the existing coding style and conventions.

---

**Last Updated**: 2025-10-01  
**Owner**: Development Team  
**Version**: 1.1