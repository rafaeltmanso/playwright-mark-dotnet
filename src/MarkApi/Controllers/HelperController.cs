using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MarkApi.Data;

namespace MarkApi.Controllers;

[ApiController]
[Route("helper")]
public class HelperController : ControllerBase
{
    private readonly AppDbContext _db;

    public HelperController(AppDbContext db)
    {
        _db = db;
    }

    [HttpDelete("tasks")]
    public async Task<IActionResult> DeleteAll()
    {
        _db.Tasks.RemoveRange(await _db.Tasks.ToListAsync());
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("tasks/{name}")]
    public async Task<IActionResult> DeleteByName(string name)
    {
        var tasks = await _db.Tasks
            .Where(t => t.Name == name)
            .ToListAsync();

        _db.Tasks.RemoveRange(tasks);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
