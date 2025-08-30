namespace TodoApi.DTOs
{
    // Data Transfer Object för inloggning
    public class LoginDto
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}