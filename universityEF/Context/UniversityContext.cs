using Microsoft.EntityFrameworkCore;
using universityEF.Models;

namespace universityEF.Context
{
    public class UniversityContext : DbContext
    {

            public DbSet<User> Users { get; set; }
            public DbSet<Course> Courses { get; set; }
            public DbSet<Assignment> Assignments { get; set; }
            public DbSet<Grade> Grades { get; set; }
            public DbSet<Comment> Comments { get; set; }
            public DbSet<Syllabus> Syllabi { get; set; }
    
            protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            {
                optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=UniversityEF;Trusted_Connection=True;");
            }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Unique Email Address in User table
            modelBuilder.Entity<User>()
                .HasIndex(u => u.EmailAddress)
                .IsUnique();
        }

    }
}
