using Kanban.Application.Contracts;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Kanban.Application.Features.Projects.DeleteProject;

/// <summary>
/// Controlador para la eliminacion de un proyecto.
/// </summary>
[ApiController]
[Authorize]
[Route("api/projects")]
[Produces("application/json")]
public sealed class DeleteProjectController(IMediator mediator) : ControllerBase
{
    private readonly IMediator _mediator = mediator;

    /// <summary>
    /// Elimina un proyecto existente.
    /// </summary>
    /// <remarks>
    /// Eliminacion fisica. Las asignaciones usuario-proyecto del proyecto se borran en cascada.
    ///
    /// La cabecera <c>Idempotency-Key</c> es obligatoria. Repetir la MISMA clave sobre el mismo
    /// identificador reproduce el 204 original, aunque el proyecto ya no exista: un reintento por
    /// corte de red no se confunde con un error. Una clave distinta sobre un proyecto ya eliminado
    /// responde 404.
    /// </remarks>
    /// <param name="id">Identificador del proyecto.</param>
    /// <param name="idempotencyKey">Clave de idempotencia generada por el cliente.</param>
    /// <param name="cancellationToken">Token de cancelacion.</param>
    /// <returns>Sin contenido.</returns>
    /// <response code="204">Proyecto eliminado, o 204 original reproducido en un replay. Sin cuerpo.</response>
    /// <response code="400">Falta la cabecera de idempotencia.</response>
    /// <response code="401">Peticion sin token valido en la cabecera Authorization.</response>
    /// <response code="404">No existe un proyecto con ese identificador, o ya se elimino.</response>
    /// <response code="409">La Idempotency-Key ya se uso sobre un proyecto diferente.</response>
    [HttpDelete("{id}", Name = "deleteProject")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DeleteAsync(
        Guid id,
        [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
        CancellationToken cancellationToken)
    {
        var command = new DeleteProjectCommand(id, idempotencyKey ?? string.Empty);

        await _mediator.Send(command, cancellationToken).ConfigureAwait(false);

        return NoContent();
    }
}
