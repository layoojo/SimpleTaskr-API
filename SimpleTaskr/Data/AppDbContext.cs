using Microsoft.EntityFrameworkCore;
using SimpleTaskr.Models;

namespace SimpleTaskr.Data;


public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
    public DbSet<TaskItem> Tasks { get; set; }
    public DbSet<UserItem> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UserItem>(user =>
        {
            user.Property(u => u.Role).HasMaxLength(16).HasDefaultValue(UserRoles.User);
            user.Property(u => u.NormalizedUsername)
                .HasMaxLength(64)
                .HasComputedColumnSql("UPPER([Username])", stored: true);
            user.HasIndex(u => u.NormalizedUsername).IsUnique().HasFilter(null);
        });
    }
}