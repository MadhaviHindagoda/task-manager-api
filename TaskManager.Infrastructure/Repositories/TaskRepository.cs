using System;
using System.Collections.Generic;
using System.Text;
using TaskManager.Application.Interfaces;
using TaskManager.Domain.Entities;
using TaskManager.Infrastructure.Data;

using Microsoft.EntityFrameworkCore;
using TaskManager.Domain.Enums;

namespace TaskManager.Infrastructure.Repositories

{
    public class TaskRepository : ITaskRepository
    {
        private readonly AppDbContext _ctx;
        public TaskRepository(AppDbContext ctx) => _ctx = ctx;

        public async Task<IEnumerable<TaskItem>> GetAllByUserAsync(int userId) =>
            await _ctx.Tasks
                .Where(t => t.UserId == userId)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();

        public async Task<TaskItem?> GetByIdAsync(int id, int userId) =>
            await _ctx.Tasks.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

        public async Task<TaskItem> CreateAsync(TaskItem task)
        {
            _ctx.Tasks.Add(task);
            await _ctx.SaveChangesAsync();
            return task;
        }

        public async Task<TaskItem> UpdateAsync(TaskItem task)
        {
            task.UpdatedAt = DateTime.UtcNow;
            _ctx.Tasks.Update(task);
            await _ctx.SaveChangesAsync();
            return task;
        }

        public async Task<bool> DeleteAsync(int id, int userId)
        {
            var task = await _ctx.Tasks
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

            if (task is null) return false;

            _ctx.Tasks.Remove(task);
            await _ctx.SaveChangesAsync();
            return true;
        }
    }
}
