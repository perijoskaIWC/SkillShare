# Task: Implement the Endorsements Controller

## Objective
Expose API endpoints for managing endorsements. The controller will handle HTTP requests and delegate business logic to the service layer.

## Context
Controllers are the entry point for API consumers. They handle request validation, invoke the service layer, and return appropriate HTTP responses.

## Requirements
1. Create `EndorsementsController` in `Controllers/` with the following endpoints:
   - `POST /api/endorsements`: Create a new endorsement.
   - `GET /api/endorsements`: Retrieve all endorsements.
   - `GET /api/endorsements/{id}`: Retrieve an endorsement by ID.
   - `GET /api/endorsements/user/{userId}`: Retrieve endorsements received by a user.
   - `GET /api/endorsements/user/{userId}/skill/{skillId}`: Retrieve endorsements for a specific skill for a user.

2. Use the service layer for all business logic.

## Deliverable
A fully implemented `EndorsementsController` with all required endpoints.