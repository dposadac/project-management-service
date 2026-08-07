namespace Kanban.Application.Features.Projects.CreateProject;

/// <summary>
/// Cuerpo JSON de la peticion de creacion.
/// <para>
/// Es un tipo distinto del Command a proposito: el Command lleva ademas la clave de idempotencia,
/// que viaja en una cabecera y no en el cuerpo. Mezclarlos haria que el cliente pudiera enviar la
/// clave dentro del JSON, cosa que el contrato no permite.
/// </para>
/// </summary>
/// <param name="Name">Nombre del proyecto. De 1 a 200 caracteres, no solo espacios.</param>
/// <param name="Description">Descripcion del proyecto. De 1 a 2000 caracteres.</param>
/// <param name="StartDate">Fecha de inicio, ISO 8601 con offset.</param>
/// <param name="EndDate">Fecha de fin, ISO 8601 con offset. Debe ser igual o posterior a la de inicio.</param>
/// <param name="StatusId">Identificador de un estado existente en el catalogo.</param>
public sealed record CreateProjectRequest(
    string Name,
    string Description,
    DateTimeOffset StartDate,
    DateTimeOffset EndDate,
    Guid StatusId);
