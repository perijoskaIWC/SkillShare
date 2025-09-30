using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using SkillShare.API.DTOs.Skills;
using SkillShare.API.Models;
using SkillShare.API.Repositories.Interfaces;
using SkillShare.API.Services.Implementations;
using Xunit;

namespace SkillShare.Tests.Services;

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

    [Fact]
    public void Constructor_NullRepository_ThrowsArgumentNullException()
    {
        // Arrange & Act
        var act = () => new SkillService(null!, _mockLogger.Object);

        // Assert
        act.Should().Throw<ArgumentNullException>()
            .And.ParamName.Should().Be("repository");
    }

    [Fact]
    public void Constructor_NullLogger_ThrowsArgumentNullException()
    {
        // Arrange & Act
        var act = () => new SkillService(_mockRepo.Object, null!);

        // Assert
        act.Should().Throw<ArgumentNullException>()
            .And.ParamName.Should().Be("logger");
    }

    [Fact]
    public async Task GetAllAsync_WhenNoSkills_ReturnsEmptyCollection()
    {
        // Arrange
        _mockRepo.Setup(r => r.GetAllAsync())
            .ReturnsAsync(new List<Skill>());

        // Act
        var result = await _sut.GetAllAsync();

        // Assert
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task GetAllAsync_WhenSkillsExist_ReturnsAllSkills()
    {
        // Arrange
        _mockRepo.Setup(r => r.GetAllAsync())
            .ReturnsAsync(TestData.MultipleSkills);

        // Act
        var result = await _sut.GetAllAsync();

        // Assert
        result.Should().HaveCount(TestData.MultipleSkills.Count);
    }

    [Fact]
    public async Task GetByIdAsync_WithNonExistentId_ReturnsNull()
    {
        // Arrange
        var id = Guid.NewGuid();
        _mockRepo.Setup(r => r.GetByIdAsync(id))
            .ReturnsAsync((Skill?)null);

        // Act
        var result = await _sut.GetByIdAsync(id);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetByIdAsync_WithExistingId_ReturnsSkill()
    {
        // Arrange
        var skill = TestData.ValidSkill;
        _mockRepo.Setup(r => r.GetByIdAsync(skill.Id))
            .ReturnsAsync(skill);

        // Act
        var result = await _sut.GetByIdAsync(skill.Id);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(skill.Id);
        result.Name.Should().Be(skill.Name);
        result.Description.Should().Be(skill.Description);
    }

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

    [Fact]
    public async Task UpdateAsync_WithNonExistentId_ReturnsFalse()
    {
        // Arrange
        var id = Guid.NewGuid();
        var dto = TestData.ValidUpdateDto;
        _mockRepo.Setup(r => r.GetByIdAsync(id))
            .ReturnsAsync((Skill?)null);

        // Act
        var result = await _sut.UpdateAsync(id, dto);

        // Assert
        result.Should().BeFalse();
        _mockRepo.Verify(r => r.UpdateAsync(It.IsAny<Skill>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_WithValidIdAndDto_UpdatesAndReturnsTrue()
    {
        // Arrange
        var skill = TestData.ValidSkill;
        var dto = TestData.ValidUpdateDto;
        _mockRepo.Setup(r => r.GetByIdAsync(skill.Id))
            .ReturnsAsync(skill);

        // Act
        var result = await _sut.UpdateAsync(skill.Id, dto);

        // Assert
        result.Should().BeTrue();
        skill.Name.Should().Be(dto.Name.Trim());
        skill.Description.Should().Be(dto.Description?.Trim());
        
        // Verify
        _mockRepo.Verify(r => r.UpdateAsync(skill), Times.Once);
        _mockLogger.Verify(
            l => l.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Skill updated")),
                null,
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_WithNonExistentId_ReturnsFalse()
    {
        // Arrange
        var id = Guid.NewGuid();
        _mockRepo.Setup(r => r.GetByIdAsync(id))
            .ReturnsAsync((Skill?)null);

        // Act
        var result = await _sut.DeleteAsync(id);

        // Assert
        result.Should().BeFalse();
        _mockRepo.Verify(r => r.DeleteAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_WithValidId_DeletesAndReturnsTrue()
    {
        // Arrange
        var skill = TestData.ValidSkill;
        _mockRepo.Setup(r => r.GetByIdAsync(skill.Id))
            .ReturnsAsync(skill);

        // Act
        var result = await _sut.DeleteAsync(skill.Id);

        // Assert
        result.Should().BeTrue();
        
        // Verify
        _mockRepo.Verify(r => r.DeleteAsync(skill.Id), Times.Once);
        _mockLogger.Verify(
            l => l.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Skill deleted")),
                null,
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }
}