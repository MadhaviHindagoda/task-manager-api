using System;
using System.Collections.Generic;
using System.Text;
using TaskManager.Application.DTOs;
using TaskManager.Application.Interfaces;
using TaskManager.Domain.Entities;

namespace TaskManager.Infrastructure.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _repo;

        public TaskService(ITaskRepository repo) => _repo = repo;

        public async Task<TaskDto> CreateTaskAsync(int userId, CreateTaskDto dto)
        {
            var task = new TaskItem
            {
                Title = dto.Title,
                Description = dto.Description,
                Priority = dto.Priority,
                DueDate = dto.DueDate,
                UserId = userId
            };
            var created = await _repo.CreateAsync(task);
            return MapToDto(created);
        }

        // ... implement other methods

        private static TaskDto MapToDto(TaskItem t) =>
            new(t.Id, t.Title, t.Description,
                t.Status.ToString(), t.Priority.ToString(),
                t.DueDate, t.CreatedAt);

        public async Task<IEnumerable<TaskDto>> GetTasksAsync(int userId)
        {
            var tasks = await _repo.GetAllByUserAsync(userId);
            return tasks.Select(MapToDto);
        }

        public async Task<TaskDto?> GetTaskByIdAsync(int id, int userId)
        {
            var task = await _repo.GetByIdAsync(id, userId);
            return task is null ? null : MapToDto(task);
        }

        public async Task<TaskDto?> UpdateTaskAsync(int id, int userId, UpdateTaskDto dto)
        {
            var task = await _repo.GetByIdAsync(id, userId);
            if (task is null) return null;

            if (dto.Title is not null) task.Title = dto.Title;
            if (dto.Description is not null) task.Description = dto.Description;
            if (dto.Status is not null) task.Status = dto.Status.Value;
            if (dto.Priority is not null) task.Priority = dto.Priority.Value;
            if (dto.DueDate is not null) task.DueDate = dto.DueDate;

            var updated = await _repo.UpdateAsync(task);
            return MapToDto(updated);
        }

        public async Task<bool> DeleteTaskAsync(int id, int userId)
        {
            return await _repo.DeleteAsync(id, userId);
        }

    }
}
