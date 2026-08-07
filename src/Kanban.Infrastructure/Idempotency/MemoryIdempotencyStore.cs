using Kanban.Application.Contracts;
using Microsoft.Extensions.Caching.Memory;

namespace Kanban.Infrastructure.Idempotency;

/// <summary>
/// Almacen de idempotencia EN MEMORIA del proceso, sin respaldo en base de datos.
/// <para>
/// Limitaciones conocidas y aceptadas, no descuidos: los registros se pierden al reiniciar la Api,
/// y con mas de una instancia detras de un balanceador dos envios de la misma clave que caigan en
/// instancias distintas se ejecutan dos veces. Es el precio de no persistir.
/// </para>
/// <para>
/// La caducidad la aplica la propia cache con expiracion absoluta: una entrada vencida deja de
/// encontrarse sin que nadie la barra. No hay proceso de limpieza porque no hace falta.
/// </para>
/// </summary>
public sealed class MemoryIdempotencyStore : IIdempotencyStore
{
    /// <summary>
    /// Ventana de vigencia de una clave de idempotencia.
    /// </summary>
    public static readonly TimeSpan Lifetime = TimeSpan.FromHours(24);

    /// <summary>
    /// Numero de turnos independientes.
    /// <para>
    /// Se reparten las claves entre un numero FIJO de semaforos en vez de crear uno por clave. Un
    /// diccionario de semaforos por clave obligaria a contar referencias para poder retirarlos, y
    /// hacerlo mal filtra memoria en un almacen cuyo unico proposito es no persistir nada. El
    /// precio es que dos claves distintas pueden compartir turno y esperarse; como el tramo
    /// protegido es corto, no se nota.
    /// </para>
    /// </summary>
    private const int TurnCount = 64;

    private readonly SemaphoreSlim[] _turns;
    private readonly IMemoryCache _cache;

    /// <summary>
    /// Construye el almacen.
    /// </summary>
    /// <param name="cache">Cache en memoria del proceso.</param>
    public MemoryIdempotencyStore(IMemoryCache cache)
    {
        _cache = cache;
        _turns = new SemaphoreSlim[TurnCount];

        for (var index = 0; index < TurnCount; index++)
        {
            _turns[index] = new SemaphoreSlim(1, 1);
        }
    }

    /// <inheritdoc />
    public async Task<IDisposable> LockAsync(string scope, string key, CancellationToken cancellationToken)
    {
        var turn = _turns[TurnIndex(CacheKey(scope, key))];

        await turn.WaitAsync(cancellationToken).ConfigureAwait(false);

        return new Turn(turn);
    }

    /// <inheritdoc />
    public IdempotencyRecord? Find(string scope, string key) =>
        _cache.TryGetValue(CacheKey(scope, key), out IdempotencyRecord? record) ? record : null;

    /// <inheritdoc />
    public void Save(string scope, string key, IdempotencyRecord record) =>
        _cache.Set(CacheKey(scope, key), record, Lifetime);

    private static string CacheKey(string scope, string key) => $"idempotency:{scope}:{key}";

    /// <summary>
    /// Reparte una clave entre los turnos disponibles de forma estable dentro del proceso.
    /// </summary>
    private static int TurnIndex(string cacheKey) =>
        (int)((uint)StringComparer.Ordinal.GetHashCode(cacheKey) % TurnCount);

    /// <summary>
    /// Testigo que devuelve el turno al desecharse.
    /// </summary>
    private sealed class Turn : IDisposable
    {
        private readonly SemaphoreSlim _semaphore;
        private bool _released;

        public Turn(SemaphoreSlim semaphore)
        {
            _semaphore = semaphore;
        }

        public void Dispose()
        {
            // La guarda no es paranoia: soltar dos veces el mismo semaforo lo dejaria con mas
            // permisos de los que se crearon y el turno perderia su exclusividad para siempre.
            if (_released)
            {
                return;
            }

            _released = true;
            _semaphore.Release();
        }
    }
}
