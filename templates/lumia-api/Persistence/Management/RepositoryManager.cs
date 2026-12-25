
using LumiaFoundation.EFRepository.Repository;
using Persistence.Context;
using Application.Repositories;
using Persistence.Corretoras;

namespace Persistence.Management;

public class RepositoryManager(EsqueletoDbContext repositoryContext) : BaseRepositoryManager(repositoryContext), IRepositoryManager
{
    private readonly Lazy<ICorretoraRepository> _corretoraRepository = new(() => new CorretoraRepository(repositoryContext));

    public ICorretoraRepository Corretora => _corretoraRepository.Value;
}
