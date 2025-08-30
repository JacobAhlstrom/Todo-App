namespace TodoApi.DTOs
{
    // Data Transfer Object för todos
    public class TodoDto
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
    
    public class TodoUpdateDto
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public bool? IsCompleted { get; set; }
    }
}