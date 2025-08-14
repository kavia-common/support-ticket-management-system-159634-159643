using Microsoft.EntityFrameworkCore;
using ticketing_backend.Models;

namespace ticketing_backend.Data
{
    /// <summary>
    /// Application EF Core DbContext for the ticketing backend.
    /// Uses InMemory by default; can be swapped to a real provider via Program.cs based on environment variables.
    /// </summary>
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users => Set<User>();
        public DbSet<Ticket> Tickets => Set<Ticket>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User configuration
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // Ticket configuration
            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.Owner)
                .WithMany(u => u.Tickets)
                .HasForeignKey(t => t.OwnerId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
