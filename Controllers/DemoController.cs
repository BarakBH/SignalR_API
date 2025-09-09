using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using SignalR_API.Data;
using SignalR_API.Hubs;
using SignalR_API.Models;

namespace SignalR_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DemoController : ControllerBase
    {
        private readonly AppDb _db;
        private readonly IHubContext<NotificationsHub> _hub;

        public DemoController(AppDb db, IHubContext<NotificationsHub> hub)
        {
            _db = db;
            _hub = hub;
        }

        // GET api/demo
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DemoRow>>> GetAll()
            => await _db.DemoRows.OrderByDescending(x => x.Id).ToListAsync();

        // POST api/demo
        [HttpPost]
        public async Task<ActionResult<DemoRow>> Create([FromBody] CreateDemoRowDto dto)
        {
            var row = new DemoRow
            {
                Name = string.IsNullOrWhiteSpace(dto.Name) ? Guid.NewGuid().ToString() : dto.Name!,
                UpdatedAt = DateTime.UtcNow
            };

            _db.Add(row);
            await _db.SaveChangesAsync();

            await _hub.Clients.All.SendAsync("newData", new { entity = "DemoRow", id = row.Id, ts = DateTime.UtcNow });

            return CreatedAtAction(nameof(GetById), new { id = row.Id }, row);
        }

        // GET api/demo/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<DemoRow>> GetById(int id)
        {
            var row = await _db.DemoRows.FindAsync(id);
            return row is null ? NotFound() : row;
        }
    }

    public record CreateDemoRowDto(string? Name);
}
