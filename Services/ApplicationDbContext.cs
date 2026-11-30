using System;
using Microsoft.EntityFrameworkCore;
using TeamFlowWeb.Models;

namespace TeamFlowWeb.Services;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }
    
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    base.OnModelCreating(modelBuilder);

    // USER CONFIGURATION
    modelBuilder.Entity<User>(entity =>
    {
        entity.HasKey(u => u.Id);

        entity.Property(u => u.Name)
              .IsRequired();

        entity.Property(u => u.Email)
              .IsRequired();

        entity.HasIndex(u => u.Email)
              .IsUnique();

        entity.Property(u => u.PasswordHash)
              .IsRequired();

        entity.Property(u => u.Role)
              .HasConversion<int>();
    });

    // PROJECT CONFIGURATION
    modelBuilder.Entity<Project>(entity =>
    {
        entity.HasKey(p => p.Id);

        entity.Property(p => p.ProjectName)
              .IsRequired();

        entity.HasOne<User>()
              .WithMany()
              .HasForeignKey(p => p.OwnerId)
              .OnDelete(DeleteBehavior.Restrict);

        entity.HasMany(p => p.Tasks)
              .WithOne()
              .HasForeignKey(t => t.ProjectId)
              .OnDelete(DeleteBehavior.Cascade);
    });

    // TASK CONFIGURATION
    modelBuilder.Entity<TaskItem>(entity =>
    {
        entity.HasKey(t => t.Id);

        entity.Property(t => t.Title)
              .IsRequired();

        entity.Property(t => t.Description)
              .IsRequired();

        entity.HasOne(t=> t.AssignedToUser)
              .WithMany()
              .HasForeignKey(t => t.AssignedToUserId)
              .OnDelete(DeleteBehavior.Restrict);
    });
}

    public DbSet<User> Users => Set<User>();
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<TaskItem> Tasks => Set<TaskItem>();
}
