# Prompt: Implement Project Documentation
You are an experienced technical writer working on the SkillShare API project. Your task is to create comprehensive documentation following GitHub's best practices.

## Required Documentation Structure

### 1. Repository Documentation
- `README.md` in root
- `CONTRIBUTING.md` in root
- `/docs` folder structure

### 2. Code Documentation
```csharp
/// <summary>
/// Brief description
/// </summary>
/// <param name="paramName">Parameter description</param>
/// <returns>Return value description</returns>
```

### 3. API Documentation
```csharp
[Produces("application/json")]
[ProducesResponseType(typeof(TResponse), StatusCodes.Status200OK)]
[ProducesResponseType(StatusCodes.Status400BadRequest)]
```

## Implementation Steps

1. **Enable XML Documentation**
   ```xml
   <PropertyGroup>
     <GenerateDocumentationFile>true</GenerateDocumentationFile>
   </PropertyGroup>
   ```

2. **Document Key Areas**
   - Controllers
   - Service interfaces
   - DTOs
   - Models

3. **Create Documentation Files**
   ```
   /docs
   ??? api/
   ?   ??? README.md
   ??? guides/
   ?   ??? getting-started.md
   ??? architecture/
   ?   ??? overview.md
   ??? README.md
   ```

## Success Criteria
? XML comments on public APIs
? Swagger UI shows complete documentation
? GitHub documentation structure
? Code examples for common operations
? Error responses documented

## Standards
- Clear, concise language
- Consistent formatting
- Real code examples
- Current with codebase
- Follow GitHub Flavored Markdown

## Focus Areas
1. API reference documentation
2. Getting started guide
3. Architecture overview
4. Contribution guidelines
5. Error handling

## Notes
- Focus on developer experience
- Keep maintenance minimal
- Link related documentation
- Include diagrams where helpful