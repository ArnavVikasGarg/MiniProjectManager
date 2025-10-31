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
    [Route("api/[controller]")]
    public class ProjectsController : ControllerBase
    {
        private readonly AppDbContext _db;
        public ProjectsController(AppDbContext db) { _db = db; }

        private Guid GetUserId() => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub")!);

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProjectResponse>>> GetAll()
        {
            var userId = GetUserId();
            var items = await _db.Projects.Where(p => p.OwnerId == userId)
                .OrderByDescending(p => p.CreatedAt)
                .Select(p => new ProjectResponse { Id = p.Id, Title = p.Title, Description = p.Description, CreatedAt = p.CreatedAt })
                .ToListAsync();
            return items;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProjectResponse>> GetOne(Guid id)
        {
            var userId = GetUserId();
            var p = await _db.Projects.FirstOrDefaultAsync(x => x.Id == id && x.OwnerId == userId);
            if (p == null) return NotFound();
            return new ProjectResponse { Id = p.Id, Title = p.Title, Description = p.Description, CreatedAt = p.CreatedAt };
        }

        [HttpPost]
        public async Task<ActionResult<ProjectResponse>> Create(ProjectCreateRequest req)
        {
            var userId = GetUserId();
            var p = new Project { Title = req.Title, Description = req.Description, OwnerId = userId };
            _db.Projects.Add(p);
            await _db.SaveChangesAsync();
            var dto = new ProjectResponse { Id = p.Id, Title = p.Title, Description = p.Description, CreatedAt = p.CreatedAt };
            return CreatedAtAction(nameof(GetOne), new { id = p.Id }, dto);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var userId = GetUserId();
            var p = await _db.Projects.FirstOrDefaultAsync(x => x.Id == id && x.OwnerId == userId);
            if (p == null) return NotFound();
            _db.Projects.Remove(p);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}


