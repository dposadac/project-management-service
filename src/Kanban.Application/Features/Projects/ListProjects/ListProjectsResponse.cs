namespace Kanban.Application.Features.Projects.ListProjects;

/// <summary>
/// Pagina de resultados del listado de proyectos.
/// </summary>
/// <param name="Total">
/// Total de registros que cumplen el filtro, NO solo los de esta pagina. Es lo que permite al
/// cliente calcular cuantas paginas existen.
/// </param>
/// <param name="Page">Pagina devuelta, base 1.</param>
/// <param name="PageSize">Tamano de pagina aplicado.</param>
/// <param name="Items">Proyectos de esta pagina.</param>
public sealed record ListProjectsResponse(
    int Total,
    int Page,
    int PageSize,
    IReadOnlyList<ProjectListItem> Items);
