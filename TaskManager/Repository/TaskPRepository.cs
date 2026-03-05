using Microsoft.EntityFrameworkCore;
using TaskManager.Data;
using TaskManager.Interfaces;
using TaskManager.Models;

namespace TaskManager.Repositories
{
    public class TasksRepository : ITasksP
    {
        private readonly TaskManagerContext _context;

        public TasksRepository(TaskManagerContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TaskP>> GetAllTasks()
        {
            return await _context.Task
                .Include(t => t.User)
                .ToListAsync();
        }

        public async Task<TaskP?> GetTaskById(int id)
        {
            return await _context.Task
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task CreateTask(TaskP task)
        {
            await _context.Task.AddAsync(task);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteTask(int id)
        {
            var task = await _context.Task.FindAsync(id);
            if (task == null) return;

            _context.Task.Remove(task);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateTask(TaskP task)
        {
            _context.Task.Update(task);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<TaskP>> GetTasksByUserId(int userId)
        {
            return await _context.Task
                .Where(t => t.UserId == userId)
                .ToListAsync();
        }

        public async Task ChangeConditionTaskP(int id, bool isCompleted)
        {
            var task = await _context.Task.FindAsync(id);
            if (task == null) return;

            task.IsCompleted = isCompleted;
            await _context.SaveChangesAsync();
        }
    }
}