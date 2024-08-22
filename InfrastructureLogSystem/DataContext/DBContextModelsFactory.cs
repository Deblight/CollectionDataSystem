using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace InfrastructureLogSystem.DataContext
{
    public class DBContextModelsFactory : IDesignTimeDbContextFactory<DBContextModels>
    {
        public DBContextModels CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<DBContextModels>();

            // Tilføj din databaseforbindelsesstreng her
            var connectionString = "Server=.;Database=DatabaseLogSystem;Trusted_Connection=True;Encrypt=False;MultipleActiveResultSets=true";
            optionsBuilder.UseSqlServer(connectionString);

            return new DBContextModels(optionsBuilder.Options);
        }
    }
}
