using System.ComponentModel.DataAnnotations;
using backend.Models;

namespace backend.DTOs;

public class TaskCreateDto
{
    [Required, MinLength(1)]
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime? DueDate { get; set; }
    public Priority Priority { get; set; } = Priority.Medium;
    public Models.TaskStatus Status { get; set; } = Models.TaskStatus.ToDo;
    public string Category { get; set; } = string.Empty;
}

public class TaskUpdateDto
{
    [Required, MinLength(1)]
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime? DueDate { get; set; }
    public Priority Priority { get; set; } = Priority.Medium;
    public Models.TaskStatus Status { get; set; } = Models.TaskStatus.ToDo;
    public string Category { get; set; } = string.Empty;
}

public class TaskResponseDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime? DueDate { get; set; }
    public string Priority { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public int UserId { get; set; }
}
