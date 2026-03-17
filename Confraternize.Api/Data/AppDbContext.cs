using Confraternize.Api.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace Confraternize.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("users");

            entity.HasKey(u => u.Id);

            entity.Property(u => u.Id).HasColumnName("id");

            entity.Property(u => u.Name)
                .HasColumnName("name")
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(u => u.Email)
                .HasColumnName("email")
                .HasMaxLength(150)
                .IsRequired();

            entity.HasIndex(u => u.Email).IsUnique();

            entity.Property(u => u.BirthDate)
                .HasColumnName("birth_date");

            entity.Property(u => u.PasswordHash)
                .HasColumnName("password");

            entity.Property(u => u.CreatedAt)
                .HasColumnName("created_at");
        });
    }
}