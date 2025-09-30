# SkillShare API - Instructions

## Table of Contents
- [Project Overview](#project-overview)
- [Technology Stack](#technology-stack)
- [Architecture & Approach](#architecture--approach)
- [Project Structure](#project-structure)
- [Development Setup](#development-setup)
- [Development Workflow](#development-workflow)
- [Coding Standards](#coding-standards)
- [Testing Strategy](#testing-strategy)
- [Deployment](#deployment)
- [Environment Configuration](#environment-configuration)
- [API Documentation](#api-documentation)
- [Data Schema](#data-schema)
- [Troubleshooting](#troubleshooting)
- [Contributing Guidelines](#contributing-guidelines)
- [Resources & References](#resources--references)
- [Project Rules & Guidelines](#project-rules--guidelines)

---

## Project Overview

**SkillShare API** is a lightweight **.NET 9 Web API** for managing **Users, Skills, Endorsements, and Learning Paths**.  
It demonstrates clean architecture, modular code, and in-memory persistence (no external database).

### Features
- User management (CRUD)
- Skills management
- Endorsements between users
- Learning path creation & assignment
- In-memory storage (resets on restart)
- Swagger UI documentation

---

## Technology Stack
- **Language**: C# 13 / .NET 9
- **Framework**: ASP.NET Core Web API
- **Storage**: In-memory collections
- **Docs**: Swagger (Swashbuckle)
- **Testing**: xUnit + FluentAssertions
- **Logging**: Built-in .NET Logger

---

## Architecture & Approach
```
???????????????? ????????????????? ???????????????????
? Controller   ? ? ? Service Layer ? ? ? Repository (RAM)?
???????????????? ????????????????? ???????????????????
```

- **Controllers** ? Handle HTTP requests  
- **Services** ? Business logic  
- **Repositories** ? In-memory storage  
- **Models/DTOs** ? Entities & contracts  

Design:  
- Layered architecture  
- DTOs for input/output  
- Dependency Injection for services/repositories  

---

## Project Structure
```
SkillShareAPI/
??? Controllers/
?   ??? UsersController.cs
?   ??? SkillsController.cs
?   ??? EndorsementsController.cs
?   ??? LearningPathsController.cs
??? Models/
?   ??? User.cs
?   ??? Skill.cs
?   ??? Endorsement.cs
?   ??? LearningPath.cs
??? DTOs/
?   ??? UserDto.cs
?   ??? SkillDto.cs
?   ??? EndorsementDto.cs
?   ??? LearningPathDto.cs
??? Services/
?   ??? Interfaces/
?   ??? Implementations/
??? Repositories/
?   ??? Interfaces/
?   ??? Implementations/
??? Program.cs
??? SkillShareAPI.csproj
??? Instructions.md
```

---

## Development Setup
### Prerequisites
- .NET 9 SDK  
- Git

### Run

```sh
git clone <repo-url>
cd SkillShareAPI
dotnet run
```
Swagger UI: https://localhost:5001/swagger

---

## Development Workflow
### Branch naming:
- `feature/*` for new features
- `bugfix/*` for fixes

### Steps:
1. Add logic in Service
2. Expose via Controller
3. Write unit tests
4. Update Swagger if DTOs change

---

## Coding Standards
- **PascalCase** ? classes, methods
- **camelCase** ? locals, params
- Thin controllers (no business logic)
- Validate inputs with `[Required]`, `[StringLength]`
- Methods <30 lines, one responsibility

---

## Testing Strategy
- **Unit tests** ? Services
- **Integration tests** ? Controllers

Run tests:
```sh
dotnet test
```

---

## Deployment
- Local only: `dotnet run`
- No Docker / DB required
- Can be deployed to Azure App Service if needed

---

## Environment Configuration
- Data in-memory only (cleared on restart)
- Minimal `appsettings.json`
- No secrets required

---

## API Documentation
### User
```sh
GET    /api/users
POST   /api/users
GET    /api/users/{id}
PUT    /api/users/{id}
DELETE /api/users/{id}
```

### Skill
```sh
GET    /api/skills
POST   /api/skills
```

### Endorsement
```sh
POST   /api/endorsements
GET    /api/endorsements
```

### Learning Path
```sh
GET    /api/learningpaths
POST   /api/learningpaths
```

---

## Data Schema
- **User**: Id, Name, Skills[], Endorsements[], LearningPaths[]
- **Skill**: Id, Name
- **Endorsement**: FromUserId, ToUserId, SkillId
- **LearningPath**: Id, Name, Skills[], AssignedUsers[]

---

## Troubleshooting
- Swagger not loading ? check `app.UseSwagger()`
- Data disappears ? expected (in-memory)
- Port conflict ? update `launchSettings.json`

---

## Contributing Guidelines
- Run `dotnet format` before commit
- Add tests for new features
- Commit convention:
  ```
  feat(users): add user creation
  fix(endorsement): null reference fix
  docs(api): update Swagger
  ```

---

## Resources & References
- .NET Docs
- ASP.NET Core Web API
- Swagger/OpenAPI
- xUnit

---

## Project Rules & Guidelines
- Only Users, Skills, Endorsements, Learning Paths (MVP scope)
- Minimal dependencies, keep it simple
- PRs must include tests + docs
- Prioritize readability over complexity

---

**Last Updated**: 2025-09-30  
**Owner**: Dev Team  
**Version**: 1.0