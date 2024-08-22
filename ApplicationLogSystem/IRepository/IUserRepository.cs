using ApplicationLogSystem.Queries.Users.GetAllUsers;
using DomainLogSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApplicationLogSystem.Queries.Users.GetUser;
using ApplicationLogSystem.Command.Users.CreateUser;
using ApplicationLogSystem.Command.Users.DeleteUser;
using ApplicationLogSystem.Command.Users.UpdateUser;
using ApplicationLogSystem.Queries.Users.GetUserTIme;

namespace ApplicationLogSystem.IRepository
{
    public interface IUserRepository
    {
        int Create(User user);

        User GetById(int userId);

        void Update(User user);
        User GetByEmail(string email);
        void Delete(int userId);
        IEnumerable<User> GetAll(GetAllUsersQuery query);

        // Opdateret metode til at tage en query parameter
        List<UserCreationData> GetUserCreationStatistics(GetUserCreationStatisticsQuery query);

        bool IsEmailRegistered(string email);
    }
}
