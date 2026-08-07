using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Kanban.Application.Contracts;

namespace Kanban.Application.Behaviors;

/// <summary>
/// Calcula la huella estable del cuerpo de una peticion idempotente: SHA-256 en hexadecimal sobre
/// su representacion JSON canonica.
/// <para>
/// La huella es lo que separa un reenvio legitimo de una reutilizacion de la clave con datos
/// distintos. Por eso la normalizacion importa mas que el algoritmo: dos peticiones semanticamente
/// identicas DEBEN producir la misma huella aunque difieran en el desfase horario de sus fechas.
/// </para>
/// </summary>
internal static class IdempotencyFingerprint
{
    /// <summary>
    /// Opciones de serializacion canonica. Es <c>internal</c> y no <c>private</c> a proposito: con
    /// <c>private static readonly</c>, las reglas de nomenclatura de la solucion y StyleCop exigen
    /// capitalizaciones opuestas para el mismo campo y no hay nombre que satisfaga a ambas.
    /// </summary>
    internal static readonly JsonSerializerOptions CanonicalOptions = new()
    {
        TypeInfoResolver = new DefaultJsonTypeInfoResolver
        {
            Modifiers = { ExcludeIdempotencyKey }
        },
        Converters = { new UtcDateTimeOffsetJsonConverter() },
        WriteIndented = false
    };

    /// <summary>
    /// Calcula la huella de la peticion indicada.
    /// </summary>
    /// <param name="request">Peticion a resumir. Se serializa por su tipo en tiempo de ejecucion.</param>
    /// <returns>SHA-256 en hexadecimal del JSON canonico.</returns>
    public static string Compute(object request)
    {
        ArgumentNullException.ThrowIfNull(request);

        var canonical = JsonSerializer.Serialize(request, request.GetType(), CanonicalOptions);
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(canonical));

        return Convert.ToHexString(hash);
    }

    /// <summary>
    /// Excluye la propia clave de idempotencia del JSON canonico.
    /// <para>
    /// Sin esto la huella dependeria de la clave, que es constante dentro de un mismo registro y no
    /// aporta nada. Lo importante es que la huella describa el CUERPO y solo el cuerpo: es lo que
    /// se compara para decidir entre reproducir y rechazar.
    /// </para>
    /// </summary>
    private static void ExcludeIdempotencyKey(JsonTypeInfo typeInfo)
    {
        if (typeInfo.Kind != JsonTypeInfoKind.Object)
        {
            return;
        }

        var key = typeInfo.Properties
            .FirstOrDefault(property => string.Equals(
                property.Name,
                nameof(IIdempotentRequest.IdempotencyKey),
                StringComparison.Ordinal));

        if (key is not null)
        {
            typeInfo.Properties.Remove(key);
        }
    }
}
