using Microsoft.EntityFrameworkCore;
using TaskManager.Data;
using TaskManager.Interfaces;
using TaskManager.Models;

namespace TaskManager.Repositories
{
    public class UserRepository : IUser
    {
        private readonly TaskManagerContext _context;

        public UserRepository(TaskManagerContext context)
        {
            _context = context;
        }

        public async Task CreateUser(User user)
        {
            await _context.User.AddAsync(user);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateUser(User user)
        {
            _context.User.Update(user);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteUser(User user)
        {
            _context.User.Remove(user);
            await _context.SaveChangesAsync();
        }

        public async Task<User?> GetUserByEmail(string email)
        {
            return await _context.User
                .Include(u => u.Tasks)
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task AddTaskToUser(int userId, TaskP task)
        {
            var user = await _context.User
                .Include(u => u.Tasks)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null) return;

            user.Tasks ??= new List<TaskP>();
            user.Tasks.Add(task);

            await _context.SaveChangesAsync();
        }

        public async Task RemoveTaskFromUser(int userId, int taskId)
        {
            var task = await _context.Task
                .FirstOrDefaultAsync(t => t.Id == taskId && t.UserId == userId);

            if (task == null) return;

            _context.Task.Remove(task);
            await _context.SaveChangesAsync();
        }
    }
}