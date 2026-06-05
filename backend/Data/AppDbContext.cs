using Microsoft.EntityFrameworkCore;
using WhereToRun.Api.Models;

namespace WhereToRun.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<RunRecord> RunRecords => Set<RunRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasPostgresExtension("postgis");

        modelBuilder.Entity<User>(e =>
        {
            e.HasKey(u => u.Id);
            e.HasIndex(u => u.CognitoId).IsUnique();
            e.HasIndex(u => u.Email).IsUnique();
        });

        modelBuilder.Entity<Course>(e =>
        {
            e.HasKey(c => c.Id);
            e.HasOne(c => c.User).WithMany(u => u.Courses).HasForeignKey(c => c.UserId);
            e.Property(c => c.Path).HasColumnType("geometry(LineString, 4326)");
        });

        modelBuilder.Entity<RunRecord>(e =>
        {
            e.HasKey(r => r.Id);
            e.HasOne(r => r.User).WithMany(u => u.RunRecords).HasForeignKey(r => r.UserId);
            e.HasOne(r => r.Course).WithMany(c => c.RunRecords).HasForeignKey(r => r.CourseId);
            e.Property(r => r.ActualPath).HasColumnType("geometry(LineString, 4326)");
        });
    }
}
