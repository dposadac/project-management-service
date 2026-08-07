using Kanban.Application.Contracts;
using MediatR;

namespace Kanban.Application.Features.Projects.ListProjects;

/// <summary>
/// Consulta de proyectos con filtros y paginacion, todos opcionales.
/// <para>
/// Sin parametros devuelve todos los proyectos paginados; con parametros, filtra. Es una unica
/// operacion: "consultar todos" y "consultar por campo" no son endpoints distintos (spec, A-1).
/// </para>
/// </summary>
/// <param name="Name">Fragmento del nombre. Coincidencia parcial insensible a mayusculas.</param>
/// <param name="StatusId">Estado exacto.</param>
/// <param name="StartDateFrom">Limite inferior de la fecha de inicio, inclusive.</param>
/// <param name="StartDateTo">Limite superior de la fecha de inicio, inclusive.</param>
/// <param name="Page">Pagina solicitada, base 1.</param>
/// <param name="PageSize">Tamano de pagina, maximo 100.</param>
public sealed record ListProjectsQuery(
    string? Name,
    Guid? StatusId,
    DateTimeOffset? StartDateFrom,
    DateTimeOffset? StartDateTo,
    int Page = 1,
    int PageSize = 20) : IRequest<ListProjectsResponse>, IIdempotentRequest
{
    /// <summary>
    /// Clave de idempotencia enviada por el cliente en la cabecera <c>Idempotency-Key</c>.
    /// </summary>
    public string IdempotencyKey { get; init; } = string.Empty;
}
