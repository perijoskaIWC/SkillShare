# Getting Started with SkillShare API

This guide will help you set up and run the SkillShare API locally.

## Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download)
- Git
- An IDE (recommended: Visual Studio 2022 or VS Code)

## Setup Steps

1. **Clone the Repository**
   ```bash
   git clone https://github.com/perijoskaIWC/SkillShare.git
   cd SkillShare
   ```

2. **Build the Solution**
   ```bash
   dotnet build
   ```

3. **Run the API**
   ```bash
   cd SkillShare.API
   dotnet run
   ```

4. **Access Swagger UI**
   Open your browser and navigate to:
   ```
   https://localhost:5001/swagger
   ```

## Quick Start Examples

### 1. Create a User
```http
POST /api/users
Content-Type: application/json

{
  "name": "John Doe",
  "email": "john@example.com"
}
```

### 2. Add a Skill
```http
POST /api/skills
Content-Type: application/json

{
  "name": "C#",
  "description": "C# Programming Language"
}
```

### 3. Create an Endorsement
```http
POST /api/endorsements
Content-Type: application/json

{
  "fromUserId": "user1-id",
  "toUserId": "user2-id",
  "skillId": "skill-id"
}
```

## Development Workflow

1. Create a new feature branch
   ```bash
   git checkout -b feature/your-feature-name
   ```

2. Make your changes

3. Run tests
   ```bash
   dotnet test
   ```

4. Build the solution
   ```bash
   dotnet build
   ```

## Common Operations

### Adding a New Controller
1. Create controller class in Controllers folder
2. Inherit from ControllerBase
3. Add [ApiController] attribute
4. Define routes and endpoints

### Adding a New Service
1. Define interface in Services/Interfaces
2. Implement in Services/Implementations
3. Register in Program.cs

### Running Tests
```bash
dotnet test SkillShare.Tests
```

## Troubleshooting

### Common Issues

1. **Port Already in Use**
   - Change port in launchSettings.json
   - Kill existing process

2. **Build Errors**
   - Clean solution
   - Restore packages
   ```bash
   dotnet clean
   dotnet restore
   ```

3. **Data Reset**
   - Expected behavior (in-memory storage)
   - Restart application to reset

## Next Steps

1. Review the [API Documentation](../api/README.md)
2. Explore the [Architecture Overview](../architecture/overview.md)
3. Read the [Contributing Guidelines](../CONTRIBUTING.md)