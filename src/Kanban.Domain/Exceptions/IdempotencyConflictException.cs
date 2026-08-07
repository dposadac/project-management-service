namespace Kanban.Domain.Exceptions;

/// <summary>
/// Una <c>Idempotency-Key</c> ya usada se reenvio acompanada de un cuerpo distinto al original
/// (spec, FR-005).
/// <para>
/// Es un conflicto, no un error de validacion: los datos enviados pueden ser perfectamente
/// validos. Lo que falla es reutilizar una clave para crear algo diferente, que es justo lo que la
/// idempotencia debe impedir.
/// </para>
/// </summary>
public sealed class IdempotencyConflictException : Exception
{
    /// <summary>
    /// Mensaje por defecto, en espanol, dirigido al usuario final.
    /// </summary>
    public const string DefaultMessage =
        "La Idempotency-Key ya fue utilizada previamente con datos diferentes.";

    /// <summary>
    /// Crea la excepcion con el mensaje por defecto.
    /// </summary>
    public IdempotencyConflictException()
        : base(DefaultMessage)
    {
    }

    /// <summary>
    /// Crea la excepcion con un mensaje propio.
    /// </summary>
    /// <param name="message">Mensaje legible en espanol.</param>
    public IdempotencyConflictException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// Crea la excepcion con mensaje y causa subyacente.
    /// </summary>
    /// <param name="message">Mensaje legible en espanol.</param>
    /// <param name="innerException">Excepcion original.</param>
    public IdempotencyConflictException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
