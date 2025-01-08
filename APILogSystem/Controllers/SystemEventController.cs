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
using ApplicationLogSystem.Services.ServiceModel;
using InfrastructureLogSystem.SignalR;
using Microsoft.AspNetCore.SignalR;
using ApplicationLogSystem.Services;

namespace WebApiLogSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SystemEventController : ControllerBase
    {
        private readonly ILiveEventService _liveEventService;
        private readonly ISystemEventHandler _systemEventHandler;
        private readonly ISystemEventQuery _systemEventQuery;
        private readonly ISystemEventServiceApplication _systemEventService;
        private readonly IFlexibelDateHandler _flexibelDateHandler;
        private readonly ISystemEventRepository _repository;
        private readonly IAPIIDGetService _apiIdGetService;


        public SystemEventController(
            IAPIIDGetService apiIdGetService,
            ISystemEventRepository repository,
            ISystemEventHandler systemEventHandler,
            ISystemEventQuery systemEventQuery,
            ISystemEventServiceApplication systemEventService,
            IFlexibelDateHandler flexibelDateHandler,
            ILiveEventService liveEventService) // Inject the service here

        {
            _flexibelDateHandler = flexibelDateHandler;
            _systemEventHandler = systemEventHandler;
            _systemEventQuery = systemEventQuery;
            _systemEventService = systemEventService;
            _repository = repository;
            _apiIdGetService = apiIdGetService;
            _liveEventService = liveEventService;
        }

        [HttpGet("GetDataGridView")]
        public async Task<IActionResult> GetByCreatedDateRange(
      [FromQuery] DateTime? StartDate,
      [FromQuery] DateTime? EndDate,
      [FromQuery] int? apiEndpointId = null)
        {
            try
            {
                // Sæt default-værdier, hvis de ikke er angivet
                var start = StartDate ?? DateTime.MinValue;
                var end = EndDate ?? DateTime.MaxValue;

                // Kald query-laget
                var events = await _systemEventQuery.GetByCreatedDateRangeAsync(start, end, apiEndpointId);

                return Ok(events);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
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
        public async Task<IActionResult> GetAllSystemEvents(
     [FromQuery] DateTime? StartDate,
     [FromQuery] DateTime? EndDate,
     [FromQuery] bool useLocalDate = false) // Ny parameter til at vælge dato
        {
            try
            {
                var startDate = StartDate ?? DateTime.MinValue;
                var endDate = EndDate ?? DateTime.MaxValue;

                var systemEvents = await _systemEventQuery.GetAllAsync();
                var filteredSystemEvents = systemEvents
                    .Where(se => useLocalDate
                        ? se.CreatedDateLocal >= startDate && se.CreatedDateLocal <= endDate
                        : se.CreatedDate >= startDate && se.CreatedDate <= endDate)
                    .ToList();

                return Ok(filteredSystemEvents);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }

        [HttpGet("GetHistoricalEvents")]
        public async Task<IActionResult> GetHistoricalEvents(
            [FromQuery] int intervalMinutes,
            [FromQuery] DateTime? startDate,
            [FromQuery] DateTime? endDate,
            [FromQuery] int? apiEndpointId = null)
        {
            try
            {
                // Hvis startDate eller endDate ikke er angivet, sæt dem dynamisk
                endDate ??= DateTime.Now;
                startDate ??= endDate.Value.AddMinutes(-intervalMinutes * 10); // Default til 10 intervaller tilbage

                var historicalEvents = await _systemEventService.GetHistoricalEventsAsync(
                    startDate.Value, endDate.Value, intervalMinutes, apiEndpointId);

                return Ok(historicalEvents);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }





        // NEW: GET events for graph display by time range
        [HttpGet("GetGraphDataByTimeRange")]
        public async Task<IActionResult> GetGraphDataByTimeRange(
     [FromQuery] DateTime? startTime,
     [FromQuery] DateTime? endTime,
     [FromQuery] int? apiEndpointId = null,
     [FromQuery] bool useLocalDate = false) // Ny parameter til at vælge dato
        {
            try
            {
                if (startTime == null || endTime == null)
                {
                    return BadRequest("Start time and end time must be provided.");
                }

                var events = await _systemEventQuery.GetEventsByTimeRangeAsync(startTime.Value, endTime.Value, apiEndpointId, useLocalDate);

                if (events == null || !events.Any())
                {
                    return NotFound("No events found in the specified time range.");
                }

                return Ok(events);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }
        [HttpPost("TestSignalR")]
        public async Task<IActionResult> TestSignalR()
        {
            var testEvent = new SystemSignalRDTO
            {
                IntervalStart = DateTime.UtcNow,
                Type = 1,
                Count = 42,
                ApiEndpointId = 1,
                SystemConnectorName = "TestConnector"
            };

            // Brug IHubContext til at sende beskeden via SignalR
            var hubContext = HttpContext.RequestServices.GetService<IHubContext<LogHub>>();
            await hubContext.Clients.All.SendAsync("ReceiveSystemEventDTOUpdate", testEvent);

            return Ok("SignalR test message sent.");
        }


        [HttpGet("FlexibelDate")]
        public async Task<IActionResult> GetEvents(
    [FromQuery] DateTime startDate,
    [FromQuery] DateTime endDate,
    [FromQuery] bool useCreatedDateLocal,
    [FromQuery] int? apiEndpointId = null)
        {
            try
            {
                // Valider, at startdato er før slutdato
                if (startDate > endDate)
                {
                    return BadRequest("Start date must be earlier than end date.");
                }

                // Valider apiEndpointId, hvis angivet
                if (apiEndpointId.HasValue)
                {
                    var endpoints = await _flexibelDateHandler.GetApiEndpointsAsync();
                    if (!endpoints.Any(e => e.ApiEndpointId == apiEndpointId))
                    {
                        return BadRequest("Invalid apiEndpointId. Not found in the available API-endpoints.");
                    }
                }

                // Hent events baseret på parametrene
                var events = await _flexibelDateHandler.GetEventsAsync(startDate, endDate, useCreatedDateLocal, apiEndpointId);

                return Ok(new
                {
                    Events = events
                });
            }
            catch (Exception ex)
            {
                // Returner en generisk serverfejl, hvis noget går galt
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }






        [HttpGet("GetApiEndpoints")]
        public IActionResult GetApiEndpoints()
        {
            try
            {
                var endpoints = _apiIdGetService.GetCachedApiEndpoints();
                return Ok(endpoints);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }



       

    }
}
