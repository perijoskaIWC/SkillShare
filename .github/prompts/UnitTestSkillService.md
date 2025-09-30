# Unit Test Prompt: SkillService Tests

## Overview
Create a comprehensive test suite for the SkillService class using xUnit, following clean architecture principles and achieving high code coverage.

## Requirements

### Test Project Setup
1. Create `SkillShare.Tests` project targeting .NET 9
2. Add package references:
   ```xml
   <ItemGroup>
     <PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.8.0" />
     <PackageReference Include="xunit" Version="2.6.1" />
     <PackageReference Include="xunit.runner.visualstudio" Version="2.5.3" />
     <PackageReference Include="Moq" Version="4.20.69" />
     <PackageReference Include="FluentAssertions" Version="6.12.0" />
   </ItemGroup>
   ```

### Test Class Structure
```csharp
public class SkillServiceTests
{
    private readonly Mock<ISkillRepository> _mockRepo;
    private readonly Mock<ILogger<SkillService>> _mockLogger;
    private readonly SkillService _sut;

    public SkillServiceTests()
    {
        _mockRepo = new Mock<ISkillRepository>();
        _mockLogger = new Mock<ILogger<SkillService>>();
        _sut = new SkillService(_mockRepo.Object, _mockLogger.Object);
    }
}
```

### Required Test Cases

1. Constructor Tests
   - Throws ArgumentNullException for null repository
   - Throws ArgumentNullException for null logger

2. GetAllAsync Tests
   - Returns empty collection when no skills exist
   - Returns all skills when they exist
   - Correctly maps Skill to SkillReadDto

3. GetByIdAsync Tests
   - Returns null for non-existent ID
   - Returns SkillReadDto for existing ID
   - Correctly maps all properties

4. CreateAsync Tests
   - Creates skill with valid DTO
   - Trims name and description
   - Generates new ID
   - Logs creation event
   - Returns mapped SkillReadDto

5. UpdateAsync Tests
   - Returns false for non-existent ID
   - Returns true when update succeeds
   - Updates correct properties
   - Trims name and description
   - Logs update event

6. DeleteAsync Tests
   - Returns false for non-existent ID
   - Returns true when delete succeeds
   - Logs deletion event
   - Actually removes the skill

### Test Data

```csharp
public static class TestData
{
    public static Skill ValidSkill => new()
    {
        Id = Guid.Parse("12345678-1234-1234-1234-123456789012"),
        Name = "Test Skill",
        Description = "Test Description"
    };

    public static SkillCreateDto ValidCreateDto => new()
    {
        Name = "  New Skill  ",
        Description = "  New Description  "
    };

    public static SkillUpdateDto ValidUpdateDto => new()
    {
        Name = "  Updated Skill  ",
        Description = "  Updated Description  "
    };

    public static List<Skill> MultipleSkills => new()
    {
        ValidSkill,
        new() { Id = Guid.NewGuid(), Name = "Skill 2", Description = "Desc 2" },
        new() { Id = Guid.NewGuid(), Name = "Skill 3", Description = "Desc 3" }
    };
}
```

### Example Test Method

```csharp
[Fact]
public async Task CreateAsync_WithValidDto_CreatesAndReturnsSkill()
{
    // Arrange
    var dto = TestData.ValidCreateDto;
    Skill? capturedSkill = null;
    
    _mockRepo.Setup(r => r.AddAsync(It.IsAny<Skill>()))
        .Callback<Skill>(s => capturedSkill = s)
        .Returns(Task.CompletedTask);

    // Act
    var result = await _sut.CreateAsync(dto);

    // Assert
    result.Should().NotBeNull();
    result.Name.Should().Be(dto.Name.Trim());
    result.Description.Should().Be(dto.Description?.Trim());
    
    // Verify
    _mockRepo.Verify(r => r.AddAsync(It.IsAny<Skill>()), Times.Once);
    _mockLogger.Verify(
        l => l.Log(
            LogLevel.Information,
            It.IsAny<EventId>(),
            It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Skill created")),
            null,
            It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
        Times.Once);
}
```

## Testing Guidelines

1. Naming Convention
   - MethodName_Scenario_ExpectedBehavior
   - Example: `CreateAsync_WithValidDto_CreatesAndReturnsSkill`

2. Test Structure
   - Arrange - Setup test data and mocks
   - Act - Call the method being tested
   - Assert - Verify the results
   - Verify - Check mock interactions

3. Mock Setup
   - Use strict mocking
   - Setup only required methods
   - Verify important interactions
   - Use callbacks for complex scenarios

4. Assertions
   - Use FluentAssertions for readability
   - Test all relevant properties
   - Include positive and negative cases
   - Verify logging calls

## Coverage Requirements

1. Minimum 90% code coverage
2. All public methods tested
3. Error cases covered
4. Edge cases tested
5. Logging verified

## Project Rules

1. Follow existing project structure
2. Test one scenario per test method
3. Use descriptive test names
4. Document complex test setups
5. Keep tests maintainable

## Resources

1. Project documentation in copilot-instructions.md
2. xUnit documentation: https://xunit.net/
3. FluentAssertions: https://fluentassertions.com/
4. Moq: https://github.com/moq/moq4