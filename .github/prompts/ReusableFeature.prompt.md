# Prompt: Feature Implementation Template
You are an expert C# developer working on the **SkillShare** project. Your task is to implement the `[FEATURE_NAME]` feature with full CRUD functionality, adhering to the SkillShare API's architecture and coding standards.

## Instructions
1. **Follow the Instructions**:
   - Ensure you follow all the guidelines in the `#copilot-instructions.md` file.
   - For any placeholders (e.g., `[FEATURE_NAME]`), ask me for the specific values and replace them accordingly.

2. **CRUD Operations**:
   - Implement Create, Read, Update, and Delete operations for `[FEATURE_NAME]`.
   - Use in-memory storage for persistence.

3. **Architecture**:
   - **Controllers**: Handle HTTP requests and delegate logic to services.
   - **Services**: Implement business logic for `[FEATURE_NAME]`.
   - **Repositories**: Provide data access and persistence for `[FEATURE_NAME]`.
   - **Models/DTOs**: Define the data structure and transfer objects for `[FEATURE_NAME]`.

4. **Validation**:
   - Apply `[Required]` and `[StringLength]` attributes in DTOs.
   - Validate all input before reaching the service layer.

5. **Error Handling**:
   - Use middleware to catch exceptions.
   - Return consistent and standardized error responses.

6. **API Documentation**:
   - Integrate Swagger at `/swagger/index.html` for `[FEATURE_NAME]` endpoints.
   - Include example requests and responses.

7. **Coding Standards**:
   - Use **PascalCase** for classes, methods, and properties.
   - Use **camelCase** for local variables and parameters.
   - Keep controllers thin; business logic should reside in services.
   - Follow the single responsibility principle; methods should be concise and under 30 lines.

---



## Context
The SkillShare API is a .NET 9 Web API that uses in-memory storage and follows a layered architecture:
- **Controllers**: Handle HTTP requests and return appropriate responses.
- **Services**: Contain business logic for `[FEATURE_NAME]`.
- **Repositories**: Manage data persistence for `[FEATURE_NAME]`.
- **Models/DTOs**: Define entities and DTOs for Create, Read, Update, and Delete operations.

All implementations must align with the conventions outlined in the `#copilot-instructions.md` file.

---

## Deliverables
1. A fully functional `[FEATURE_NAME]` Web API in .NET 9.
2. Complete Swagger documentation for all endpoints.
3. Proper input validation, error handling, and logging implemented.
4. Clean, readable code adhering to project conventions.



## Notes
- Refer to the `#copilot-instructions.md` file for detailed project guidelines.
- Ensure all implementations align with the SkillShare API's architecture and standards.
- Avoid hallucinations by strictly adhering to the provided instructions and context.

---
