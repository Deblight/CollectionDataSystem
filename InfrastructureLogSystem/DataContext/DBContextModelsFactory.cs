using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace InfrastructureLogSystem.DataContext
{
    public class DBContextModelsFactory : IDesignTimeDbContextFactory<DBContextModels>
    {
        public DBContextModels CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<DBContextModels>();
            //home
            var connectionString = "Server=DESKTOP-THGA37E\\MSSQLSERVER02;Database=DatabaseLogSystem;Trusted_Connection=True;Encrypt=False;MultipleActiveResultSets=true";

            // Tilføj din databaseforbindelsesstreng her
            //work
            //var connectionString = "Server=.;Database=DatabaseLogSystem;Trusted_Connection=True;Encrypt=False;MultipleActiveResultSets=true";
            optionsBuilder.UseSqlServer(connectionString);

            return new DBContextModels(optionsBuilder.Options);
        }
    }
}

