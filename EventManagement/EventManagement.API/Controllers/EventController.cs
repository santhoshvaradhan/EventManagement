using Microsoft.AspNetCore.Mvc;
using EventManagement.Services.Contract;
using EventManagement.Entities;
using System.Data.Common;
using EventManagement.Services.Dtos;

namespace EventManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EventController : ControllerBase
    {


        private readonly ILogger<EventController> _logger;
        private readonly IEventService _eventService;

        public EventController(ILogger<EventController> logger, IEventService eventService)
        {
            _logger = logger;
            _eventService = eventService;
        }

        [HttpGet(Name = "AllEvents")]
        public async Task<IActionResult> GetAllEventsAsync(CancellationToken ct)
        {
            try
            {
                var Events = await _eventService.GetAllEventAsync(ct);
                return Ok(Events);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        [HttpGet("{id:Guid}")]
        public async Task<IActionResult> GetEventAsync(Guid id, CancellationToken ct)
        {
            try
            {
                var @event = await _eventService.GetEventByIdAsync(id, ct);
                return Ok(@event);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        [HttpDelete("{id:Guid}")]
        public async Task<IActionResult> DeleteEventAsync(Guid id, CancellationToken ct)
        {
            try
            {
                var isDeleted = await _eventService.DeleteEventAsync(id, ct);
                return isDeleted ? NoContent() : BadRequest();
            }
            catch (Exception ex)
            {
                throw;

            }
        }

        [HttpPut("{id:Guid}")]
        public async Task<IActionResult> UpdateEventAsync(Guid id, Event @event, CancellationToken ct)
        {
            try
            {
                return await _eventService.UpdateEventAsync(id, @event, ct) ? Ok() : BadRequest();
            }
            catch (DbException ex)
            {
                throw;
            }
        }

        [HttpPost(Name = "CreateEvent")]
        public async Task<IActionResult> CreateEventAsync(CreateEventDto dto, CancellationToken ct)
        {
            try
            {
                return await _eventService.CreateEventAsync(dto, ct) ? Ok() : BadRequest();
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
