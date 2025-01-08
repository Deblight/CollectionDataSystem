using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using ApplicationLogSystem.Command.ChartConfigurations.CreateChartConfiguration;
using ApplicationLogSystem.Command.ChartConfigurations.UpdateChartConfiguration;
using ApplicationLogSystem.Command.ChartConfigurations.DeleteChartConfiguration;
using ApplicationLogSystem.Command.ChartConfigurations.Interface;
using ApplicationLogSystem.Queries.ChartConfigurations.GetAllChartConfiguration;
using ApplicationLogSystem.Queries.ChartConfigurations.GetChartConfiguration;
using ApplicationLogSystem.Queries.ChartConfigurations.Interface;
using DomainLogSystem.Models;
using System.Collections.Generic;

namespace APILogSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChartConfigurationController : ControllerBase
    {
        private readonly ICreateChartConfigurationHandler _createChartHandler;
        private readonly IGetChartConfigurationHandler _getChartHandler;
        private readonly IGetAllChartConfigurationsHandler _getAllChartsHandler;
        private readonly IUpdateChartConfigurationHandler _updateChartHandler;
        private readonly IDeleteChartConfigurationHandler _deleteChartHandler;

        // Constructor for dependency injection
        public ChartConfigurationController(
            ICreateChartConfigurationHandler createChartHandler,
            IGetChartConfigurationHandler getChartHandler,
            IGetAllChartConfigurationsHandler getAllChartsHandler,
            IUpdateChartConfigurationHandler updateChartHandler,
            IDeleteChartConfigurationHandler deleteChartHandler)
        {
            _createChartHandler = createChartHandler;
            _getChartHandler = getChartHandler;
            _getAllChartsHandler = getAllChartsHandler;
            _updateChartHandler = updateChartHandler;
            _deleteChartHandler = deleteChartHandler;
        }

        // Create a new chart configuration
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateChartConfigurationCommand command)
        {
            // Ensure valid chart type, mode, and title
            if (string.IsNullOrEmpty(command.ChartType) || string.IsNullOrEmpty(command.Title) || string.IsNullOrEmpty(command.Interval))
            {
                return BadRequest("Invalid chart configuration data.");
            }

            var result = await _createChartHandler.Handle(command);
            if (result == 0) return BadRequest("Failed to create chart configuration.");
            return Ok(result);
        }

        // Get a specific chart configuration by ID
        [HttpGet("{chartConfigurationId}")]
        public async Task<IActionResult> Get(int chartConfigurationId)
        {
            var command = new GetChartConfigurationCommand(chartConfigurationId);
            var chartConfig = await _getChartHandler.Handle(command);
            if (chartConfig == null) return NotFound();
            return Ok(chartConfig);
        }

        // Get all chart configurations for a specific user by user ID
        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetAll(int userId)
        {
            var command = new GetAllChartConfigurationsCommand(userId);
            var chartConfigs = await _getAllChartsHandler.Handle(command);

            // Return an empty list if no chart configurations are found
            if (chartConfigs == null || chartConfigs.Count == 0)
            {
                return Ok(new List<ChartConfiguration>()); // Return an empty list instead of NotFound
            }

            return Ok(chartConfigs); // Return the chart configurations if found
        }

        // Update a chart configuration by ID
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateChartConfigurationCommand command)
        {
            if (id != command.ChartConfigurationId)
            {
                return BadRequest("ChartConfiguration ID mismatch.");
            }

            var result = await _updateChartHandler.Handle(command);
            if (result)
            {
                return NoContent(); // Success
            }

            return StatusCode(500, "An error occurred while updating the chart configuration.");
        }

        // Delete a chart configuration by ID
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _deleteChartHandler.Handle(new DeleteChartConfigurationCommand(id));
            if (result)
            {
                return NoContent(); // Successfully deleted
            }

            return StatusCode(500, "An error occurred while deleting the chart configuration.");
        }
    }
}
