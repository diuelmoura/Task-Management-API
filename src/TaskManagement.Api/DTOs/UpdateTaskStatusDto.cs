using System.ComponentModel.DataAnnotations;
using TaskManagement.Api.Models;

namespace TaskManagement.Api.DTOs;

public class UpdateTaskStatusDto
{
    [Required(ErrorMessage = "Status is required.")]
    [EnumDataType(
        typeof(TaskItemStatus),
        ErrorMessage = "Invalid task status. Allowed values: " +
                       "0 (Pending), " +
                       "1 (InProgress), " +
                       "2 (Completed).")]
    public TaskItemStatus? Status { get; set; }
}
