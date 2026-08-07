namespace Kanban.Domain.Exceptions;

/// <summary>
/// Violacion de una invariante de negocio detectada por la propia entidad de dominio.
/// <para>
/// Existe para que reglas como "la fecha de fin no puede ser anterior a la de inicio" vivan dentro
/// de la entidad y tengan UNA sola fuente de verdad, en vez de duplicarse como validacion externa
/// (spec, FR-019).
/// </para>
/// <para>
/// <see cref="Field"/> lleva el nombre del campo culpable en camelCase, tal como lo expone el
/// contrato HTTP. Es lo que permite que la capa de comunicacion traduzca esta excepcion a un 400
/// con <c>details[].field</c> sin tener que interpretar el texto del mensaje.
/// </para>
/// </summary>
public class DomainException : Exception
{
    /// <summary>
    /// Crea la excepcion sin campo asociado.
    /// </summary>
    public DomainException()
    {
    }

    /// <summary>
    /// Crea la excepcion con un mensaje en espanol dirigido al usuario final.
    /// </summary>
    /// <param name="message">Mensaje legible.</param>
    public DomainException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// Crea la excepcion con mensaje y causa subyacente.
    /// </summary>
    /// <param name="message">Mensaje legible.</param>
    /// <param name="innerException">Excepcion original.</param>
    public DomainException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    /// <summary>
    /// Crea la excepcion indicando que campo del contrato la provoco.
    /// </summary>
    /// <param name="message">Mensaje legible en espanol.</param>
    /// <param name="field">Nombre del campo en camelCase, tal como lo expone la Api.</param>
    public DomainException(string message, string field)
        : base(message)
    {
        Field = field;
    }

    /// <summary>
    /// Obtiene el campo del contrato que provoco la violacion, en camelCase, o <c>null</c> si la
    /// regla no es atribuible a un campo concreto.
    /// </summary>
    public string? Field { get; }
}
