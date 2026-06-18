using System;
using System.Collections.Generic;
using System.Text;
using TaskManager.Domain.Enums;

namespace TaskManager.Application.DTOs
{


    public record UpdateTaskDto(
        string? Title,
        string? Description,
        WorkItemStatus? Status,    
        Priority? Priority,
        DateTime? DueDate
    );
}
