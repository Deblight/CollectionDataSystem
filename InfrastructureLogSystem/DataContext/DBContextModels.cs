using DomainLogSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace InfrastructureLogSystem.DataContext
{
    public class DBContextModels : DbContext
    {
        public DBContextModels(DbContextOptions<DBContextModels> options) : base(options) { }

        public DbSet<Event> Events { get; set; }
        public DbSet<SystemPoint> Systems { get; set; }
        public DbSet<FocusEventNotification> FocusEventNotifications { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Log> Logs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Event>()
                .HasOne(e => e.ApiEndpoint)
                .WithMany(s => s.Events)
                .HasForeignKey(e => e.ApiEndpointId);

            modelBuilder.Entity<FocusEventNotification>()
                .HasOne(f => f.TheUser)
                .WithMany(u => u.FocusEventNotifications)
                .HasForeignKey(f => f.UserId);
        }

    }
}
