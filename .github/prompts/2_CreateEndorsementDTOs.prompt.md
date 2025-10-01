# Task: Create DTOs for Endorsements

## Objective
Define the data transfer objects (DTOs) for creating and reading endorsements. These DTOs will ensure that only the necessary data is exposed to and accepted from the API.

## Context
DTOs act as a contract between the API and its consumers. They simplify data handling by separating the internal data model from the external API representation.

## Requirements
- Create the following files in `DTOs/Endorsements/`:
  - **`EndorsementCreateDto`**:
    - Properties:
      - `int FromUserId` (Required): The ID of the user giving the endorsement.
      - `int ToUserId` (Required): The ID of the user receiving the endorsement.
      - `int SkillId` (Required): The ID of the skill being endorsed.
  - **`EndorsementReadDto`**:
    - Properties:
      - `int Id`: Unique identifier for the endorsement.
      - `int FromUserId`: The ID of the user giving the endorsement.
      - `int ToUserId`: The ID of the user receiving the endorsement.
      - `int SkillId`: The ID of the skill being endorsed.
      - `DateTime CreatedAtUtc`: The timestamp when the endorsement was created.

## Deliverable
Two DTO classes (`EndorsementCreateDto` and `EndorsementReadDto`) in the `DTOs/Endorsements` folder, following the project’s coding standards.