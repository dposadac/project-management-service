using Kanban.Application.Contracts;
using Kanban.Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Kanban.Application.Features.Projects.UpdateProject;

/// <summary>
/// Caso de uso de reemplazo completo de un proyecto.
/// <para>
/// No implementa control de concurrencia (spec, FR-015a): ante dos actualizaciones simultaneas y
/// distintas, ambas responden 200 y prevalece la ultima en confirmarse. Es una limitacion aceptada
/// y documentada, no un descuido.
/// </para>
/// </summary>
public sealed class UpdateProjectHandler : IRequestHandler<UpdateProjectCommand, UpdateProjectResponse>
{
    private readonly IKanbanDbContext _context;

    /// <summary>
    /// Construye el Handler.
    /// </summary>
    /// <param name="context">Acceso a datos compartido.</param>
    public UpdateProjectHandler(IKanbanDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Reemplaza los datos del proyecto indicado.
    /// </summary>
    /// <param name="request">Identificador y datos nuevos.</param>
    /// <param name="cancellationToken">Token de cancelacion.</param>
    /// <returns>El proyecto ya actualizado.</returns>
    /// <exception cref="NotFoundException">Si el identificador no corresponde a ningun proyecto.</exception>
    public async Task<UpdateProjectResponse> Handle(
        UpdateProjectCommand request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var project = await _context.Projects
            .FirstOrDefaultAsync(candidate => candidate.Id == request.Id, cancellationToken)
            .ConfigureAwait(false)
            ?? throw new NotFoundException();

        project.Update(
            request.Name,
            request.Description,
            request.StartDate,
            request.EndDate,
            request.StatusId);

        await _context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return new UpdateProjectResponse(
            project.Id,
            project.Name,
            project.Description,
            project.StartDate,
            project.EndDate,
            project.StatusId,
            project.CreatedAt);
    }
}
