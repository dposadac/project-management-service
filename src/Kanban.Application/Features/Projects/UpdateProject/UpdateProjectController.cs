using Kanban.Application.Contracts;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Kanban.Application.Features.Projects.UpdateProject;

/// <summary>
/// Adaptador HTTP del slice de actualizacion de proyectos.
/// </summary>
[ApiController]
[Authorize]
[Route("api/projects")]
[Produces("application/json")]
public sealed class UpdateProjectController : ControllerBase
{
    private readonly IMediator _mediator;

    /// <summary>
    /// Construye el controlador.
    /// </summary>
    /// <param name="mediator">Bus de peticiones.</param>
    public UpdateProjectController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Reemplaza por completo un proyecto existente.
    /// </summary>
    /// <param name="id">Identificador del proyecto.</param>
    /// <param name="request">Datos nuevos del proyecto.</param>
    /// <param name="idempotencyKey">Clave de idempotencia generada por el cliente.</param>
    /// <param name="cancellationToken">Token de cancelacion.</param>
    /// <returns>El proyecto actualizado.</returns>
    /// <response code="200">Proyecto actualizado, o respuesta original reproducida en un replay.</response>
    /// <response code="400">Datos invalidos o falta la cabecera de idempotencia.</response>
    /// <response code="401">Peticion sin token valido en la cabecera Authorization.</response>
    /// <response code="404">No existe un proyecto con ese identificador.</response>
    /// <response code="409">La Idempotency-Key ya se uso con datos diferentes.</response>
    [HttpPut("{id}", Name = "updateProject")]
    [ProducesResponseType(typeof(UpdateProjectResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UpdateProjectResponse>> UpdateAsync(
        Guid id,
        [FromBody] UpdateProjectRequest request,
        [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var command = new UpdateProjectCommand(
            id,
            request.Name,
            request.Description,
            request.StartDate,
            request.EndDate,
            request.StatusId,
            idempotencyKey ?? string.Empty);

        var response = await _mediator.Send(command, cancellationToken).ConfigureAwait(false);

        return Ok(response);
    }
}
