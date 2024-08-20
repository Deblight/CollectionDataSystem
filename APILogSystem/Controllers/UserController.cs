using Microsoft.AspNetCore.Mvc;
using ApplicationLogSystem.Command.Users.CreateUser;
using ApplicationLogSystem.Command.Users.UpdateUser;
using ApplicationLogSystem.Command.Users.DeleteUser;
using ApplicationLogSystem.Command.Users.Interface;
using ApplicationLogSystem.Queries.Users.GetAllUsers;
using ApplicationLogSystem.Queries.Users.GetUser;
using ApplicationLogSystem.Queries.Users.Interface;
using ApplicationLogSystem.Queries.Users.GetUserTIme;
using DomainLogSystem.Models;
using ApplicationLogSystem.Services.Interface;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace APILogSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly ICreateUserHandler _createUserHandler;
        private readonly IUpdateUserHandler _updateUserHandler;
        private readonly IDeleteUserHandler _deleteUserHandler;
        private readonly IGetAllUsersHandler _getAllUsersHandler;
        private readonly IGetUserHandler _getUserHandler;
        private readonly IGetUserCreationStatisticsHandler _getUserCreationStatisticsHandler;
        private readonly IErrorLoggingService _errorLoggingService;

        public UserController(ICreateUserHandler createUserHandler,
                              IUpdateUserHandler updateUserHandler,
                              IDeleteUserHandler deleteUserHandler,
                              IGetAllUsersHandler getAllUsersHandler,
                              IGetUserHandler getUserHandler,
                              IGetUserCreationStatisticsHandler getUserCreationStatisticsHandler,
                              IErrorLoggingService errorLoggingService)
        {
            _createUserHandler = createUserHandler;
            _updateUserHandler = updateUserHandler;
            _deleteUserHandler = deleteUserHandler;
            _getAllUsersHandler = getAllUsersHandler;
            _getUserHandler = getUserHandler;
            _getUserCreationStatisticsHandler = getUserCreationStatisticsHandler;
            _errorLoggingService = errorLoggingService;
        }

        // GET: api/User/GetAll
        [HttpGet("GetAll")]
        public ActionResult<IEnumerable<User>> GetUsers()
        {
            try
            {
                var query = new GetAllUsersQuery();
                var users = _getAllUsersHandler.Handle(query);
                return Ok(users);
            }
            catch (Exception ex)
            {
                // Log fejl her, hvis den ikke allerede er logget
                _errorLoggingService.LogErrorAsync(ex, "UserController:GetUsers").Wait();
                return StatusCode(500, "An error occurred while fetching users.");
            }
        }

        // GET: api/User/Get/5
        [HttpGet("Get/{id}")]
        public ActionResult<User> GetUser(int id)
        {
            try
            {
                var query = new GetUserByIdQuery { UserId = id };
                var user = _getUserHandler.Handle(query);
                if (user == null)
                {
                    return NotFound();
                }
                return Ok(user);
            }
            catch (ArgumentException ex)
            {
                // Håndter valideringsfejl uden at logge igen
                return BadRequest(new { Message = ex.Message });
            }
            catch (Exception ex)
            {
                // Log alle andre fejl
                _errorLoggingService.LogErrorAsync(ex, "UserController:GetUser").Wait();
                return StatusCode(500, "An error occurred while fetching the user.");
            }
        }


        // POST: api/User/Create
        [HttpPost("Create")]
        public ActionResult CreateUser([FromBody] CreateUserCommand command)
        {
            try
            {
                if (command == null)
                {
                    return BadRequest("User data is required.");
                }

                var userId = _createUserHandler.Handle(command);
                return CreatedAtAction(nameof(GetUser), new { id = userId }, null);
            }
            catch (ArgumentException ex)
            {
                // Valideringsfejl håndteres direkte uden ekstra logning
                return BadRequest(new { Message = ex.Message });
            }
            catch (Exception ex)
            {
                // Log alle andre fejl
                _errorLoggingService.LogErrorAsync(ex, "UserController:CreateUser").Wait();
                return StatusCode(500, "An error occurred while creating the user.");
            }
        }

        // PUT: api/User/Update/5
        [HttpPut("Update/{id}")]
        public IActionResult UpdateUser(int id, [FromBody] UpdateUserCommand command)
        {
            try
            {
                if (command == null || id != command.UserId)
                {
                    return BadRequest();
                }

                _updateUserHandler.Handle(command);
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                // Valideringsfejl håndteres direkte uden ekstra logning
                return BadRequest(new { Message = ex.Message });
            }
            catch (Exception ex)
            {
                // Log alle andre fejl
                _errorLoggingService.LogErrorAsync(ex, "UserController:UpdateUser").Wait();
                return StatusCode(500, "An error occurred while updating the user.");
            }
        }

        // DELETE: api/User/Delete/5
        [HttpDelete("Delete/{id}")]
        public IActionResult DeleteUser(int id)
        {
            try
            {
                var command = new DeleteUserCommand { UserId = id };
                _deleteUserHandler.Handle(command);
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                // Valideringsfejl håndteres direkte uden ekstra logning
                return BadRequest(new { Message = ex.Message });
            }
            catch (Exception ex)
            {
                // Log alle andre fejl
                _errorLoggingService.LogErrorAsync(ex, "UserController:DeleteUser").Wait();
                return StatusCode(500, "An error occurred while deleting the user.");
            }
        }

        // GET: api/User/UserStatistics
        [HttpGet("UserStatistics")]
        public ActionResult<List<UserCreationData>> GetUserCreationStatistics([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
        {
            try
            {
                var query = new GetUserCreationStatisticsQuery
                {
                    StartDate = startDate ?? DateTime.MinValue,
                    EndDate = endDate ?? DateTime.MaxValue
                };

                var statistics = _getUserCreationStatisticsHandler.Handle(query);
                return Ok(statistics);
            }
            catch (ArgumentException ex)
            {
                // Valideringsfejl håndteres direkte uden ekstra logning
                return BadRequest(new { Message = ex.Message });
            }
            catch (Exception ex)
            {
                // Log alle andre fejl
                _errorLoggingService.LogErrorAsync(ex, "UserController:GetUserCreationStatistics").Wait();
                return StatusCode(500, "An error occurred while fetching user creation statistics.");
            }
        }
    }
}
