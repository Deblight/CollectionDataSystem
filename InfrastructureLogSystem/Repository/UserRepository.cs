using ApplicationLogSystem.IRepository;
using ApplicationLogSystem.Queries.Users.GetAllUsers;
using ApplicationLogSystem.Queries.Users.GetUserTIme;
using DomainLogSystem.Models;
using InfrastructureLogSystem.DataContext;
using System.Collections.Generic;
using System.Linq;

namespace InfrastructureLogSystem.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly DBContextModels _dbContext;

        public UserRepository(DBContextModels dbContext)
        {
            _dbContext = dbContext;
        }

        public int Create(User user)
        {
            _dbContext.Users.Add(user);
            _dbContext.SaveChanges();  // Gem ændringerne i databasen
            return user.UserId;  // Returner den auto-genererede UserId
        }

        public void Update(User user)
        {
            var existingUser = _dbContext.Users.Find(user.UserId);
            if (existingUser != null)
            {
                existingUser.Username = user.Username;
                existingUser.Email = user.Email;
                existingUser.PhoneNumber = user.PhoneNumber;
                existingUser.Password = user.Password;

                _dbContext.Users.Update(existingUser);
                _dbContext.SaveChanges();  // Gem ændringerne i databasen
            }
        }

        public void Delete(int userId)
        {
            var user = _dbContext.Users.Find(userId);
            if (user != null)
            {
                _dbContext.Users.Remove(user);
                _dbContext.SaveChanges();  // Gem ændringerne i databasen
            }
        }

        public User GetById(int userId)
        {
            return _dbContext.Users.Find(userId);  // Hent brugeren fra databasen
        }

        public IEnumerable<User> GetAll(GetAllUsersQuery query)
        {
            return _dbContext.Users.ToList();  // Returner alle brugere fra databasen
        }

        public List<UserCreationData> GetUserCreationStatistics(GetUserCreationStatisticsQuery query)
        {
            return _dbContext.Users
                .Where(u => u.CreatedDate >= query.StartDate && u.CreatedDate <= query.EndDate) // Filtrer på dato-intervallet
                .Where(u => u.CreatedDate != DateTime.MinValue) // Filtrer ud ugyldige CreatedDate-værdier
                .GroupBy(u => u.CreatedDate.Date)
                .Select(g => new UserCreationData
                {
                    Date = g.Key,
                    UserCount = g.Count()
                })
                .ToList();
        }

    }
}
