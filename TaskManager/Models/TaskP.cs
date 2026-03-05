using System.ComponentModel.DataAnnotations;

namespace TaskManager.Models
{
    public class TaskP
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsCompleted { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }
    }
}
