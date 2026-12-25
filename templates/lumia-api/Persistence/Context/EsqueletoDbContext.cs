using Domain.Corretoras;
using LumiaFoundation.EFRepository.Repository;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Context;

public class EsqueletoDbContext(DbContextOptions<EsqueletoDbContext> options) : RepositoryContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(EsqueletoDbContext).Assembly,
            type => type != typeof(RoleConfiguration));

        base.OnModelCreating(modelBuilder);
    }

    public DbSet<Corretora> Corretoras => Set<Corretora>();
}
