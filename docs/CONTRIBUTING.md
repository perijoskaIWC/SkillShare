# Contributing to SkillShare API

We love your input! We want to make contributing to SkillShare API as easy and transparent as possible, whether it's:

- Reporting a bug
- Discussing the current state of the code
- Submitting a fix
- Proposing new features
- Becoming a maintainer

## Development Process

We use GitHub to host code, to track issues and feature requests, as well as accept pull requests.

1. Fork the repo and create your branch from `main`
2. Add tests if you've added code that should be tested
3. Ensure the test suite passes
4. Update documentation
5. Issue that pull request!

## Pull Request Process

1. Update the README.md with details of changes if needed
2. Update the documentation if you're changing API behavior
3. The PR will be merged once you have the sign-off of other developers

## Code Style Guidelines

### C# Coding Style

- Use PascalCase for class names and method names
- Use camelCase for method arguments and local variables
- Use meaningful and self-documenting names
- Keep methods short and focused
- Add XML documentation to public APIs

Example:
```csharp
/// <summary>
/// Creates a new user in the system.
/// </summary>
/// <param name="createDto">The user creation data.</param>
/// <returns>The created user data.</returns>
public async Task<UserReadDto> CreateUserAsync(UserCreateDto createDto)
{
    // Implementation
}
```

### Documentation

- Keep documentation up to date
- Write clear commit messages
- Update API documentation for endpoint changes
- Include code examples where helpful

### Testing

- Write unit tests for new features
- Test error conditions
- Use meaningful test names
- Follow Arrange-Act-Assert pattern

Example:
```csharp
[Fact]
public async Task CreateUser_WithValidData_ReturnsCreatedUser()
{
    // Arrange
    var createDto = new UserCreateDto { Name = "Test User" };

    // Act
    var result = await _userService.CreateUserAsync(createDto);

    // Assert
    Assert.NotNull(result);
    Assert.Equal(createDto.Name, result.Name);
}
```

## Branch Naming

- feature/* - New features
- bugfix/* - Bug fixes
- docs/* - Documentation changes
- test/* - Test additions or changes

## Commit Messages

Format:
```
type(scope): description

[optional body]

[optional footer]
```

Types:
- feat: New feature
- fix: Bug fix
- docs: Documentation
- test: Tests
- refactor: Code refactoring
- style: Formatting, missing semicolons, etc.
- chore: Updating build tasks, etc.

Example:
```
feat(users): add email verification

- Added email verification service
- Updated user creation flow
- Added verification endpoints

Closes #123
```

## License

By contributing, you agree that your contributions will be licensed under its MIT License.

## References

- [Conventional Commits](https://www.conventionalcommits.org/)
- [Microsoft C# Coding Conventions](https://docs.microsoft.com/en-us/dotnet/csharp/fundamentals/coding-style/coding-conventions)
- [GitHub Flow](https://guides.github.com/introduction/flow/)