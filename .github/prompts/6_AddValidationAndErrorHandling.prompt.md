# Task: Add Validation and Error Handling for Endorsements

## Objective
Ensure proper validation and error handling for endorsements to maintain data integrity and provide meaningful feedback to API consumers.

## Context
Validation and error handling are critical for ensuring that the API behaves predictably and securely. This includes rejecting invalid inputs and returning appropriate HTTP status codes.

## Requirements
1. Add validation rules:
   - Self-endorsement (`FromUserId == ToUserId`) ? `400 Bad Request`.
   - Missing user or skill ? `404 Not Found`.
   - Duplicate endorsement ? `409 Conflict`.
   - Negative or zero IDs ? `400 Bad Request`.

2. Use the existing error-handling middleware for consistent problem responses.

## Deliverable
Validation rules and error handling integrated into the service and controller layers.