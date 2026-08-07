using Kanban.Application.Contracts;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Kanban.Application.Features.Projects.ListProjects;

/// <summary>
/// Controlador para la consulta de proyecto.
/// </summary>
[ApiController]
[Authorize]
[Route("api/projects")]
[Produces("application/json")]
public sealed class ListProjectsController : ControllerBase
{
    private readonly IMediator _mediator;

    /// <summary>
    /// Construye el controlador.
    /// </summary>
    /// <param name="mediator">Bus de peticiones.</param>
    public ListProjectsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Lista proyectos con filtros y paginacion opcionales.
    /// </summary>
    /// <param name="query">Filtros y paginacion.</param>
    /// <param name="idempotencyKey">Clave de idempotencia generada por el cliente.</param>
    /// <param name="cancellationToken">Token de cancelacion.</param>
    /// <returns>Pagina de resultados.</returns>
    /// <response code="200">Pagina de proyectos que cumplen el filtro, o respuesta original reproducida.</response>
    /// <response code="400">Parametros invalidos o falta la cabecera de idempotencia.</response>
    /// <response code="401">Peticion sin token valido en la cabecera Authorization.</response>
    /// <response code="409">La Idempotency-Key ya se uso con filtros diferentes.</response>
    [HttpGet(Name = "listProjects")]
    [ProducesResponseType(typeof(ListProjectsResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ListProjectsResponse>> ListAsync(
        [FromQuery] ListProjectsQuery query,
        [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);

        var request = query with { IdempotencyKey = idempotencyKey ?? string.Empty };

        var response = await _mediator.Send(request, cancellationToken).ConfigureAwait(false);

        return Ok(response);
    }
}
