# SkillShare.API – Users Only (Developer Instruction)

You are an experienced C# developer. 
Your task is to build a **.NET 9 Web API** focused solely on **user management** 
using in-memory persistence. Follow clean architecture and best practices throughout the project. Remove all references to the Weather API.

## Requirements
1. **User Management (CRUD)**
   - Properties: `Id` (GUID), `Name` (string), `Email` (string), `Skills` (optional list)
   - Implement Create, Read, Update, Delete operations.
2. **Architecture**
   - **Controllers**: Handle HTTP requests and return responses.
   - **Services**: Contain business logic for user operations.
   - **Repositories**: In-memory data storage for users.
   - **Models/DTOs**: Define `User` entity and DTOs for Create, Read, Update.
   - Use **Dependency Injection** for services and repositories.
3. **Validation**
   - Apply `[Required]` and `[StringLength]` attributes in DTOs.
   - Ensure input is validated before reaching the service layer.
4. **Error Handling**
   - Implement middleware to catch exceptions.
   - Return consistent, standardized error responses.
5. **Logging**
   - Use `Microsoft.Extensions.Logging` for basic logging.
6. **API Documentation**
   - Integrate **Swagger/OpenAPI** at `/swagger/index.html`.
7. **Coding Standards**
   - PascalCase for classes, methods, and properties.
   - camelCase for local variables and parameters.
   - Keep controllers thin; business logic goes in services.
   - Methods should follow single responsibility principle (<30 lines).
9. **Deliverables**
- A fully functional **Users-only Web API** in .NET 9.
- Swagger documentation for all endpoints.
- No references to the Weather API remain.
- Proper input validation, error handling, and logging implemented.