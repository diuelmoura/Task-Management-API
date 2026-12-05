using Microsoft.EntityFrameworkCore;
using TaskManagement.Api.Models;

namespace TaskManagement.Api.Data;

public class AppDbContext : DbContext
{
    // Receives the database configuration through dependency injection.
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    // Represents the collection of tasks in the database.
    public DbSet<TaskItem> Tasks { get; set; } = null!;

    // Configures the database mapping for the entities.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<TaskItem>(entity =>
        {
            entity.ToTable("Tasks");

            entity.HasKey(task => task.Id);

            entity.Property(task => task.Title)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(task => task.Description)
                .HasMaxLength(1000);

            entity.Property(task => task.CreatedAt)
                .IsRequired()
                .HasConversion(
                    value => value,
                    value => DateTime.SpecifyKind(value, DateTimeKind.Utc));

            entity.Property(task => task.Status)
                .IsRequired()
                .HasConversion<int>();
        });
    }
}