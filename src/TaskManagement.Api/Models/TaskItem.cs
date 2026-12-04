namespace TaskManagement.Api.Models;

public class TaskItem
{
    // Unique identifier of the task.
    public int Id { get; set; }

    // Title of the task.
    public string Title { get; set; } = string.Empty;

    // Detailed description of the task.
    public string Description { get; set; } = string.Empty;

    // Creation date stored in UTC.
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Initial status of a new task.
    public TaskItemStatus Status { get; set; } = TaskItemStatus.Pending;
}