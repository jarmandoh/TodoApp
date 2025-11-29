using Microsoft.EntityFrameworkCore;
using TodoApp.Models;

namespace TodoApp.Data;

public class TodoDbContext : DbContext
{
    public TodoDbContext(DbContextOptions<TodoDbContext> options) : base(options)
    {
    }

  public DbSet<User> Users { get; set; }
    public DbSet<TodoItem> TodoItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

 // Configure User entity
    modelBuilder.Entity<User>()
            .HasKey(u => u.Id);

        modelBuilder.Entity<User>()
            .Property(u => u.Email)
   .IsRequired()
        .HasMaxLength(255);

     modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
   .IsUnique();

        // Configure TodoItem entity
        modelBuilder.Entity<TodoItem>()
          .HasKey(t => t.Id);

 modelBuilder.Entity<TodoItem>()
    .Property(t => t.Title)
        .IsRequired()
   .HasMaxLength(500);

        // Configure relationship
        modelBuilder.Entity<TodoItem>()
            .HasOne(t => t.User)
 .WithMany(u => u.TodoItems)
            .HasForeignKey(t => t.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
