namespace Kanban.Application.Features.Projects.UpdateProject;

/// <summary>
/// Proyecto actualizado, tal como lo expone la Api.
/// </summary>
/// <param name="Id">Identificador del proyecto.</param>
/// <param name="Name">Nombre actualizado.</param>
/// <param name="Description">Descripcion actualizada.</param>
/// <param name="StartDate">Fecha de inicio, ISO 8601 con offset.</param>
/// <param name="EndDate">Fecha de fin, ISO 8601 con offset.</param>
/// <param name="StatusId">Identificador del estado.</param>
/// <param name="CreatedAt">Momento de creacion original, sin cambios.</param>
public sealed record UpdateProjectResponse(
    Guid Id,
    string Name,
    string Description,
    DateTimeOffset StartDate,
    DateTimeOffset EndDate,
    Guid StatusId,
    DateTimeOffset CreatedAt);
