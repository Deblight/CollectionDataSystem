using ApplicationLogSystem.Command.SystemConnectors.Interface;
using ApplicationLogSystem.Command.SystemConnectors.SystemConnectorCommand;
using ApplicationLogSystem.Queries.SystemConnector.Interface;
using ApplicationLogSystem.Services.Interface;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace WebApiLogSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SystemConnectorController : ControllerBase
    {
        private readonly ISystemConnectorHandler _systemConnectorHandler;
        private readonly ISystemConnectorQuery _systemConnectorQuery;
        private readonly ISystemConnectorService _systemConnectorService;
        private readonly ILogger<SystemConnectorController> _logger;

        public SystemConnectorController(
            ISystemConnectorHandler systemConnectorHandler,
            ISystemConnectorQuery systemConnectorQuery,
            ISystemConnectorService systemConnectorService,
            ILogger<SystemConnectorController> logger) // Add the logger
        {
            _systemConnectorHandler = systemConnectorHandler;
            _systemConnectorQuery = systemConnectorQuery;
            _systemConnectorService = systemConnectorService;
            _logger = logger; // Initialize the logger
        }


        // POST: api/SystemConnector/Create
        [HttpPost("Create")]
        public async Task<IActionResult> CreateSystemConnector([FromBody] SystemConnectorDetailsCommand command)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state for CreateSystemConnector.");
                return BadRequest(ModelState);
            }

            try
            {
                var systemId = await _systemConnectorHandler.CreateAsync(command);
                return CreatedAtAction(nameof(GetSystemConnectorById), new { id = systemId }, null);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogError(ex, "Error creating system connector.");
                return BadRequest($"Error creating system connector: {ex.Message}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled error while creating system connector.");
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // PUT: api/SystemConnector/Update/5
        [HttpPut("Update/{id}")]
        public async Task<IActionResult> UpdateSystemConnector(int id, [FromBody] SystemConnectorDetailsCommand command)
        {
            if (!ModelState.IsValid || command.SystemId != id)
            {
                return BadRequest("Invalid data provided");
            }

            try
            {
                var result = await _systemConnectorHandler.UpdateAsync(command);
                if (!result)
                {
                    return NotFound();
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error updating system connector: {ex.Message}");
            }
        }

        // DELETE: api/SystemConnector/Delete/5
        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> DeleteSystemConnector(int id)
        {
            try
            {
                var result = await _systemConnectorHandler.DeleteAsync(id);
                if (!result)
                {
                    return NotFound();
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error deleting system connector: {ex.Message}");
            }
        }

        // GET: api/SystemConnector/Get/5
        [HttpGet("Get/{id}")]
        public async Task<IActionResult> GetSystemConnectorById(int id)
        {
            try
            {
                var systemConnector = await _systemConnectorQuery.GetByIdAsync(id);
                if (systemConnector == null)
                {
                    return NotFound();
                }

                return Ok(systemConnector);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error retrieving system connector: {ex.Message}");
            }
        }

        // GET: api/SystemConnector/GetAll
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAllSystemConnectors()
        {
            try
            {
                var systemConnectors = await _systemConnectorQuery.GetAllAsync();
                return Ok(systemConnectors);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error retrieving system connectors: {ex.Message}");
            }
        }

        // POST: api/SystemConnector/Authenticate
        [HttpPost("Authenticate")]
        public async Task<IActionResult> Authenticate([FromBody] SystemConnectorDetailsCommand command)
        {
            try
            {
                var token = await _systemConnectorService.AuthenticateAsync(command.ApiEndpoint, command.Authentication);
                return Ok(new { Token = token });
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Failed to authenticate with the external system.");
                return StatusCode(502, $"Failed to authenticate with the external system: {ex.Message}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled error during authentication.");
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // GET: api/SystemConnector/GetData
        [HttpGet("GetData")]
        public async Task<IActionResult> GetData(string apiEndpoint, string token)
        {
            try
            {
                var data = await _systemConnectorService.GetDataAsync(apiEndpoint, token);
                return Ok(data);
            }
            catch (HttpRequestException ex)
            {
                return StatusCode(500, $"Failed to fetch data from the external system: {ex.Message}");
            }
        }

        // POST: api/SystemConnector/RenewToken
        [HttpPost("RenewToken")]
        public async Task<IActionResult> RenewToken(string apiEndpoint, string token)
        {
            try
            {
                var newToken = await _systemConnectorService.RenewTokenAsync(apiEndpoint, token);
                return Ok(new { Token = newToken.AccessToken });
            }
            catch (HttpRequestException ex)
            {
                return StatusCode(500, $"Failed to renew token: {ex.Message}");
            }
        }

        // POST: api/SystemConnector/FetchAndStoreLogs
        [HttpPost("FetchAndStoreLogs")]
        public async Task<IActionResult> FetchAndStoreLogs([FromBody] List<int> systemConnectorIds)
        {
            if (systemConnectorIds == null || systemConnectorIds.Count == 0)
            {
                return BadRequest("No SystemConnector IDs provided.");
            }

            try
            {
                await _systemConnectorService.FetchAndStoreLogsAsync(systemConnectorIds);
                return Ok("Logs fetched and stored successfully for the specified connectors.");
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Invalid SystemConnector IDs: {SystemConnectorIds}", systemConnectorIds);
                return BadRequest($"Invalid SystemConnector IDs: {ex.Message}");
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Failed to fetch logs from the external system for provided SystemConnector IDs.");
                return StatusCode(502, $"Failed to fetch logs from the external system: {ex.Message}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled error during fetching and storing logs for SystemConnector IDs.");
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // POST: api/SystemConnector/FetchAndStoreLogs/{id}
        [HttpPost("FetchAndStoreLogs/{id}")]
        public async Task<IActionResult> FetchAndStoreLogs(int id)
        {
            try
            {
                await _systemConnectorService.FetchAndStoreLogsAsync(id);
                return Ok("Logs fetched and stored successfully.");
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Invalid SystemConnector ID: {SystemConnectorId}", id);
                return BadRequest($"Invalid SystemConnector ID: {ex.Message}");
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Failed to fetch logs from the external system for SystemConnector ID: {SystemConnectorId}", id);
                return StatusCode(502, $"Failed to fetch logs from the external system: {ex.Message}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled error during fetching and storing logs for SystemConnector ID: {SystemConnectorId}", id);
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

    }
}
