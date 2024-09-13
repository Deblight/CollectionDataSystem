using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using ApplicationLogSystem.IRepository;
using DomainLogSystem.Models;
using ApplicationLogSystem.Services.Interface;
using ApplicationLogSystem.Services;

namespace APILogSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LogFromDatabaseController : ControllerBase
    {
        private readonly ILogRepository _logRepository;
        private readonly IErrorandWarningLoggingService _errorLoggingService;

        public LogFromDatabaseController(ILogRepository logRepository, IErrorandWarningLoggingService errorLoggingService)
        {
            _logRepository = logRepository;
            _errorLoggingService = errorLoggingService;
        }

        // GET api/LogFromDatabase
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Log>>> Get([FromQuery] DateTime? StartDate, [FromQuery] DateTime? EndDate)
        {
            try
            {
                // Hvis StartDate og EndDate ikke er angivet, sæt dem til fornuftige standarder
                var startDate = StartDate ?? DateTime.MinValue;
                var endDate = EndDate ?? DateTime.MaxValue;

                // Hent og filtrer logs fra databasen baseret på CreatedDate
                var logs = await _logRepository.GetAllAsync();
                var filteredLogs = logs
                    .Where(log => log.CreatedDate >= startDate && log.CreatedDate <= endDate)
                    .ToList();

                return Ok(filteredLogs);
            }
            catch (Exception ex)
            {
                // Log fejl og returner en serverfejl
                await _errorLoggingService.LogErrorAsync(ex, "GetLogs");
                return StatusCode(500, "An error occurred while retrieving logs.");
            }
        }

        // GET api/GetLogFromDatabase/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Log>> Get(int id)
        {
            try
            {
                // Hent en specifik log baseret på ID
                var log = await _logRepository.GetByIdAsync(id);
                if (log == null)
                {
                    var ex = new ArgumentException($"Log with ID {id} does not exist.");
                    await _errorLoggingService.LogErrorAsync(ex, "GetLogById");
                    return NotFound(ex.Message);
                }
                return Ok(log);
            }
            catch (Exception ex)
            {
                // Log fejl og returner en serverfejl
                await _errorLoggingService.LogErrorAsync(ex, "GetLogById");
                return StatusCode(500, "An error occurred while retrieving the log.");
            }
        }

        // POST api/GetLogFromDatabase/fetch
        [HttpPost("fetch")]
        public async Task<ActionResult<IEnumerable<Log>>> FetchLogsFromApi([FromBody] string apiUrl)
        {
            try
            {
                // Hent logs fra eksternt API og gem dem i databasen
                var logs = await _logRepository.FetchLogsFromApiAsync(apiUrl);
                return Ok(logs);
            }
            catch (Exception ex)
            {
                // Log fejl og returner en serverfejl
                await _errorLoggingService.LogErrorAsync(ex, "FetchLogsFromApi");
                return StatusCode(500, "An error occurred while fetching logs from the API.");
            }
        }
    }
}
