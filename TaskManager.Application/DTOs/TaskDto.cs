using System;
using System.Collections.Generic;
using System.Text;

namespace TaskManager.Application.DTOs
{
    public record TaskDto(
    int Id, string Title, string? Description,
    string Status, string Priority, DateTime? DueDate, DateTime CreatedAt);
}
