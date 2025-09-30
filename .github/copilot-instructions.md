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
- Skills management (CRUD)
- Endorsements between users
- Learning Paths
- In-memory storage (resets on restart)
- Swagger UI documentation

---

## Technology Stack
- **Language**: C# / .NET 9
- **Framework**: ASP.NET Core Web API
- **Storage**: In-memory collections
- **Docs**: Swagger (Swashbuckle)
- **Testing**: xUnit + FluentAssertions
- **Logging**: Built-in .NET Logger

---

## Architecture & Approach

```
—————————————————————————————————
Controller ? Service Layer ? Repository (RAM)
—————————————————————————————————
```

- **Controllers** - Handle HTTP requests  
- **Services** - Business logic  
- **Repositories** - In-memory storage  
- **Models/DTOs** - Entities & contracts  

Design:  
- Layered architecture  
- DTOs for input/output  
- Dependency Injection for services/repositories  

---

## Project Structure
```
SkillShare.API/
? Controllers/
?   ? UsersController.cs
?   ? SkillsController.cs
?   ? EndorsementsController.cs
?   ? LearningPathsController.cs
? Models/
?   ? User.cs
?   ? Skill.cs
?   ? Endorsement.cs
?   ? LearningPath.cs
? DTOs/
?   ? Users/
?   ?   ? UserCreateDto.cs
?   ?   ? UserReadDto.cs
?   ?   ? UserUpdateDto.cs
?   ? Skills/
?   ?   ? SkillCreateDto.cs
?   ?   ? SkillReadDto.cs
?   ? Endorsements/
?   ?   ? EndorsementCreateDto.cs
?   ?   ? EndorsementReadDto.cs
?   ? LearningPaths/
?       ? LearningPathCreateDto.cs
?       ? LearningPathReadDto.cs
? Services/
?   ? Interfaces/
?   ?   ? IUserService.cs
?   ?   ? ISkillService.cs
?   ?   ? IEndorsementService.cs
?   ?   ? ILearningPathService.cs
?   ? Implementations/
?       ? UserService.cs
?       ? SkillService.cs
?       ? EndorsementService.cs
?       ? LearningPathService.cs
? Repositories/
?   ? Interfaces/
?   ?   ? IUserRepository.cs
?   ?   ? ISkillRepository.cs
?   ?   ? IEndorsementRepository.cs
?   ?   ? ILearningPathRepository.cs
?   ? Implementations/
?       ? InMemoryUserRepository.cs
?       ? InMemorySkillRepository.cs
?       ? InMemoryEndorsementRepository.cs
?       ? InMemoryLearningPathRepository.cs
? Program.cs
? SkillShare.API.csproj
```

---

## Development Setup
### Prerequisites
- .NET 9 SDK  
- Git

### Run

```sh
git clone <repo-url>
cd SkillShare
dotnet run --project SkillShare.API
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
- **PascalCase** - classes, methods, properties
- **camelCase** - local variables, parameters
- Thin controllers (no business logic)
- Validate inputs with `[Required]`, `[StringLength]`
- Methods <30 lines, one responsibility
- Use async/await for all operations

---

## Testing Strategy
- **Unit tests** - Services
- **Integration tests** - Controllers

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
GET    /api/skills/{id}
PUT    /api/skills/{id}
DELETE /api/skills/{id}
```

### Endorsement
```sh
POST   /api/endorsements
GET    /api/endorsements
GET    /api/endorsements/{id}
```

### Learning Path
```sh
GET    /api/learningpaths
POST   /api/learningpaths
GET    /api/learningpaths/{id}
POST   /api/learningpaths/{id}/assign/{userId}
```

---

## Data Schema
- **User**: Id, Name, Email, Skills[], Endorsements[]
- **Skill**: Id, Name, Description
- **Endorsement**: Id, FromUserId, ToUserId, SkillId, Date
- **Learning Path**: Id, Name, Description, Skills[]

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
- .NET 9 Documentation
- ASP.NET Core Web API Tutorials
- Swagger/OpenAPI Documentation
- xUnit Testing Framework

---

## Project Rules & Guidelines
- Follow milestone schedule (see Planning.md)
- Maintain simplicity and readability in codebase
- PRs must include tests + docs
- Prioritize clean architecture principles

---

**Last Updated**: 2025-09-30  
**Owner**: Dev Team  
**Version**: 1.0
