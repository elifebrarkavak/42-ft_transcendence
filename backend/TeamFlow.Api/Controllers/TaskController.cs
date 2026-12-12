using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TeamFlow.Api.Data;
using TeamFlow.Api.Domain;
using TeamFlow.Api.Dtos;
using Microsoft.EntityFrameworkCore;

namespace TeamFlow.Api.Controllers;

[ApiController]
[Authorize] // login zorunlu; yoksa 401 UNAUTHENTICATED
[Route("api/tasks")]
public class TaskController : ControllerBase
{
    private readonly AppDbContext _db;

    public TaskController(AppDbContext db)
    {
        _db = db;
    }
    //private static readonly List<TaskItem> Tasks = new(); //veri bellekte tutuluyor
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateTaskRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return BadRequest(new
            {
                status = 400,
                code = "VALIDATION_ERROR",
                errors = new
                {
                    title = new[] { "REQUIRED" }
                }
            });
        }

        var task = new TaskItem
        {
            Title = request.Title.Trim()
        };
        _db.Tasks.Add(task);
        await _db.SaveChangesAsync();
        //Tasks.Add(task);

        // Görev bilgilerini cevap olarak gönderiyoruz.
        // return Ok(new
        // {
        //     id = task.Id,
        //     title = task.Title,
        //     status = task.Status,
        //     createdAt = task.CreatedAt
        // });
    return CreatedAtAction(
    nameof(GetById),
    new { id = task.Id },
    new
    {
        id = task.Id,
        title = task.Title,
        status = task.Status,
        createdAt = task.CreatedAt,
        version = task.Version
    });
    }


    private const int MaxPageSize = 100;

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var errors = new Dictionary<string, string[]>();
        if (page < 1)
            errors["page"] = new[] { "MIN_1" };
        if (pageSize < 1 || pageSize > MaxPageSize)
            errors["pageSize"] = new[] { "RANGE_1_100" };
        if (errors.Count > 0)
        {
            return BadRequest(new
            {
                status = 400,
                code = "VALIDATION_ERROR",
                errors
            });
        }

        var query = _db.Tasks.AsNoTracking();

        var totalCount = await query.CountAsync();
        var items = await query
            .OrderByDescending(item => item.CreatedAt)
            .ThenBy(item => item.Id) // aynı CreatedAt'te sıra sabit kalsın
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(item => new
            {
                id = item.Id,
                title = item.Title,
                status = item.Status,
                createdAt = item.CreatedAt,
                version = item.Version
            })
            .ToListAsync();

        return Ok(new { items, page, pageSize, totalCount });
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById([FromRoute] Guid id)
    {
        var task = await _db.Tasks
            .AsNoTracking()
            .Where(item => item.Id == id)
            .Select(item => new
            {
                id = item.Id,
                title = item.Title,
                status = item.Status,
                createdAt = item.CreatedAt,
                version = item.Version
            })
            .FirstOrDefaultAsync();

        if(task is null)
        {
            return NotFound(new
            {
                status = 404,
                code = "TASK_NOT_FOUND"
            });
        }
        return Ok(task);
    }

    [HttpPatch("{id:guid}")]
    public async Task<IActionResult> Update(
        [FromRoute] Guid id,
        [FromBody] UpdateTaskRequest request)
    {
        var errors = new Dictionary<string, string[]>();
        if(string.IsNullOrWhiteSpace(request.Title))
            errors["title"] = new[] { "REQUIRED" };
        if(request.Version is null)
            errors["version"] = new[] { "REQUIRED" };
        if(errors.Count > 0)
        {
            return BadRequest(new
            {
                status = 400,
                code = "VALIDATION_ERROR",
                errors
            });
        }
        var task = await _db.Tasks
            .FirstOrDefaultAsync(item => item.Id == id);

        if(task is null)
        {
            return NotFound(new
            {
                status = 404,
                code = "TASK_NOT_FOUND"
            });
        }

        _db.Entry(task).Property(item => item.Version).OriginalValue = request.Version!.Value;
        task.Title = request.Title!.Trim();

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return Conflict(new
            {
                status = 409,
                code = "CONCURRENCY_CONFLICT"
            });
        }

        return Ok(new
        {
            id = task.Id,
            title = task.Title,
            status = task.Status,
            createdAt = task.CreatedAt,
            version = task.Version
        });
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete([FromRoute] Guid id)
    {
        var deletedCount = await _db.Tasks
            .Where(item => item.Id == id)
            .ExecuteDeleteAsync();

        if(deletedCount == 0)
        {
            return NotFound(new
            {
                status = 404,
                code = "TASK_NOT_FOUND"
            });
        }
        return NoContent();
    }
}
