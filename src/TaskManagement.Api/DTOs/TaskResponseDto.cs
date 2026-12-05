using TaskManagement.Api.Models;

namespace TaskManagement.Api.DTOs;

public class TaskResponseDto
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public TaskItemStatus Status { get; set; }
}