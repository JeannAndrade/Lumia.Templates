
namespace Application.Repositories;

public interface IRepositoryManager
{
    Task SaveAsync(CancellationToken cancellationToken);
    ICorretoraRepository Corretora { get; }
}
