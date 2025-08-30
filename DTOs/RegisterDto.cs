namespace TodoApi.DTOs
{
    // Data Transfer Object för registrering
    public class RegisterDto
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string? Role { get; set; } // Valfri, bara admin kan sätta
    }
}