using Kanban.Application.Contracts;
using MediatR;

namespace Kanban.Application.Features.Projects.DeleteProject;

/// <summary>
/// Peticion de eliminacion de un proyecto.
/// <para>
/// No devuelve resultado: la operacion responde 204 sin cuerpo, asi que el Command implementa
/// <see cref="IRequest"/> sin tipo de retorno y el slice no necesita un Response propio.
/// </para>
/// <para>
/// La clave de idempotencia cambia lo que ve el cliente al repetir: sin ella, el segundo intento
/// responde 404 porque el proyecto ya no esta; con la MISMA clave, se reproduce el 204 original. Un
/// reintento por corte de red deja de parecer un error.
/// </para>
/// </summary>
/// <param name="Id">Identificador del proyecto a eliminar.</param>
/// <param name="IdempotencyKey">Clave de idempotencia enviada por el cliente en la cabecera.</param>
public sealed record DeleteProjectCommand(Guid Id, string IdempotencyKey) : IRequest, IIdempotentRequest;
