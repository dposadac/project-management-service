using Kanban.Application.Contracts;
using Kanban.Domain.Exceptions;
using MediatR;

namespace Kanban.Application.Behaviors;

/// <summary>
/// Aplica idempotencia por cabecera a TODA peticion que implemente <see cref="IIdempotentRequest" />.
/// <para>
/// Es el unico sitio donde vive la regla, y por eso los Handlers no saben nada de ella: un slice
/// nuevo hereda el comportamiento con solo declarar la interfaz en su Command o Query.
/// </para>
/// <para>
/// Va DESPUES de <c>ValidationBehavior</c> en el pipeline, y no es un detalle de orden: una
/// peticion invalida no debe consumir la clave, porque el cliente tiene que poder corregir el
/// cuerpo y reintentar con la misma. Por el mismo motivo solo se guarda el resultado de una
/// ejecucion que termino bien: si el Handler lanza, la clave queda libre.
/// </para>
/// </summary>
/// <typeparam name="TRequest">Tipo de la peticion.</typeparam>
/// <typeparam name="TResponse">Tipo de la respuesta.</typeparam>
public sealed class IdempotencyBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly IIdempotencyStore _store;

    /// <summary>
    /// Construye el behavior.
    /// </summary>
    /// <param name="store">Almacen en memoria de respuestas ya producidas.</param>
    public IdempotencyBehavior(IIdempotencyStore store)
    {
        _store = store;
    }

    /// <summary>
    /// Reproduce la respuesta original si la clave ya se uso, o ejecuta y la congela si no.
    /// </summary>
    /// <param name="request">Peticion en curso.</param>
    /// <param name="next">Siguiente eslabon del pipeline.</param>
    /// <param name="cancellationToken">Token de cancelacion.</param>
    /// <returns>La respuesta del Handler, o la original congelada en caso de replay.</returns>
    /// <exception cref="IdempotencyConflictException">
    /// Si la clave ya se uso con un cuerpo distinto.
    /// </exception>
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(next);

        // Una peticion sin clave pasa de largo. No es una puerta trasera: los Validators de los
        // slices idempotentes la exigen y rechazan con 400 antes de llegar aqui. Esta guarda es lo
        // que permite que el behavior este registrado para TODAS las peticiones sin estorbar a las
        // que no la usan.
        if (request is not IIdempotentRequest idempotent ||
            string.IsNullOrWhiteSpace(idempotent.IdempotencyKey))
        {
            return await next().ConfigureAwait(false);
        }

        // El ambito es el tipo de la peticion: la misma clave contra POST y contra DELETE son dos
        // registros distintos, no una colision.
        var scope = typeof(TRequest).FullName ?? typeof(TRequest).Name;
        var fingerprint = IdempotencyFingerprint.Compute(request);

        // El turno cubre consulta, ejecucion y guardado como un solo tramo. Sin el, dos envios
        // simultaneos de la misma clave verian ambos el almacen vacio y ejecutarian los dos.
        using var turn = await _store
            .LockAsync(scope, idempotent.IdempotencyKey, cancellationToken)
            .ConfigureAwait(false);

        var stored = _store.Find(scope, idempotent.IdempotencyKey);

        if (stored is not null)
        {
            if (!string.Equals(stored.Fingerprint, fingerprint, StringComparison.Ordinal))
            {
                throw new IdempotencyConflictException();
            }

            // Se devuelve el objeto guardado TAL CUAL, sin releer nada: el replay es una foto del
            // momento de la ejecucion original, no el estado vigente del recurso.
            return (TResponse)stored.Response!;
        }

        var response = await next().ConfigureAwait(false);

        _store.Save(
            scope,
            idempotent.IdempotencyKey,
            new IdempotencyRecord(fingerprint, response));

        return response;
    }
}
