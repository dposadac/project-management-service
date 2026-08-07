using Kanban.Application.Contracts;
using Kanban.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Kanban.Application.Features.Projects.ListProjects;

/// <summary>
/// Caso de uso de consulta paginada de proyectos.
/// <para>
/// Todos los filtros y la paginacion se resuelven EN EL SERVIDOR, contra la base de datos: nunca se
/// trae la tabla completa para filtrar en memoria (spec, FR-008).
/// </para>
/// </summary>
public sealed class ListProjectsHandler : IRequestHandler<ListProjectsQuery, ListProjectsResponse>
{
    private readonly IKanbanDbContext _context;

    /// <summary>
    /// Construye el Handler.
    /// </summary>
    /// <param name="context">Acceso a datos compartido.</param>
    public ListProjectsHandler(IKanbanDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Devuelve la pagina solicitada junto al total de coincidencias.
    /// </summary>
    /// <param name="request">Filtros y paginacion.</param>
    /// <param name="cancellationToken">Token de cancelacion.</param>
    /// <returns>Pagina de resultados.</returns>
    public async Task<ListProjectsResponse> Handle(
        ListProjectsQuery request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var query = ApplyFilters(_context.Projects.AsNoTracking(), request);

        // Dos consultas sobre la MISMA expresion de filtro: una cuenta el total y otra trae la
        // pagina. El conteo con ventana ahorraria un viaje pero no lo traduce el proveedor en
        // memoria que usan las pruebas (research.md R-11).
        var total = await query.CountAsync(cancellationToken).ConfigureAwait(false);

        // El orden es FIJO y explicito. Sin OrderBy, Postgres no garantiza orden estable y la
        // misma pagina podria devolver filas distintas entre llamadas.
        var items = await query
            .OrderByDescending(project => project.CreatedAt)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(project => new ProjectListItem(
                project.Id,
                project.Name,
                project.Description,
                project.StartDate,
                project.EndDate,
                project.StatusId,
                project.CreatedAt))
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        return new ListProjectsResponse(total, request.Page, request.PageSize, items);
    }

    /// <summary>
    /// Compone los filtros opcionales sobre la consulta base. Cada uno se aplica solo si viene.
    /// </summary>
    private static IQueryable<Project> ApplyFilters(IQueryable<Project> query, ListProjectsQuery request)
    {
        if (!string.IsNullOrWhiteSpace(request.Name))
        {
            // Se normalizan AMBOS lados con ToLower en vez de usar EF.Functions.ILike, que es lo
            // idiomatico en Npgsql pero no lo traduce el proveedor en memoria de las pruebas. Esta
            // forma da el mismo resultado observable en los dos (research.md R-01).
            var term = request.Name.ToLowerInvariant();
            query = query.Where(project => project.Name.ToLower().Contains(term));
        }

        if (request.StatusId is { } statusId)
        {
            query = query.Where(project => project.StatusId == statusId);
        }

        // Rango con ambos extremos incluidos (spec, A-6), y cada limite es independiente del otro.
        if (request.StartDateFrom is { } from)
        {
            query = query.Where(project => project.StartDate >= from);
        }

        if (request.StartDateTo is { } to)
        {
            query = query.Where(project => project.StartDate <= to);
        }

        return query;
    }
}
