using Microsoft.EntityFrameworkCore;
using OperationsPortal.Models;

    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // Add this for manual instantiation
        public AppDbContext() { }

        public DbSet<Collection> Collections { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<OpsUser> OpsUsers { get; set; }
        public DbSet<Feedback> Feedback { get; set; }
        public DbSet<Rating> Ratings { get; set; }
        public DbSet<Quote> Quotes { get; set; }
        public DbSet<QuotePiece> QuotePieces { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed a test OpsUser
            var testUser = new OpsUser
            {
                Id = 1,
                Username = "testuser",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Test123!"), // ✅ hashed password
                Role = "Admin"
            };

            modelBuilder.Entity<OpsUser>().HasData(testUser);
        }
    }


