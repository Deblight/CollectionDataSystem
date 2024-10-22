using DomainLogSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace InfrastructureLogSystem.DataContext
{
    public class DBContextModels : DbContext
    {
        public DBContextModels(DbContextOptions<DBContextModels> options) : base(options) { }

        public DbSet<SystemEvent> SystemEvents { get; set; }
        public DbSet<SystemConnector> SystemConnectors { get; set; }
        public DbSet<FocusEventNotification> FocusEventNotifications { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Log> Logs { get; set; }
        

        // Add the new DbSet for ChartConfiguration
        public DbSet<ChartConfiguration> ChartConfigurations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Define the relationship between Event and RemoteApiConnector
            modelBuilder.Entity<SystemEvent>()
                .HasOne(e => e.ApiEndpoint)
                .WithMany(s => s.Events)
                .HasForeignKey(e => e.ApiEndpointId)
                .OnDelete(DeleteBehavior.Cascade); // Define cascade behavior if necessary

            // Define the relationship between FocusEventNotification and User
            modelBuilder.Entity<FocusEventNotification>()
                .HasOne(f => f.TheUser)
                .WithMany(u => u.FocusEventNotifications)
                .HasForeignKey(f => f.UserId);

            // Define the relationship between User and ChartConfiguration
            modelBuilder.Entity<ChartConfiguration>()
                .HasOne(c => c.User)
                .WithMany(u => u.ChartConfigurations)
                .HasForeignKey(c => c.UserId);
        }
    }
}
