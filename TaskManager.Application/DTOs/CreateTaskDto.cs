using System;
using System.Collections.Generic;
using System.Text;
using TaskManager.Domain.Enums;

namespace TaskManager.Application.DTOs
{
    // CreateTaskDto.cs
    public record CreateTaskDto(
        string Title, string? Description,
        Priority Priority, DateTime? DueDate);
}
