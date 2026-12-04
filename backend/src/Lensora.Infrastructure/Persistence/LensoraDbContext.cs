using System.Reflection;
using Microsoft.EntityFrameworkCore;

namespace Lensora.Infrastructure.Persistence;

public class LensoraDbContext : DbContext
{
    public LensoraDbContext(DbContextOptions<LensoraDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Discover and apply all entity configurations across Lensora assemblies
        var assemblies = AppDomain.CurrentDomain.GetAssemblies()
            .Where(a => a.FullName != null && a.FullName.StartsWith("Lensora."))
            .ToList();

        foreach (var assembly in assemblies)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(assembly);
        }
    }
}
