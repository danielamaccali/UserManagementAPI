using Microsoft.EntityFrameworkCore;
using UserManagementAPI.Domain.Entities;

namespace UserManagementAPI.Infrastructure.Data;

public class AppDbContext :  DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Users> Users { get ; set;}

    protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Users>()
                .Property(u => u.Type)
                .HasConversion<string>(); 
        }
}