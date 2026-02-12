

using Microsoft.EntityFrameworkCore;
using SimpleStone.Models;

namespace SimpleStone.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        
    }

    public DbSet<Project> Projects {get; set;}

    public DbSet<WorkItem> WorkItems {get; set;}
}