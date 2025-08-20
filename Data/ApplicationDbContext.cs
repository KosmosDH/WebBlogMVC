using Microsoft.EntityFrameworkCore;
using WebBlogMVC.Data.Models;

namespace WebBlogMVC.Data
{
    public class ApplicationDbContext : DbContext
    {
        private readonly IConfiguration _configuration;
        public DbSet<User> Users { get; set; }
        public DbSet<BlogPost> BlogPosts { get; set; }
        public DbSet<Comment> Comments { get; set; }

        // Configurating DataBase
        public ApplicationDbContext(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (optionsBuilder.IsConfigured)
                return;
            string? connectionString = _configuration.GetConnectionString("Default");

            if (string.IsNullOrWhiteSpace(connectionString))
                throw new MissingFieldException("Failed to get Default connection string");

            optionsBuilder.UseSqlServer(connectionString);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Unique User's name and Email
            modelBuilder.Entity<User>()
                        .HasIndex(u => u.Email)
                        .IsUnique();
            modelBuilder.Entity<User>()
                        .HasIndex(u => u.Username)
                        .IsUnique();

            // If post deleted -> his comments too
            modelBuilder.Entity<Comment>()
                        .HasOne(c => c.BlogPost)
                        .WithMany(p => p.Comments)
                        .OnDelete(DeleteBehavior.SetNull);

            // If user deleted -> his comments too
            modelBuilder.Entity<Comment>()
                        .HasOne(c => c.User)
                        .WithMany(u => u.Comments)
                        .OnDelete(DeleteBehavior.SetNull);

            // If user deleted -> his posts too
            modelBuilder.Entity<BlogPost>()
                        .HasOne(p => p.User)
                        .WithMany(u => u.BlogPosts)
                        .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
