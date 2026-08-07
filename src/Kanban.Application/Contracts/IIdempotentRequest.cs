namespace Kanban.Application.Contracts;

/// <summary>
/// Marca una peticion como sujeta a idempotencia por clave de cliente.
/// <para>
/// La clave llega en la cabecera HTTP <c>Idempotency-Key</c>, pero entra al pipeline como una
/// propiedad mas: asi el Validator puede exigirla como a cualquier otro campo y ni el Handler ni
/// el <c>IdempotencyBehavior</c> necesitan conocer <c>HttpContext</c>.
/// </para>
/// <para>
/// Implementar esta interfaz es lo UNICO que hace falta para que una peticion pase por el
/// mecanismo: el behavior es generico y no enumera tipos concretos.
/// </para>
/// </summary>
public interface IIdempotentRequest
{
    /// <summary>
    /// Clave de idempotencia generada por el cliente.
    /// </summary>
    string IdempotencyKey { get; }
}
