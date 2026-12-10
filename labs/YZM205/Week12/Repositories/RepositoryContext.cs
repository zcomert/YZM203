using Microsoft.EntityFrameworkCore;
using Week12.Models;

namespace Week12.Repositories;

public class RepositoryContext : DbContext
{
    public DbSet<BakeryBatch> Bakeries { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
        optionsBuilder.UseSqlite("Data Source=bakeryapp.db;");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        var bakery = modelBuilder.Entity<BakeryBatch>();

        bakery.HasKey(b => b.Id);
    }
}
