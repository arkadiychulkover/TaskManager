using TaskManager.Models;
namespace TaskManager.Interfaces
{
    public interface IUser
    {
        Task CreateUser(User user);
        Task UpdateUser(User user);
        Task DeleteUser(User user);
        Task<User> GetUserByEmail(string email);
        Task AddTaskToUser(int userId, TaskP task);
        Task RemoveTaskFromUser(int userId, int taskId);
    }
}
