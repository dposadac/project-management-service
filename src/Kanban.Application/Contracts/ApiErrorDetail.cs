namespace Kanban.Application.Contracts;

/// <summary>
/// Detalle de un campo invalido concreto dentro de un <see cref="ApiError"/>.
/// </summary>
/// <param name="Field">
/// Nombre del campo en camelCase, igual que en el contrato de datos expuesto. NEVER en PascalCase:
/// el cliente debe poder localizar el campo en el mismo cuerpo que envio.
/// </param>
/// <param name="Message">Mensaje especifico en espanol.</param>
public sealed record ApiErrorDetail(string Field, string Message);
