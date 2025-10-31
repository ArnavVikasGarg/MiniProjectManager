using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniProjectManager.Api.Data;
using MiniProjectManager.Api.Services.Scheduling;

namespace MiniProjectManager.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/v1/projects/{projectId}/[controller]")]
    public class ScheduleController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly SmartScheduler _scheduler;
        public ScheduleController(AppDbContext db)
        {
            _db = db;
            _scheduler = new SmartScheduler();
        }

        public class ScheduleRequestTask
        {
            public string Title { get; set; } = string.Empty;
            public int EstimatedHours { get; set; }
            public DateTime? DueDate { get; set; }
            public List<string> Dependencies { get; set; } = new();
        }
        public class ScheduleRequest { public List<ScheduleRequestTask> Tasks { get; set; } = new(); }
        public record ScheduleResponse(List<string> RecommendedOrder);

        private Guid GetUserId() => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub")!);

        [HttpPost]
        public async Task<ActionResult<ScheduleResponse>> Post(Guid projectId, [FromBody] ScheduleRequest request)
        {
            var userId = GetUserId();
            var project = await _db.Projects.FirstOrDefaultAsync(p => p.Id == projectId && p.OwnerId == userId);
            if (project == null) return NotFound();

            var inputs = request.Tasks.Select(t => new TaskInput(t.Title, t.EstimatedHours, t.DueDate, t.Dependencies)).ToList();
            var order = _scheduler.RecommendOrder(inputs).ToList();
            return new ScheduleResponse(order);
        }
    }
}


