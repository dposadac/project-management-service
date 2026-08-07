using Kanban.Application.Contracts;
using MediatR;

namespace Kanban.Application.Features.Projects.CreateProject;

/// <summary>
/// Peticion de creacion de un proyecto.
/// <para>
/// <see cref="IdempotencyKey"/> llega desde la cabecera HTTP <c>Idempotency-Key</c>, pero entra
/// aqui como una propiedad mas: asi el Validator puede exigirla como a cualquier otro campo y el
/// Handler nunca necesita conocer <c>HttpContext</c> (research.md R-04).
/// </para>
/// <para>
/// Declarar <see cref="IIdempotentRequest"/> es lo unico que engancha este Command al
/// <c>IdempotencyBehavior</c>. El Handler no participa en la idempotencia.
/// </para>
/// </summary>
/// <param name="Name">Nombre del proyecto. Entre 1 y 200 caracteres, no solo espacios.</param>
/// <param name="Description">Descripcion del proyecto. Entre 1 y 2000 caracteres.</param>
/// <param name="StartDate">Fecha de inicio.</param>
/// <param name="EndDate">Fecha de fin. La entidad de dominio exige que sea >= StartDate.</param>
/// <param name="StatusId">Identificador de un estado existente en el catalogo.</param>
/// <param name="IdempotencyKey">Clave de idempotencia enviada por el cliente.</param>
public sealed record CreateProjectCommand(
    string Name,
    string Description,
    DateTimeOffset StartDate,
    DateTimeOffset EndDate,
    Guid StatusId,
    string IdempotencyKey) : IRequest<CreateProjectResponse>, IIdempotentRequest;
