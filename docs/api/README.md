# API Reference Documentation

This document provides detailed information about the SkillShare API endpoints, request/response formats, and authentication.

## Base URL

```
https://localhost:5001
```

## Authentication

Currently, the API does not require authentication.

## Endpoints

### Users API

#### Get All Users
```http
GET /api/users
```

**Response**: Array of User objects
```json
[
  {
    "id": "string",
    "name": "string",
    "email": "string",
    "skills": [
      {
        "id": "string",
        "name": "string"
      }
    ]
  }
]
```

#### Create User
```http
POST /api/users
```

**Request Body**:
```json
{
  "name": "string",
  "email": "string"
}
```

### Skills API

#### Get All Skills
```http
GET /api/skills
```

#### Create Skill
```http
POST /api/skills
```

### Endorsements API

#### Create Endorsement
```http
POST /api/endorsements
```

### Learning Paths API

#### Get All Learning Paths
```http
GET /api/learningpaths
```

## Status Codes

- 200: Success
- 201: Created
- 400: Bad Request
- 404: Not Found
- 500: Internal Server Error

## Data Models

### User
```json
{
  "id": "string",
  "name": "string",
  "email": "string",
  "skills": [
    {
      "id": "string",
      "name": "string"
    }
  ]
}
```

### Skill
```json
{
  "id": "string",
  "name": "string",
  "description": "string"
}
```

### Endorsement
```json
{
  "id": "string",
  "fromUserId": "string",
  "toUserId": "string",
  "skillId": "string",
  "date": "string"
}
```

### Learning Path
```json
{
  "id": "string",
  "name": "string",
  "description": "string",
  "skills": [
    {
      "id": "string",
      "name": "string"
    }
  ]
}
```