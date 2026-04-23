using Microsoft.AspNetCore.Mvc;
using SalesAndTasksManagement.API.Data;
using SalesAndTasksManagement.API.Models.SQL;

namespace SalesAndTasksManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ScheduleController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ScheduleController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Get()
        {
            var data = _context.Schedules.ToList();
            return Ok(data);
        }

        [HttpPost]
        public async Task<IActionResult> Create(ScheduleItem item)
        {
            _context.Schedules.Add(item);
            await _context.SaveChangesAsync();
            return Ok(item);
        }
    }
}