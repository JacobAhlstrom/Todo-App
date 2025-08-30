using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TodoApi.Data;
using TodoApi.DTOs;
using TodoApi.Models;
using TodoApi.Services;

namespace TodoApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IAuthService _authService;
        
        public AuthController(AppDbContext context, IAuthService authService)
        {
            _context = context;
            _authService = authService;
        }
        
        // POST: api/auth/register
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            if (await _context.Users.AnyAsync(u => u.Username == dto.Username))
            {
                return BadRequest(new { message = "Användarnamnet är redan upptaget" });
            }
            
            // Skapa ny användare
            var user = new User
            {
                Username = dto.Username,
                PasswordHash = _authService.HashPassword(dto.Password),
                Role = "User"
            };
            
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            
            return Ok(new { message = "Användare skapad!" });
        }
        
        // POST: api/auth/login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == dto.Username);
            
            if (user == null || !_authService.VerifyPassword(dto.Password, user.PasswordHash))
            {
                return Unauthorized(new { message = "Felaktigt användarnamn eller lösenord" });
            }
            
            // Generera JWT token
            var token = _authService.GenerateJwtToken(user);
            
            return Ok(new 
            { 
                token = token,
                username = user.Username,
                role = user.Role
            });
        }
        
        // POST: api/auth/add-user (Endast för admin)
        [HttpPost("add-user")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddUser([FromBody] RegisterDto dto)
        {
            if (await _context.Users.AnyAsync(u => u.Username == dto.Username))
            {
                return BadRequest(new { message = "Användarnamnet är redan upptaget" });
            }
            
            // Admin kan sätta roll
            var user = new User
            {
                Username = dto.Username,
                PasswordHash = _authService.HashPassword(dto.Password),
                Role = dto.Role ?? "User"
            };
            
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            
            return Ok(new { message = $"Användare {user.Username} skapad med rollen {user.Role}" });
        }
    }
}