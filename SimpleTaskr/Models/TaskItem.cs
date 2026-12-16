namespace SimpleTaskr.Models
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public bool IsCompleted { get; set; } = false;
        public int UserId { get; set; }
        public UserItem? Assignee { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
