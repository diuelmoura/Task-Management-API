using TaskManagement.Api.DTOs;
using TaskManagement.Api.Models;

namespace TaskManagement.Api.Services;

public interface ITaskService
{
    Task<List<TaskResponseDto>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<TaskResponseDto?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<TaskResponseDto> CreateAsync(
        CreateTaskDto dto,
        CancellationToken cancellationToken = default);

    Task<TaskResponseDto?> UpdateAsync(
        int id,
        UpdateTaskDto dto,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<TaskResponseDto?> UpdateStatusAsync(
        int id,
        TaskItemStatus status,
        CancellationToken cancellationToken = default);
}