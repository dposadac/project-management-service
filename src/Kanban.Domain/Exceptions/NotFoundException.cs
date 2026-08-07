namespace Kanban.Domain.Exceptions;

/// <summary>
/// El recurso solicitado no existe.
/// <para>
/// La lanza el Handler cuando una operacion apunta a un identificador inexistente. Es el mecanismo
/// que permite al caso de uso expresar "no existe" sin conocer codigos HTTP: la traduccion a 404 es
/// responsabilidad exclusiva de la capa de comunicacion (research.md R-05).
/// </para>
/// </summary>
public sealed class NotFoundException : Exception
{
    /// <summary>
    /// Mensaje por defecto, en espanol, dirigido al usuario final.
    /// <para>
    /// Es deliberadamente identico para un proyecto que nunca existio y para uno ya eliminado: el
    /// estado final observable es el mismo, y distinguirlos no aporta valor al cliente.
    /// </para>
    /// </summary>
    public const string ProjectMessage = "No se encontro el proyecto solicitado.";

    /// <summary>
    /// Crea la excepcion con el mensaje por defecto de proyecto no encontrado.
    /// </summary>
    public NotFoundException()
        : base(ProjectMessage)
    {
    }

    /// <summary>
    /// Crea la excepcion con un mensaje propio.
    /// </summary>
    /// <param name="message">Mensaje legible en espanol.</param>
    public NotFoundException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// Crea la excepcion con mensaje y causa subyacente.
    /// </summary>
    /// <param name="message">Mensaje legible en espanol.</param>
    /// <param name="innerException">Excepcion original.</param>
    public NotFoundException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
