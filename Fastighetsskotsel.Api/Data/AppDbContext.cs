using Fastighetsskotsel.Api.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace Fastighetsskotsel.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<FaultReport> FaultReports => Set<FaultReport>(); 

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<FaultReport>(entity =>
        {
            entity.Property(f => f.Status)
                  .HasConversion<string>()
                  .HasMaxLength(20);

            entity.HasIndex(f => f.ReporterId);

        });
    }
}
