using TaskManager.Models;

namespace TaskManager.Interfaces
{
    public interface ITasksP
    {
        Task<IEnumerable<TaskP>> GetAllTasks();
        Task<TaskP?> GetTaskById(int id);
        Task CreateTask(TaskP task);
        Task DeleteTask(int id);
        Task UpdateTask(TaskP task);
        Task<IEnumerable<TaskP>> GetTasksByUserId(int userId);
        Task ChangeConditionTaskP(int id, bool isCompleted);
    }
}