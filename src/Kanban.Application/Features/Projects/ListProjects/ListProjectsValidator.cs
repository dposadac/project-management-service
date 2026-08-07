using FluentValidation;
using Kanban.Application.Contracts;

namespace Kanban.Application.Features.Projects.ListProjects;

/// <summary>
/// Valida los parametros de consulta del listado.
/// <para>
/// No valida que el estado exista: en un filtro, un estado inexistente simplemente no devuelve
/// resultados, que es una respuesta legitima. Exigir su existencia convertiria una busqueda vacia
/// en un error.
/// </para>
/// </summary>
public sealed class ListProjectsValidator : AbstractValidator<ListProjectsQuery>
{
    /// <summary>
    /// Tamano maximo de pagina admitido (spec, FR-011).
    /// </summary>
    public const int MaxPageSize = 100;

    /// <summary>
    /// Construye el validador.
    /// </summary>
    public ListProjectsValidator()
    {
        RuleFor(query => query.IdempotencyKey).ValidIdempotencyKey();

        RuleFor(query => query.Page)
            .GreaterThanOrEqualTo(1).WithMessage("La pagina debe ser mayor o igual a 1.");

        RuleFor(query => query.PageSize)
            .InclusiveBetween(1, MaxPageSize)
            .WithMessage($"El tamano de pagina debe estar entre 1 y {MaxPageSize}.");

        RuleFor(query => query.StartDateTo)
            .GreaterThanOrEqualTo(query => query.StartDateFrom)
            .When(query => query.StartDateFrom.HasValue && query.StartDateTo.HasValue)
            .WithMessage("El rango de fechas es invalido: la fecha inicial no puede ser posterior a la final.");
    }
}
