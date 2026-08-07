namespace Kanban.Application.Contracts;

/// <summary>
/// Almacen de las respuestas ya producidas por peticiones idempotentes.
/// <para>
/// Deliberadamente NO es persistente: la implementacion vive en memoria del proceso. Por eso el
/// contrato es sincrono salvo la toma de turno, y por eso guarda el objeto de respuesta en vez de
/// un JSON serializado.
/// </para>
/// <para>
/// Todas las operaciones se ubican bajo un ambito (<c>scope</c>) que identifica la operacion. Sin
/// el, una misma clave usada contra dos endpoints distintos colisionaria y el segundo recibiria la
/// respuesta del primero.
/// </para>
/// </summary>
public interface IIdempotencyStore
{
    /// <summary>
    /// Toma el turno exclusivo de una clave y lo mantiene hasta que se libera el resultado.
    /// <para>
    /// Es lo que cierra la carrera del doble envio: sin turno, dos peticiones simultaneas con la
    /// misma clave consultarian el almacen vacio a la vez y ambas ejecutarian el caso de uso. La
    /// version persistente resolvia esto con la unicidad de la clave primaria; en memoria hay que
    /// serializar el tramo a mano.
    /// </para>
    /// </summary>
    /// <param name="scope">Identificador de la operacion.</param>
    /// <param name="key">Clave de idempotencia del cliente.</param>
    /// <param name="cancellationToken">Token de cancelacion.</param>
    /// <returns>Un testigo que libera el turno al desecharse.</returns>
    Task<IDisposable> LockAsync(string scope, string key, CancellationToken cancellationToken);

    /// <summary>
    /// Busca el resultado guardado para una clave.
    /// </summary>
    /// <param name="scope">Identificador de la operacion.</param>
    /// <param name="key">Clave de idempotencia del cliente.</param>
    /// <returns>El registro, o <c>null</c> si la clave nunca se uso o si ya caduco.</returns>
    IdempotencyRecord? Find(string scope, string key);

    /// <summary>
    /// Guarda el resultado de una ejecucion para poder reproducirlo.
    /// </summary>
    /// <param name="scope">Identificador de la operacion.</param>
    /// <param name="key">Clave de idempotencia del cliente.</param>
    /// <param name="record">Huella y respuesta a congelar.</param>
    void Save(string scope, string key, IdempotencyRecord record);
}
