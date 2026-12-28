using Domain.Corretoras;
using LumiaFoundation.Core.Domain;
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

        foreach (var tipo in modelBuilder.Model.GetEntityTypes()
                 .Where(t => typeof(Entity).IsAssignableFrom(t.ClrType)))
        {
            modelBuilder.Entity(tipo.ClrType)
                .Property(nameof(Entity.Id))
                .ValueGeneratedNever();
        }

        base.OnModelCreating(modelBuilder);
    }

    public DbSet<Corretora> Corretoras => Set<Corretora>();
}
