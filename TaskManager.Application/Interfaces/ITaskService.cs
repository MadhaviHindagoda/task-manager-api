using System;
using System.Collections.Generic;
using System.Text;
using TaskManager.Application.DTOs;

namespace TaskManager.Application.Interfaces
{
    public interface ITaskService
    {
        Task<IEnumerable<TaskDto>> GetTasksAsync(int userId);
        Task<TaskDto?> GetTaskByIdAsync(int id, int userId);
        Task<TaskDto> CreateTaskAsync(int userId, CreateTaskDto dto);
        Task<TaskDto?> UpdateTaskAsync(int id, int userId, UpdateTaskDto dto);
        Task<bool> DeleteTaskAsync(int id, int userId);
    }
}
