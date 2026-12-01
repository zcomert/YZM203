using DDD.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace DDD.Repositories;

class RepositoryContext : DbContext
{
    public DbSet<Student> Students { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
        optionsBuilder.UseSqlite("Data Source=app.db;");
    }
}