using FinalProject_EF.Models;
using Microsoft.EntityFrameworkCore;

namespace FinalProject_EF.Data
{
    public class ProjectDBContext : DbContext
    {
        public DbSet<Employee> Employees { get; set; } 
        public DbSet<Department> Departments { get; set; }
        public DbSet<Project> Projects { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Configure the context to use a local SQLite database file
            optionsBuilder.UseSqlite("Data Source=ProjectManagementSystem.db");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // configuring relationships 
            modelBuilder.Entity<Department>()
                .HasMany(d => d.Employees)
                .WithOne(e => e.Department)
                .HasForeignKey(e => e.DepartmentID)
                .OnDelete(DeleteBehavior.SetNull); 

            modelBuilder.Entity<Employee>()
                .HasMany(e => e.Projects)
                .WithMany(p => p.Employees)
                .UsingEntity(j => j.ToTable("EmployeeProject"));
        }
    }
}
