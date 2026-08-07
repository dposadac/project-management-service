using Kanban.Application.Contracts;
using Kanban.Domain.Entities;
using MediatR;

namespace Kanban.Application.Features.Projects.CreateProject;

/// <summary>
/// Caso de uso de creacion de un proyecto.
/// <para>
/// No valida formato de entrada: de eso se encarga <see cref="CreateProjectValidator"/>, que el
/// <c>ValidationBehavior</c> ejecuta antes. Tampoco sabe nada de idempotencia: el
/// <c>IdempotencyBehavior</c> lo cortocircuita antes de llegar aqui cuando la clave ya se uso, de
/// modo que este Handler solo se ejecuta cuando hay algo nuevo que crear.
/// </para>
/// </summary>
public sealed class CreateProjectHandler(IKanbanDbContext context) : IRequestHandler<CreateProjectCommand, CreateProjectResponse>
{
    private readonly IKanbanDbContext _context = context;

    /// <summary>
    /// Crea el proyecto y devuelve su representacion.
    /// </summary>
    /// <param name="request">Datos del proyecto.</param>
    /// <param name="cancellationToken">Token de cancelacion.</param>
    /// <returns>El proyecto creado, con el identificador generado por el servidor.</returns>
    public async Task<CreateProjectResponse> Handle(
        CreateProjectCommand request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var project = new Project(
            request.Name,
            request.Description,
            request.StartDate,
            request.EndDate,
            request.StatusId);

        _context.Projects.Add(project);

        await _context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return new CreateProjectResponse(
            project.Id,
            project.Name,
            project.Description,
            project.StartDate,
            project.EndDate,
            project.StatusId,
            project.CreatedAt);
    }
}
