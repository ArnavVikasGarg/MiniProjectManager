using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniProjectManager.Api.Data;
using MiniProjectManager.Api.DTOs;
using MiniProjectManager.Api.Models;

namespace MiniProjectManager.Api.Controllers
{
    [ApiController]
    [Authorize]
    public class TasksController : ControllerBase
    {
        private readonly AppDbContext _db;
        public TasksController(AppDbContext db) { _db = db; }

        private Guid GetUserId() => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub")!);

        [HttpPost("api/projects/{projectId}/tasks")]
        public async Task<ActionResult<TaskResponse>> Create(Guid projectId, TaskCreateRequest req)
        {
            var userId = GetUserId();
            var project = await _db.Projects.FirstOrDefaultAsync(p => p.Id == projectId && p.OwnerId == userId);
            if (project == null) return NotFound();
            var task = new TaskItem { ProjectId = project.Id, Title = req.Title, DueDate = req.DueDate };
            _db.Tasks.Add(task);
            await _db.SaveChangesAsync();
            return new TaskResponse { Id = task.Id, Title = task.Title, DueDate = task.DueDate, IsCompleted = task.IsCompleted, ProjectId = task.ProjectId };
        }

        [HttpPut("api/tasks/{taskId}")]
        public async Task<ActionResult<TaskResponse>> Update(Guid taskId, TaskUpdateRequest req)
        {
            var userId = GetUserId();
            var task = await _db.Tasks.Include(t => t.Project)
                .FirstOrDefaultAsync(t => t.Id == taskId && t.Project!.OwnerId == userId);
            if (task == null) return NotFound();
            task.Title = req.Title;
            task.DueDate = req.DueDate;
            task.IsCompleted = req.IsCompleted;
            await _db.SaveChangesAsync();
            return new TaskResponse { Id = task.Id, Title = task.Title, DueDate = task.DueDate, IsCompleted = task.IsCompleted, ProjectId = task.ProjectId };
        }

        [HttpDelete("api/tasks/{taskId}")]
        public async Task<IActionResult> Delete(Guid taskId)
        {
            var userId = GetUserId();
            var task = await _db.Tasks.Include(t => t.Project)
                .FirstOrDefaultAsync(t => t.Id == taskId && t.Project!.OwnerId == userId);
            if (task == null) return NotFound();
            _db.Tasks.Remove(task);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}


