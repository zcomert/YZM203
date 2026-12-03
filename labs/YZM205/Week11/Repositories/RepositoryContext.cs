using Microsoft.EntityFrameworkCore;
using Week11.Models;

namespace Week11.Repositories;

public class RepositoryContext : DbContext
{
    public DbSet<Workshop> Workshops { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
        optionsBuilder.UseSqlite("Data Source=app.db;");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Workshop>().HasKey(w => w.Code);
    }
}
