using Kanban.Application.Contracts;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Kanban.Application.Features.Projects.CreateProject;

/// <summary>
/// Controlador para la creación de un proyecto.
/// </summary>
[ApiController]
[Authorize]
[Route("api/projects")]
[Produces("application/json")]
public sealed class CreateProjectController : ControllerBase
{
    private readonly IMediator _mediator;

    /// <summary>
    /// Construye el controlador.
    /// </summary>
    /// <param name="mediator">Bus de peticiones.</param>
    public CreateProjectController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Crear un proyecto.
    /// </summary>
    /// <remarks>
    /// El identificador lo genera el servidor: nunca se acepta uno enviado por el cliente.
    ///
    /// La cabecera <c>Idempotency-Key</c> es obligatoria. Repetir una clave ya usada con el mismo
    /// cuerpo devuelve la respuesta original sin crear un segundo proyecto; repetirla con un cuerpo
    /// distinto responde 409.
    /// </remarks>
    /// <param name="request">Datos del proyecto.</param>
    /// <param name="idempotencyKey">Clave de idempotencia generada por el cliente.</param>
    /// <param name="cancellationToken">Token de cancelacion.</param>
    /// <returns>El proyecto creado.</returns>
    /// <response code="201">Proyecto creado, o respuesta original reproducida en un replay.</response>
    /// <response code="400">Datos invalidos o falta la cabecera de idempotencia.</response>
    /// <response code="401">Peticion sin token valido en la cabecera Authorization.</response>
    /// <response code="409">La Idempotency-Key ya se uso con datos diferentes.</response>
    [HttpPost(Name = "createProject")]
    [ProducesResponseType(typeof(CreateProjectResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CreateProjectResponse>> CreateAsync(
        [FromBody] CreateProjectRequest request,
        [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var command = new CreateProjectCommand(
            request.Name,
            request.Description,
            request.StartDate,
            request.EndDate,
            request.StatusId,
            idempotencyKey ?? string.Empty);

        var response = await _mediator.Send(command, cancellationToken).ConfigureAwait(false);

        return StatusCode(StatusCodes.Status201Created, response);
    }
}
