using System.ComponentModel.DataAnnotations;

namespace TodoApi.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        public string Username { get; set; } = string.Empty;
        
        [Required]
        public string PasswordHash { get; set; } = string.Empty;
        
        public string Role { get; set; } = "User"; // Admin eller User
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public List<TodoItem> Todos { get; set; } = new List<TodoItem>();
    }
}