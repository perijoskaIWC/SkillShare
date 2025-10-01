# Task: Create the Endorsement Data Model

## Objective
Define the `Endorsement` entity to represent endorsements between users for specific skills. This model will be the foundation for storing and managing endorsements.

## Context
The `Endorsement` entity is a core part of the SkillShare API. It will be used across the repository, service, and controller layers to enable users to endorse others for skills.

## Requirements
- Create a new file: `Models/Endorsement.cs`.
- Define the following properties:
  - `int Id`: Unique identifier for the endorsement.
  - `int FromUserId`: The ID of the user giving the endorsement.
  - `int ToUserId`: The ID of the user receiving the endorsement.
  - `int SkillId`: The ID of the skill being endorsed.
  - `DateTime CreatedAtUtc`: The timestamp when the endorsement was created (in UTC).
- Add validation rules:
  - `FromUserId` cannot equal `ToUserId` (self-endorsement is not allowed).
  - Both `FromUserId` and `ToUserId` must reference existing users.
  - `SkillId` must reference an existing skill.
  - Prevent duplicate endorsements for the same `(FromUserId, ToUserId, SkillId)` combination.

## Deliverable
A fully implemented `Endorsement` class in the `Models` folder, adhering to the validation rules and project conventions.