With this prompt make sure you follow all the instructions in the #copilot-instructions.md file. 
For the placeholders (a placeholder is between [] brackets for example [text]) make sure you ask me and replace them with the values i give you.

You are an expert C# developer working on the SkillShare project.

Requirements

# Feature: [FEATURE_NAME] (CRUD)

## Requirements

2. **CRUD Operations**  
   - Implement Create, Read, Update, and Delete operations for `[FEATURE_NAME]`.

---

## Architecture

1. **Controllers**  
   - Handle HTTP requests and return appropriate responses.

2. **Services**  
   - Contain business logic for `[FEATURE_NAME]`.

3. **Repositories**  
   - Use in-memory data storage for persistence.

4. **Models/DTOs**  
   - Define entities and DTOs for Create, Read, and Update operations.

5. **Dependency Injection**  
   - Use DI for all services and repositories.

---

## Validation

1. **Attributes**  
   - Apply `[Required]` and `[StringLength]` attributes in DTOs.

2. **Input Validation**  
   - Ensure all input is validated before reaching the service layer.

---

## Error Handling

1. **Middleware**  
   - Implement middleware to catch exceptions.

2. **Standardized Responses**  
   - Return consistent and standardized error responses.

---

## Logging

1. **Microsoft.Extensions.Logging**  
   - Use built-in logging for basic logging functionality.

---

## API Documentation

1. **Swagger/OpenAPI**  
   - Integrate Swagger at `/swagger/index.html` for API documentation.

---

## Coding Standards

1. **Naming Conventions**  
   - Use PascalCase for classes, methods, and properties.  
   - Use camelCase for local variables and parameters.

2. **Controller Design**  
   - Keep controllers thin; business logic should reside in services.

3. **Method Design**  
   - Follow the single responsibility principle.  
   - Methods should be concise and under 30 lines.

---

## Deliverables

1. **Web API**  
   - A fully functional `[FEATURE_NAME]`-only Web API in .NET 9.

2. **Swagger Documentation**  
   - Complete Swagger documentation for all endpoints.

3. **Validation, Error Handling, and Logging**  
   - Proper input validation, error handling, and logging implemented.

4. **Clean Code**  
   - No references to the Weather API remain.