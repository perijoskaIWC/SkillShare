# SkillShare.API Project Setup & Documentation
## Objective
Develop a clean, maintainable .NET 9 Web API for managing users and skills with in-memory persistence, 
following best practices, layered architecture, and full API documentation. Remove all references to the Weather API.
## Features
Implement the following features:
User management (CRUD): Manage users with properties like id, name, email, and associated skills  
Skills management (CRUD): Manage skills with properties like id, name, and description  
Use in-memory storage for data persistence (no external database)  
Remove Weather API references:  
Identify and remove any existing references to the Weather API in the project  
Ensure no unused files, code, or dependencies related to the Weather API remain  
## Architecture
Follow a clean architecture with the following layers:  
Controllers: Handle HTTP requests and responses  
Services: Contain business logic  
Repositories: Manage in-memory data storage  
Models/DTOs: Define entities and data transfer objects  
Use Dependency Injection for services and repositories  
## Validation
Validate inputs using [Required] and [StringLength] attributes  
## Error Handling
Add middleware to handle exceptions and return standardized error responses  
## Logging
Use Microsoft.Extensions.Logging for basic logging  
## API Documentation
Add Swagger (OpenAPI) support for easy testing and documentation  
Ensure Swagger UI is accessible at /swagger/index.html  
## Coding Standards
Use PascalCase for classes, methods, and properties  
Use camelCase for local variables and parameters  
Keep controllers thin (no business logic)  
Ensure methods are concise (less than 30 lines) and follow the single responsibility principle  
## Environment Configuration
Use a minimal appsettings.json file  
No secrets or external configurations required  
## Run & Verify
Ensure the project compiles and runs successfully  
Verify Swagger UI is accessible at https://localhost:5001/swagger/index.html  
## Project Structure
SkillShare.API/
|-- Controllers/
|   |-- UsersController.cs
|   `-- SkillsController.cs
|-- Models/
|   |-- User.cs
|   `-- Skill.cs
|-- DTOs/
|   |-- Users/
|   |   |-- UserCreateDto.cs
|   |   |-- UserReadDto.cs
|   |   `-- UserUpdateDto.cs
|   `-- Skills/
|       |-- SkillCreateDto.cs
|       `-- SkillReadDto.cs
|-- Services/
|   |-- Interfaces/
|   |   |-- IUserService.cs
|   |   `-- ISkillService.cs
|   `-- Implementations/
|       |-- UserService.cs
|       `-- SkillService.cs
|-- Repositories/
|   |-- Interfaces/
|   |   |-- IUserRepository.cs
|   |   `-- ISkillRepository.cs
|   `-- Implementations/
|       |-- InMemoryUserRepository.cs
|       `-- InMemorySkillRepository.cs
|-- Middleware/
|   `-- ErrorHandlingMiddleware.cs
|-- Program.cs
`-- SkillShare.API.csproj


## Best Practices
**Interfaces:**  
Use interfaces for all services and repositories to ensure loose coupling and testability  
**Separation of Concerns:**  
Keep controllers focused on handling HTTP requests and responses  
Place all business logic in the service layer  
Use repositories for data access and storage  
**Validation:**  
Validate all inputs in DTOs using attributes like [Required] and [StringLength]  
**Error Handling:**  
Use middleware to handle exceptions and return consistent error responses  
**Documentation:**  
Add XML comments for all public methods and classes  
**Weather API Removal:**  
Search the codebase for any references to the Weather API  
Remove unused files, code, or dependencies related to the Weather API  
Ensure the project is clean and free of unrelated features  
## Layer Interaction
**Controllers:**  
Receive HTTP requests and delegate the work to the appropriate service  
Return HTTP responses based on the service's output  
**Services:**  
Contain the business logic for the application  
Interact with repositories to fetch or store data  
**Repositories:**  
Manage in-memory data storage  
Provide methods to retrieve, add, update, and delete data  
**Models/DTOs:**  
Define the structure of the data used in the application  
Use DTOs to transfer data between layers  
**Middleware:**  
Handle cross-cutting concerns like error handling and logging  
## Deliverables
A fully functional .NET 9 Web API project with the specified structure and features  
Swagger documentation for all API endpoints  
All references to the Weather API removed from the project