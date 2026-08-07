namespace Kanban.Application.Features.Projects.UpdateProject;

/// <summary>
/// Cuerpo JSON de la peticion de actualizacion.
/// El identificador NO viaja en el cuerpo: va en la ruta, como exige el estandar de nomenclatura.
/// </summary>
/// <param name="Name">Nuevo nombre. De 1 a 200 caracteres, no solo espacios.</param>
/// <param name="Description">Nueva descripcion. De 1 a 2000 caracteres.</param>
/// <param name="StartDate">Nueva fecha de inicio, ISO 8601 con offset.</param>
/// <param name="EndDate">Nueva fecha de fin, ISO 8601 con offset. Igual o posterior a la de inicio.</param>
/// <param name="StatusId">Identificador de un estado existente en el catalogo.</param>
public sealed record UpdateProjectRequest(
    string Name,
    string Description,
    DateTimeOffset StartDate,
    DateTimeOffset EndDate,
    Guid StatusId);
