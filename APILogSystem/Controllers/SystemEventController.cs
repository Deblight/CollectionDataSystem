using ApplicationLogSystem.Command.SystemEvents.Interface;
using ApplicationLogSystem.Command.SystemEvents.SystemEventCommands;
using ApplicationLogSystem.Queries.SystemEvents.Interface;
using DomainLogSystem.Models;
using InfrastructureLogSystem.SignalR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace WebApiLogSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SystemEventController : ControllerBase
    {
        private readonly ISystemEventHandler _systemEventHandler;
        private readonly ISystemEventQuery _systemEventQuery;

        public SystemEventController(
            ISystemEventHandler systemEventHandler,
            ISystemEventQuery systemEventQuery)
        {
            _systemEventHandler = systemEventHandler;
            _systemEventQuery = systemEventQuery;
        }

        // POST: api/SystemEvent/Create
        [HttpPost("Create")]
        public async Task<IActionResult> CreateSystemEvent([FromBody] SystemEventCommand command)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var systemEventId = await _systemEventHandler.CreateAsync(command);
            return CreatedAtAction(nameof(GetSystemEventById), new { id = systemEventId }, null);
        }

        // PUT: api/SystemEvent/Update/5
        [HttpPut("Update/{id}")]
        public async Task<IActionResult> UpdateSystemEvent(int id, [FromBody] SystemEventCommand command)
        {
            if (!ModelState.IsValid || command.SystemEventId != id)
            {
                return BadRequest("Invalid data provided");
            }

            var result = await _systemEventHandler.UpdateAsync(command);
            if (!result)
            {
                return NotFound();
            }

            return NoContent();
        }

        // DELETE: api/SystemEvent/Delete/5
        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> DeleteSystemEvent(int id)
        {
            var result = await _systemEventHandler.DeleteAsync(id);
            if (!result)
            {
                return NotFound();
            }

            return NoContent();
        }

        // GET: api/SystemEvent/Get/5
        [HttpGet("Get/{id}")]
        public async Task<IActionResult> GetSystemEventById(int id)
        {
            var systemEvent = await _systemEventQuery.GetByIdAsync(id);
            if (systemEvent == null)
            {
                return NotFound();
            }

            return Ok(systemEvent);
        }

        // GET: api/SystemEvent/GetAll
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAllSystemEvents([FromQuery] DateTime? StartDate, [FromQuery] DateTime? EndDate)
        {
            try
            {
                // Set default date values if not provided
                var startDate = StartDate ?? DateTime.MinValue;
                var endDate = EndDate ?? DateTime.MaxValue;

                // Fetch and filter system events by CreatedDate
                var systemEvents = await _systemEventQuery.GetAllAsync();
                var filteredSystemEvents = systemEvents
                    .Where(se => se.CreatedDate >= startDate && se.CreatedDate <= endDate)
                    .ToList();

                return Ok(filteredSystemEvents);
            }
            catch (Exception ex)
            {
                // Handle and log exceptions here if necessary
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }
        [HttpPost("api/test/signalr")]
        public async Task<IActionResult> TestSignalR([FromServices] IHubContext<LogHub> hubContext)
        {
            await hubContext.Clients.All.SendAsync("ReceiveSystemEventUpdate", new SystemEvent
            {
                SystemEventId = 9999,
                Title = "Test Event",
                CreatedDate = DateTime.UtcNow,
                Source = "Manual",
                ReferenceId = 123,
                ApiEndpointId = 1,
                Type = SystemEvent.SystemEventCategory.Event
            });

            return Ok("SignalR notification sent.");
        }

    }
}
