using Kanban.Application.Contracts;
using MediatR;

namespace Kanban.Application.Features.Projects.UpdateProject;

/// <summary>
/// Peticion de reemplazo completo de un proyecto existente.
/// </summary>
/// <param name="Id">Identificador del proyecto a actualizar.</param>
/// <param name="Name">Nuevo nombre.</param>
/// <param name="Description">Nueva descripcion.</param>
/// <param name="StartDate">Nueva fecha de inicio.</param>
/// <param name="EndDate">Nueva fecha de fin. La entidad exige que sea >= StartDate.</param>
/// <param name="StatusId">Nuevo estado. Cualquier transicion es valida (spec, FR-020a).</param>
/// <param name="IdempotencyKey">Clave de idempotencia enviada por el cliente en la cabecera.</param>
public sealed record UpdateProjectCommand(
    Guid Id,
    string Name,
    string Description,
    DateTimeOffset StartDate,
    DateTimeOffset EndDate,
    Guid StatusId,
    string IdempotencyKey) : IRequest<UpdateProjectResponse>, IIdempotentRequest;
