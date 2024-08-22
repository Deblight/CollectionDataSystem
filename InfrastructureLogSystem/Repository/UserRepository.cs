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
            _dbContext.SaveChanges();
            return user.UserId;
        }

        public void Update(User user)
        {
            var existingUser = _dbContext.Users.Find(user.UserId);
            if (existingUser != null)
            {
                existingUser.Username = user.Username;
                existingUser.Email = user.Email;
                existingUser.PhoneNumber = user.PhoneNumber;
                existingUser.PasswordHash = user.PasswordHash; 
                existingUser.PasswordSalt = user.PasswordSalt;

                _dbContext.Users.Update(existingUser);
                _dbContext.SaveChanges();
            }
        }

        public void Delete(int userId)
        {
            var user = _dbContext.Users.Find(userId);
            if (user != null)
            {
                _dbContext.Users.Remove(user);
                _dbContext.SaveChanges();
            }
        }

        public User GetById(int userId)
        {
            return _dbContext.Users.Find(userId);
        }

        public IEnumerable<User> GetAll(GetAllUsersQuery query)
        {
            return _dbContext.Users.ToList();
        }

        public List<UserCreationData> GetUserCreationStatistics(GetUserCreationStatisticsQuery query)
        {
            return _dbContext.Users
                .Where(u => u.CreatedDate >= query.StartDate && u.CreatedDate <= query.EndDate)
                .Where(u => u.CreatedDate != DateTime.MinValue)
                .GroupBy(u => u.CreatedDate.Date)
                .Select(g => new UserCreationData
                {
                    Date = g.Key,
                    UserCount = g.Count()
                })
                .ToList();
        }

        // Implementering af IsEmailRegistered
        public bool IsEmailRegistered(string email)
        {
            return _dbContext.Users.Any(u => u.Email == email);
        }
        public User GetByEmail(string email)
        {
            return _dbContext.Users.FirstOrDefault(u => u.Email == email); // Henter brugeren baseret på e-mail
        }
    }

}
