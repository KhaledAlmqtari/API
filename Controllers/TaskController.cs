using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApiAssignment.Data;
using WebApiAssignment.DTOs;
using WebApiAssignment.Models;

namespace WebApiAssignment.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // يتطلب توكن JWT صالح لجميع عمليات CRUD
    public class TasksController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TasksController(AppDbContext context)
        {
            _context = context;
        }

        private string? GetCurrentUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier);

        // 1. قراءة جميع مهام المستخدم الحالي (GET: api/tasks)
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var userId = GetCurrentUserId();
            if (userId == null) return Unauthorized();

            var tasks = await _context.TaskItems
                .Where(t => t.UserId == userId)
                .ToListAsync();

            return Ok(tasks);
        }

        // 2. قراءة مهمة واحدة بالمعرف (GET: api/tasks/5)
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var userId = GetCurrentUserId();
            if (userId == null) return Unauthorized();

            var task = await _context.TaskItems
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

            if (task == null) return NotFound(new { message = "المهمة غير موجودة." });

            return Ok(task);
        }

        // 3. إنشاء مهمة جديدة (POST: api/tasks)
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateUpdateTaskDto dto)
        {
            var userId = GetCurrentUserId();
            if (userId == null) return Unauthorized();

            var task = new TaskItem
            {
                Title = dto.Title,
                Description = dto.Description,
                IsCompleted = dto.IsCompleted,
                UserId = userId
            };

            _context.TaskItems.Add(task);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = task.Id }, task);
        }

        // 4. تعديل مهمة موجودة (PUT: api/tasks/5)
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] CreateUpdateTaskDto dto)
        {
            var userId = GetCurrentUserId();
            if (userId == null) return Unauthorized();

            var task = await _context.TaskItems
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

            if (task == null) return NotFound(new { message = "المهمة غير موجودة." });

            task.Title = dto.Title;
            task.Description = dto.Description;
            task.IsCompleted = dto.IsCompleted;

            await _context.SaveChangesAsync();

            return Ok(task);
        }

        // 5. حذف مهمة (DELETE: api/tasks/5)
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = GetCurrentUserId();
            if (userId == null) return Unauthorized();

            var task = await _context.TaskItems
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

            if (task == null) return NotFound(new { message = "المهمة غير موجودة." });

            _context.TaskItems.Remove(task);
            await _context.SaveChangesAsync();

            return Ok(new { message = "تم حذف المهمة بنجاح." });
        }
    }
}