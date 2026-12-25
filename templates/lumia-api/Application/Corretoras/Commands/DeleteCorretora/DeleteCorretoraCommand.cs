using LumiaFoundation.Core.Domain.Exceptions;
using Application.Repositories;

namespace Application.Corretoras.Commands.DeleteCorretora;

public class DeleteCorretoraCommand(IRepositoryManager repositoryManager) : IDeleteCorretoraCommand
{
    private readonly IRepositoryManager _repositoryManager = repositoryManager;

    public async Task ExecuteAsync(Guid ownerId, Guid corretoraId, CancellationToken cancellationToken)
    {
        var corretora = await _repositoryManager.Corretora.GetAsync(ownerId, corretoraId, trackChanges: true, cancellationToken)
            ?? throw new EntityNotFoundException("Corretora não encontrada");

        _repositoryManager.Corretora.Delete(corretora);
        await _repositoryManager.SaveAsync(cancellationToken);
    }
}
