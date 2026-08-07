using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Kanban.Application.Behaviors;

/// <summary>
/// Escribe cualquier <see cref="DateTimeOffset" /> normalizado a UTC en formato invariante.
/// <para>
/// Existe solo para el calculo de la huella de idempotencia. El serializador por defecto conserva
/// el desfase horario del cliente, de modo que <c>2026-08-01T00:00:00Z</c> y
/// <c>2026-08-01T02:00:00+02:00</c> —el MISMO instante— producirian huellas distintas y un reenvio
/// legitimo se rechazaria con un 409 falso.
/// </para>
/// </summary>
internal sealed class UtcDateTimeOffsetJsonConverter : JsonConverter<DateTimeOffset>
{
    public override DateTimeOffset Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options) =>
        reader.GetDateTimeOffset();

    public override void Write(
        Utf8JsonWriter writer,
        DateTimeOffset value,
        JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(writer);

        writer.WriteStringValue(value.ToUniversalTime().ToString("O", CultureInfo.InvariantCulture));
    }
}
