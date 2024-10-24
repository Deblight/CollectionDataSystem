using ApplicationLogSystem.IRepository;
using ApplicationLogSystem.Services.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace APILogSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PollingController : ControllerBase
    {
        private readonly ISystemEventPollingService _pollingService;
        private readonly IPullingRepository _eventRepository;

        public PollingController(ISystemEventPollingService pollingService, IPullingRepository eventRepository)
        {
            _pollingService = pollingService;
            _eventRepository = eventRepository;
        }

        // Start polling for real-time data
        [HttpPost("startpolling")]
        public async Task<IActionResult> StartPolling()
        {
            await _pollingService.StartPollingAsync();
            return Ok("Polling started successfully.");
        }


        // Fetch events between a specific period
        [HttpGet("getEventsByPeriod")]
        public async Task<IActionResult> GetEventsByPeriod([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
        {
            Console.WriteLine($"Received request for events between {startDate} and {endDate}");

            var events = await _eventRepository.GetEventsByPeriodAsync(startDate, endDate);

            if (events == null || !events.Any())
            {
                Console.WriteLine("No events found for the given period.");
                return NotFound("No events found for the given period.");
            }

            Console.WriteLine($"Found {events.Count} events between {startDate} and {endDate}");
            return Ok(events);
        }
    }
}
