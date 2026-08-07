namespace Kanban.Application.Features.Projects.ListProjects;

/// <summary>
/// Proyecto tal como aparece en una pagina del listado.
/// <para>
/// Repite la forma del Response de creacion en vez de reutilizar aquel tipo, y es deliberado: cada
/// slice es autocontenido y posee su propio contrato (Principio I). Compartir un DTO entre slices
/// acoplaria el listado a los cambios de la creacion, que es justo lo que la arquitectura evita.
/// </para>
/// </summary>
/// <param name="Id">Identificador del proyecto.</param>
/// <param name="Name">Nombre del proyecto.</param>
/// <param name="Description">Descripcion del proyecto.</param>
/// <param name="StartDate">Fecha de inicio, ISO 8601 con offset.</param>
/// <param name="EndDate">Fecha de fin, ISO 8601 con offset.</param>
/// <param name="StatusId">Identificador del estado.</param>
/// <param name="CreatedAt">Momento de creacion, ISO 8601 con offset.</param>
public sealed record ProjectListItem(
    Guid Id,
    string Name,
    string Description,
    DateTimeOffset StartDate,
    DateTimeOffset EndDate,
    Guid StatusId,
    DateTimeOffset CreatedAt);
