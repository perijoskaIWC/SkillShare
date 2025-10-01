# Task: Implement the Endorsement Service

## Objective
Create the service layer to handle business logic for endorsements. The service will validate inputs, enforce rules, and interact with the repository.

## Context
The service layer is responsible for implementing the core business logic of the application. It acts as a bridge between the controllers and repositories, ensuring that all operations are validated and consistent.

## Requirements
1. Define `IEndorsementService` in `Services/Interfaces/` with the following methods:
   - `Task<EndorsementReadDto> CreateAsync(EndorsementCreateDto dto)`: Create a new endorsement.
   - `Task<EndorsementReadDto?> GetAsync(int id)`: Retrieve an endorsement by its ID.
   - `Task<IEnumerable<EndorsementReadDto>> GetAllAsync()`: Retrieve all endorsements.
   - `Task<IEnumerable<EndorsementReadDto>> GetForUserAsync(int userId)`: Retrieve endorsements received by a user.
   - `Task<IEnumerable<EndorsementReadDto>> GetForUserSkillAsync(int userId, int skillId)`: Retrieve endorsements for a specific skill for a user.

2. Implement `EndorsementService` in `Services/Implementations/`:
   - Validate that `FromUserId`, `ToUserId`, and `SkillId` exist using `IUserRepository` and `ISkillRepository`.
   - Reject duplicate endorsements.
   - Map `Endorsement` to `EndorsementReadDto` manually (no AutoMapper).
   - Set `CreatedAtUtc = DateTime.UtcNow`.

## Deliverable
- `IEndorsementService` interface.
- `EndorsementService` implementation.