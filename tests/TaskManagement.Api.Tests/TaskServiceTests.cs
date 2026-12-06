using System.ComponentModel.DataAnnotations;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using TaskManagement.Api.Data;
using TaskManagement.Api.DTOs;
using TaskManagement.Api.Models;
using TaskManagement.Api.Services;
using Xunit;

namespace TaskManagement.Api.Tests;

public class TaskServiceTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly AppDbContext _context;
    private readonly TaskService _service;

    public TaskServiceTests()
    {
        _connection = new SqliteConnection(
            "Data Source=:memory:");

        _connection.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new AppDbContext(options);

        _context.Database.EnsureCreated();

        _service = new TaskService(_context);
    }

    // CREATE: Valid task.
    [Fact]
    public async Task CreateAsync_ShouldCreateTask()
    {
        // Arrange
        var dto = new CreateTaskDto
        {
            Title = "  Study C#  ",
            Description = null
        };

        // Act
        var result = await _service.CreateAsync(dto);

        // Assert
        Assert.True(result.Id > 0);
        Assert.Equal("Study C#", result.Title);
        Assert.Equal(string.Empty, result.Description);
        Assert.Equal(TaskItemStatus.Pending, result.Status);

        _context.ChangeTracker.Clear();

        var stored = await _context.Tasks
            .SingleAsync(task => task.Id == result.Id);

        Assert.Equal(result.Title, stored.Title);
        Assert.Equal(result.Status, stored.Status);
    }

    // READ: Empty collection.
    [Fact]
    public async Task GetAllAsync_ShouldReturnEmptyList()
    {
        // Act
        var result = await _service.GetAllAsync();

        // Assert
        Assert.Empty(result);
    }

    // READ: List existing tasks.
    [Fact]
    public async Task GetAllAsync_ShouldReturnAllTasks()
    {
        // Arrange
        var first = await CreateTestTaskAsync();

        var second = await _service.CreateAsync(
            new CreateTaskDto
            {
                Title = "Second task"
            });

        // Act
        var result = await _service.GetAllAsync();

        // Assert
        Assert.Equal(2, result.Count);

        Assert.Equal(
            new[] { first.Id, second.Id },
            result.Select(task => task.Id).ToArray());
    }

    // READ: Nonexistent task.
    [Fact]
    public async Task GetByIdAsync_ShouldReturnNull_WhenTaskDoesNotExist()
    {
        // Act
        var result = await _service.GetByIdAsync(999);

        // Assert
        Assert.Null(result);
    }

    // UPDATE: Preserve creation date and status.
    [Fact]
    public async Task UpdateAsync_ShouldUpdateTitleAndDescription()
    {
        // Arrange
        var task = await CreateTestTaskAsync();

        await _service.UpdateStatusAsync(
            task.Id,
            TaskItemStatus.Completed);

        var dto = new UpdateTaskDto
        {
            Title = "Updated task",
            Description = "Updated description"
        };

        // Act
        var result = await _service.UpdateAsync(task.Id, dto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(task.Id, result.Id);
        Assert.Equal("Updated task", result.Title);
        Assert.Equal("Updated description", result.Description);
        Assert.Equal(task.CreatedAt, result.CreatedAt);
        Assert.Equal(TaskItemStatus.Completed, result.Status);

        _context.ChangeTracker.Clear();

        var stored = await _service.GetByIdAsync(task.Id);

        Assert.NotNull(stored);
        Assert.Equal("Updated task", stored.Title);
        Assert.Equal("Updated description", stored.Description);
        Assert.Equal(TaskItemStatus.Completed, stored.Status);
    }

    // UPDATE: Nonexistent task.
    [Fact]
    public async Task UpdateAsync_ShouldReturnNull_WhenTaskDoesNotExist()
    {
        // Arrange
        var dto = new UpdateTaskDto
        {
            Title = "Updated task"
        };

        // Act
        var result = await _service.UpdateAsync(999, dto);

        // Assert
        Assert.Null(result);
    }

    // DELETE: Existing task.
    [Fact]
    public async Task DeleteAsync_ShouldDeleteTask()
    {
        // Arrange
        var task = await CreateTestTaskAsync();

        // Act
        var result = await _service.DeleteAsync(task.Id);

        // Assert
        Assert.True(result);

        _context.ChangeTracker.Clear();

        var stored = await _service.GetByIdAsync(task.Id);

        Assert.Null(stored);
    }

    // DELETE: Nonexistent task.
    [Fact]
    public async Task DeleteAsync_ShouldReturnFalse_WhenTaskDoesNotExist()
    {
        // Act
        var result = await _service.DeleteAsync(999);

        // Assert
        Assert.False(result);
    }

    // PATCH: All valid statuses.
    [Theory]
    [InlineData(TaskItemStatus.Pending)]
    [InlineData(TaskItemStatus.InProgress)]
    [InlineData(TaskItemStatus.Completed)]
    public async Task UpdateStatusAsync_ShouldUpdateOnlyStatus(
        TaskItemStatus status)
    {
        // Arrange
        var task = await CreateTestTaskAsync();

        // Act
        var result = await _service.UpdateStatusAsync(
            task.Id, status);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(status, result.Status);
        Assert.Equal(task.Id, result.Id);
        Assert.Equal(task.Title, result.Title);
        Assert.Equal(task.Description, result.Description);
        Assert.Equal(task.CreatedAt, result.CreatedAt);

        _context.ChangeTracker.Clear();

        var stored = await _service.GetByIdAsync(task.Id);

        Assert.NotNull(stored);
        Assert.Equal(status, stored.Status);
    }

    // CREATE: Invalid title.
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task CreateAsync_ShouldRejectInvalidTitle(
        string title)
    {
        // Arrange
        var dto = new CreateTaskDto
        {
            Title = title
        };

        // Act and Assert
        await Assert.ThrowsAsync<ValidationException>(
            () => _service.CreateAsync(dto));

        Assert.False(await _context.Tasks.AnyAsync());
    }

    // UPDATE: Invalid title.
    [Fact]
    public async Task UpdateAsync_ShouldRejectInvalidTitle()
    {
        // Arrange
        var task = await CreateTestTaskAsync();

        var dto = new UpdateTaskDto
        {
            Title = ""
        };

        // Act and Assert
        await Assert.ThrowsAsync<ValidationException>(
            () => _service.UpdateAsync(task.Id, dto));

        var stored = await _service.GetByIdAsync(task.Id);

        Assert.NotNull(stored);
        Assert.Equal(task.Title, stored.Title);
    }

    // PATCH: Invalid enum value.
    [Fact]
    public async Task UpdateStatusAsync_ShouldRejectInvalidStatus()
    {
        // Arrange
        var task = await CreateTestTaskAsync();

        // Act and Assert
        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.UpdateStatusAsync(
                task.Id,
                (TaskItemStatus)99));

        var stored = await _service.GetByIdAsync(task.Id);

        Assert.NotNull(stored);
        Assert.Equal(TaskItemStatus.Pending, stored.Status);
    }

    // PATCH: Nonexistent task.
    [Fact]
    public async Task UpdateStatusAsync_ShouldReturnNull_WhenTaskDoesNotExist()
    {
        // Act
        var result = await _service.UpdateStatusAsync(
            999,
            TaskItemStatus.Completed);

        // Assert
        Assert.Null(result);
    }

    // Helper method.
    private Task<TaskResponseDto> CreateTestTaskAsync()
    {
        return _service.CreateAsync(
            new CreateTaskDto
            {
                Title = "Study C#",
                Description = "Test task"
            });
    }

    // Release test resources.
    public void Dispose()
    {
        _context.Dispose();
        _connection.Dispose();
    }
}