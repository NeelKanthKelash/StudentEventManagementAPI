using CCp.DTOs;
using CCp.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CCp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EventsController : ControllerBase
    {
        private readonly IEventService _service;
        public EventsController(IEventService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _service.GetAllEventsAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var ev = await _service.GetEventByIdAsync(id);
            if (ev == null) return NotFound();
            return Ok(ev);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateEventDTO dto) => Ok(await _service.CreateEventAsync(dto));

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateEventDTO dto)
        {
            var ev = await _service.UpdateEventAsync(id, dto);
            if (ev == null) return NotFound();
            return Ok(ev);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _service.DeleteEventAsync(id);
            if (!success) return NotFound();
            return NoContent();
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string query) => Ok(await _service.SearchEventsAsync(query));

        [HttpGet("filter")]
        public async Task<IActionResult> Filter([FromQuery] string sort) => Ok(await _service.FilterEventsAsync(sort));
    }
}
