# Task: Implement the Endorsement Repository

## Objective
Create an interface and in-memory implementation for managing endorsements. The repository will handle data persistence and retrieval for the `Endorsement` entity.

## Context
Repositories abstract the data layer, providing a clean interface for accessing and manipulating data. The in-memory implementation will simulate a database, ensuring thread-safe operations and auto-incrementing IDs.

## Requirements
1. Define `IEndorsementRepository` in `Repositories/Interfaces/` with the following methods:
   - `Task<Endorsement?> GetByIdAsync(int id)`: Retrieve an endorsement by its ID.
   - `Task<IEnumerable<Endorsement>> GetAllAsync()`: Retrieve all endorsements.
   - `Task<Endorsement?> GetByCompositeAsync(int fromUserId, int toUserId, int skillId)`: Retrieve an endorsement by its composite key.
   - `Task AddAsync(Endorsement endorsement)`: Add a new endorsement.
   - `Task<IEnumerable<Endorsement>> GetByUserAsync(int userId)`: Retrieve endorsements received by a specific user.
   - `Task<IEnumerable<Endorsement>> GetBySkillForUserAsync(int userId, int skillId)`: Retrieve endorsements for a specific skill for a user.

2. Implement `InMemoryEndorsementRepository` in `Repositories/Implementations/`:
   - Use a private static `List<Endorsement>` as the backing store.
   - Ensure thread-safe access with a lock object.
   - Auto-increment `Id` for new endorsements.

## Deliverable
- `IEndorsementRepository` interface.
- `InMemoryEndorsementRepository` implementation.