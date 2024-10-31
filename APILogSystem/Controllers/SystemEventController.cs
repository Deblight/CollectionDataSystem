using ApplicationLogSystem.Command.SystemEvents.Interface;
using ApplicationLogSystem.Command.SystemEvents.SystemEventCommands;
using ApplicationLogSystem.Queries.SystemEvents.Interface;
using ApplicationLogSystem.Services.Interface;
using DomainLogSystem.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace WebApiLogSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SystemEventController : ControllerBase
    {
        private readonly ISystemEventHandler _systemEventHandler;
        private readonly ISystemEventQuery _systemEventQuery;
        private readonly ISystemEventServiceApplication _systemEventService;

        public SystemEventController(
            ISystemEventHandler systemEventHandler,
            ISystemEventQuery systemEventQuery,
            ISystemEventServiceApplication systemEventService) // Inject the service here
        {
            _systemEventHandler = systemEventHandler;
            _systemEventQuery = systemEventQuery;
            _systemEventService = systemEventService;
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
                var startDate = StartDate ?? DateTime.MinValue;
                var endDate = EndDate ?? DateTime.MaxValue;

                var systemEvents = await _systemEventQuery.GetAllAsync();
                var filteredSystemEvents = systemEvents
                    .Where(se => se.CreatedDate >= startDate && se.CreatedDate <= endDate)
                    .ToList();

                return Ok(filteredSystemEvents);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }

        // NEW: GET historical events by interval
        [HttpGet("GetHistoricalEvents")]
        public async Task<IActionResult> GetHistoricalEvents(
    [FromQuery] DateTime? endTime,  // Nullable DateTime
    [FromQuery] int intervalMinutes,
    [FromQuery] int? apiEndpointId = null)
        {
            try
            {
                endTime ??= DateTime.UtcNow; // Brug nuværende tid, hvis endTime er null

                var historicalEvents = await _systemEventService.GetHistoricalEventsAsync(
                    endTime.Value, intervalMinutes, apiEndpointId);

                return Ok(historicalEvents);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }



    }
}
