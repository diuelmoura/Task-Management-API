using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using TaskManagement.Api.Data;
using TaskManagement.Api.DTOs;
using TaskManagement.Api.Models;

namespace TaskManagement.Api.Services;

public class TaskService : ITaskService
{
    private readonly AppDbContext _context;

    public TaskService(AppDbContext context)
    {
        _context = context;
    }

    // Retrieves all tasks.
    public async Task<List<TaskResponseDto>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        var tasks = await _context.Tasks
            .AsNoTracking()
            .OrderBy(task => task.Id)
            .ToListAsync(cancellationToken);

        return tasks.Select(MapToResponseDto).ToList();
    }

    // Retrieves a task by its identifier.
    public async Task<TaskResponseDto?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var task = await _context.Tasks
            .AsNoTracking()
            .FirstOrDefaultAsync(
                task => task.Id == id,
                cancellationToken);

        return task is null
            ? null
            : MapToResponseDto(task);
    }

    // Creates a new task.
    public async Task<TaskResponseDto> CreateAsync(
        CreateTaskDto dto,
        CancellationToken cancellationToken = default)
    {
        ValidateDto(dto);

        var task = new TaskItem
        {
            Title = dto.Title.Trim(),
            Description = dto.Description ?? string.Empty,
            CreatedAt = DateTime.UtcNow,
            Status = TaskItemStatus.Pending
        };

        _context.Tasks.Add(task);

        await _context.SaveChangesAsync(cancellationToken);

        return MapToResponseDto(task);
    }

    // Updates the title and description of an existing task.
    public async Task<TaskResponseDto?> UpdateAsync(
        int id,
        UpdateTaskDto dto,
        CancellationToken cancellationToken = default)
    {
        ValidateDto(dto);

        var task = await _context.Tasks
            .FirstOrDefaultAsync(
                task => task.Id == id,
                cancellationToken);

        if (task is null)
        {
            return null;
        }

        task.Title = dto.Title.Trim();
        task.Description = dto.Description ?? string.Empty;

        await _context.SaveChangesAsync(cancellationToken);

        return MapToResponseDto(task);
    }

    // Deletes an existing task.
    public async Task<bool> DeleteAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var task = await _context.Tasks
            .FirstOrDefaultAsync(
                task => task.Id == id,
                cancellationToken);

        if (task is null)
        {
            return false;
        }

        _context.Tasks.Remove(task);

        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }

    // Updates the status of an existing task.
    public async Task<TaskResponseDto?> UpdateStatusAsync(
        int id,
        TaskItemStatus status,
        CancellationToken cancellationToken = default)
    {
        if (!Enum.IsDefined(status))
        {
            throw new ArgumentException(
                "Invalid task status.", nameof(status));
        }

        var task = await _context.Tasks
            .FirstOrDefaultAsync(
                task => task.Id == id,
                cancellationToken);

        if (task is null)
        {
            return null;
        }

        task.Status = status;

        await _context.SaveChangesAsync(cancellationToken);

        return MapToResponseDto(task);
    }

    // Validates DTOs before processing business operations.
    private static void ValidateDto(object dto)
    {
        Validator.ValidateObject(
            dto,
            new ValidationContext(dto),
            validateAllProperties: true);
    }

    // Maps a task entity to its response DTO.
    private static TaskResponseDto MapToResponseDto(TaskItem task)
    {
        return new TaskResponseDto
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            CreatedAt = task.CreatedAt,
            Status = task.Status
        };
    }
}