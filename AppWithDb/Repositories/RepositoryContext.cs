using AppWithDb.Models;
using Microsoft.EntityFrameworkCore;

namespace AppWithDb.Repositories;

public class RepositoryContext : DbContext
{
    public DbSet<Student> Students { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
        optionsBuilder.UseSqlite("Data Source=App.db;");
    }
}