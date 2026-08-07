namespace Kanban.Application.Features.Projects.CreateProject;

/// <summary>
/// Proyecto creado, tal como lo expone la Api.
/// <para>
/// No incluye <c>UpdatedAt</c> a proposito: el contrato de datos de la HU y sus ejemplos de
/// respuesta no lo contemplan, y FR-028 exige que la respuesta real coincida con ellos. Es estado
/// interno de la entidad, no parte del contrato.
/// </para>
/// <para>
/// NEVER se expone la entidad <c>Project</c> directamente (Principio VI).
/// </para>
/// </summary>
/// <param name="Id">Identificador generado por el servidor.</param>
/// <param name="Name">Nombre del proyecto.</param>
/// <param name="Description">Descripcion del proyecto.</param>
/// <param name="StartDate">Fecha de inicio, ISO 8601 con offset.</param>
/// <param name="EndDate">Fecha de fin, ISO 8601 con offset.</param>
/// <param name="StatusId">Identificador del estado.</param>
/// <param name="CreatedAt">Momento de creacion, ISO 8601 con offset.</param>
public sealed record CreateProjectResponse(
    Guid Id,
    string Name,
    string Description,
    DateTimeOffset StartDate,
    DateTimeOffset EndDate,
    Guid StatusId,
    DateTimeOffset CreatedAt);
