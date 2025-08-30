using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TodoApi.Data;
using TodoApi.DTOs;
using TodoApi.Models;

namespace TodoApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TodoController : ControllerBase
    {
        private readonly AppDbContext _context;
        
        public TodoController(AppDbContext context)
        {
            _context = context;
        }
        
        private int GetUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            return int.Parse(userIdClaim?.Value ?? "0");
        }
        
        // GET: api/todo
        [HttpGet]
        public async Task<IActionResult> GetTodos()
        {
            var userId = GetUserId();
            
            // Hämta användarens todos
            var todos = await _context.TodoItems
                .Where(t => t.UserId == userId)
                .Select(t => new 
                {
                    t.Id,
                    t.Title,
                    t.Description,
                    t.IsCompleted,
                    t.CreatedAt
                })
                .ToListAsync();
            
            return Ok(todos);
        }
        
        // GET: api/todo/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetTodo(int id)
        {
            var userId = GetUserId();
            
            var todo = await _context.TodoItems
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
            
            if (todo == null)
            {
                return NotFound(new { message = "Todo hittades inte" });
            }
            
            return Ok(new 
            {
                todo.Id,
                todo.Title,
                todo.Description,
                todo.IsCompleted,
                todo.CreatedAt
            });
        }
        
        // POST: api/todo
        [HttpPost]
        public async Task<IActionResult> CreateTodo([FromBody] TodoDto dto)
        {
            var userId = GetUserId();
            
            // Skapa ny todo
            var todo = new TodoItem
            {
                Title = dto.Title,
                Description = dto.Description ?? "",
                UserId = userId
            };
            
            _context.TodoItems.Add(todo);
            await _context.SaveChangesAsync();
            
            return CreatedAtAction(nameof(GetTodo), new { id = todo.Id }, new
            {
                todo.Id,
                todo.Title,
                todo.Description,
                todo.IsCompleted,
                todo.CreatedAt
            });
        }
        
        // PUT: api/todo/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTodo(int id, [FromBody] TodoUpdateDto dto)
        {
            var userId = GetUserId();
            
            var todo = await _context.TodoItems
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
            
            if (todo == null)
            {
                return NotFound(new { message = "Todo hittades inte" });
            }
            
            // Uppdatera bara de fält som skickats in
            if (dto.Title != null) todo.Title = dto.Title;
            if (dto.Description != null) todo.Description = dto.Description;
            if (dto.IsCompleted.HasValue) todo.IsCompleted = dto.IsCompleted.Value;
            
            await _context.SaveChangesAsync();
            
            return Ok(new 
            {
                todo.Id,
                todo.Title,
                todo.Description,
                todo.IsCompleted,
                todo.CreatedAt
            });
        }
        
        // DELETE: api/todo/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTodo(int id)
        {
            var userId = GetUserId();
            
            var todo = await _context.TodoItems
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
            
            if (todo == null)
            {
                return NotFound(new { message = "Todo hittades inte" });
            }
            
            _context.TodoItems.Remove(todo);
            await _context.SaveChangesAsync();
            
            return Ok(new { message = "Todo raderad" });
        }
    }
}