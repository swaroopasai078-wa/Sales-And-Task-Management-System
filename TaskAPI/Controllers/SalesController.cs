using Microsoft.AspNetCore.Mvc;
using SalesAndTasksManagement.API.Models.SQL;
using SalesAndTasksManagement.API.Services.Interfaces;

namespace SalesAndTasksManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SalesController : ControllerBase
    {
        private readonly ISaleService _service;

        public SalesController(ISaleService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await _service.GetAllAsync());
        }

        [HttpPost]
        public async Task<IActionResult> Create(Sale sale)
        {
            await _service.AddAsync(sale);
            return Ok(sale);
        }
    }
}