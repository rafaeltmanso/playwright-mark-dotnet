using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MarkApi.Data;
using MarkApi.Middleware;
using MarkApi.Models;

namespace MarkApi.Controllers;

[ApiController]
[Route("tasks")]
public class TasksController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IValidator<CreateTaskRequest> _validator;

    public TasksController(AppDbContext db, IValidator<CreateTaskRequest> validator)
    {
        _db = db;
        _validator = validator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var tasks = await _db.Tasks
            .OrderBy(t => t.CreatedAt)
            .ToListAsync();

        return Ok(tasks);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTaskRequest request)
    {
        var validationResult = await _validator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            return BadRequest(new { error = validationResult.Errors.First().ErrorMessage });
        }

        var exists = await _db.Tasks.AnyAsync(t => t.Name == request.Name);
        if (exists)
        {
            throw new AppException("Task already exists!", 409);
        }

        var task = new TaskItem
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            IsDone = false,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _db.Tasks.Add(task);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetAll), new { id = task.Id }, task);
    }

    [HttpPut("{id}/done")]
    public async Task<IActionResult> ToggleDone(Guid id)
    {
        var task = await _db.Tasks.FindAsync(id);
        if (task is null)
        {
            throw new AppException("Task not found", 404);
        }

        task.IsDone = !task.IsDone;
        task.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return Ok(task);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var task = await _db.Tasks.FindAsync(id);
        if (task is null)
        {
            throw new AppException("Task not found", 404);
        }

        _db.Tasks.Remove(task);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
