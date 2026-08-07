using Kanban.Application.Contracts;
using Kanban.Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Kanban.Application.Features.Projects.DeleteProject;

/// <summary>
/// CU: Eliminacion de un proyecto.
/// </summary>
public sealed class DeleteProjectHandler : IRequestHandler<DeleteProjectCommand>
{
    private readonly IKanbanDbContext _context;

    /// <summary>
    /// Construye el Handler.
    /// </summary>
    /// <param name="context">Acceso a datos compartido.</param>
    public DeleteProjectHandler(IKanbanDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Elimina el proyecto indicado.
    /// </summary>
    /// <param name="request">Identificador del proyecto.</param>
    /// <param name="cancellationToken">Token de cancelacion.</param>
    /// <returns>Tarea que se completa cuando el proyecto ha sido eliminado.</returns>
    /// <exception cref="NotFoundException">
    /// Si el proyecto no existe, ya sea porque nunca existio o porque ya se elimino. La respuesta
    /// es la misma en ambos casos: el estado final observable es identico (spec, FR-016).
    /// </exception>
    public async Task Handle(DeleteProjectCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var project = await _context.Projects
            .FirstOrDefaultAsync(candidate => candidate.Id == request.Id, cancellationToken)
            .ConfigureAwait(false)
            ?? throw new NotFoundException();

        _context.Projects.Remove(project);

        await _context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
