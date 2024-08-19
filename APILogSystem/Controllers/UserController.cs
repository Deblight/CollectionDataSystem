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
using System;
using System.Collections.Generic;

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

        public UserController(ICreateUserHandler createUserHandler,
                              IUpdateUserHandler updateUserHandler,
                              IDeleteUserHandler deleteUserHandler,
                              IGetAllUsersHandler getAllUsersHandler,
                              IGetUserHandler getUserHandler,
                              IGetUserCreationStatisticsHandler getUserCreationStatisticsHandler)
        {
            _createUserHandler = createUserHandler;
            _updateUserHandler = updateUserHandler;
            _deleteUserHandler = deleteUserHandler;
            _getAllUsersHandler = getAllUsersHandler;
            _getUserHandler = getUserHandler;
            _getUserCreationStatisticsHandler = getUserCreationStatisticsHandler;
        }

        // GET: api/User/GetAll
        [HttpGet("GetAll")]
        public ActionResult<IEnumerable<User>> GetUsers()
        {
            var query = new GetAllUsersQuery(); // Customize query if needed
            var users = _getAllUsersHandler.Handle(query);
            return Ok(users);
        }

        // GET: api/User/Get/5
        [HttpGet("Get/{id}")]
        public ActionResult<User> GetUser(int id)
        {
            var query = new GetUserByIdQuery { UserId = id };
            var user = _getUserHandler.Handle(query);
            if (user == null)
            {
                return NotFound();
            }
            return Ok(user);
        }

        // POST: api/User/Create
        [HttpPost("Create")]
        public ActionResult CreateUser([FromBody] CreateUserCommand command)
        {
            if (command == null)
            {
                return BadRequest("User data is required.");
            }

            var userId = _createUserHandler.Handle(command);
            return CreatedAtAction(nameof(GetUser), new { id = userId }, null);
        }

        // PUT: api/User/Update/5
        [HttpPut("Update/{id}")]
        public IActionResult UpdateUser(int id, [FromBody] UpdateUserCommand command)
        {
            if (command == null || id != command.UserId)
            {
                return BadRequest();
            }

            _updateUserHandler.Handle(command);
            return NoContent();
        }

        // DELETE: api/User/Delete/5
        [HttpDelete("Delete/{id}")]
        public IActionResult DeleteUser(int id)
        {
            var command = new DeleteUserCommand { UserId = id };
            _deleteUserHandler.Handle(command);
            return NoContent();
        }

        // GET: api/User/userstatistics
        [HttpGet("UserStatistics")]
        public ActionResult<List<UserCreationData>> GetUserCreationStatistics([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
        {
            var query = new GetUserCreationStatisticsQuery
            {
                StartDate = startDate ?? DateTime.MinValue,
                EndDate = endDate ?? DateTime.MaxValue
            };

            var statistics = _getUserCreationStatisticsHandler.Handle(query);
            return Ok(statistics);
        }
    }
}
