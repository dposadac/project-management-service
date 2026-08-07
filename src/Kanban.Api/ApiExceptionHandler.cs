using System.Globalization;
using System.Text.Json.Serialization;
using FluentValidation;
using Kanban.Application.Contracts;
using Kanban.Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;

namespace Kanban.Api;

/// <summary>
/// Traduce las excepciones del dominio y del pipeline a respuestas HTTP.
/// Es middleware puro: no contiene logica de negocio, solo el mapeo excepcion -> codigo, que es
/// responsabilidad de la capa de comunicacion (Principio I).
/// <para>
/// El cuerpo emitido sigue el formato estandar de la HU (FR-026) y NO el <c>ProblemDetails</c> de
/// RFC 7807: el contrato exige las claves <c>status</c>, <c>error</c>, <c>message</c> y
/// <c>details</c>, con <c>details</c> como arreglo de objetos y los nombres de campo en camelCase.
/// Son estructuras incompatibles, y el contrato documentado manda.
/// </para>
/// <para>
/// Limitacion conocida: el 401 por ausencia de token lo emite el middleware de autenticacion ANTES
/// de llegar aqui, asi que no pasa por este formato. Darle la misma forma exige configurar los
/// eventos del esquema JWT, trabajo que pertenece al prerrequisito DE-1 y no a esta HU.
/// </para>
/// </summary>
public sealed class ApiExceptionHandler : IExceptionHandler
{
    private const string ValidationErrorCode = "ValidationError";
    private const string ValidationMessage = "Los datos enviados no son validos.";

    private readonly ILogger<ApiExceptionHandler> _logger;

    /// <summary>
    /// Crea el manejador con su registro de eventos.
    /// </summary>
    /// <param name="logger">Registro de diagnostico.</param>
    public ApiExceptionHandler(ILogger<ApiExceptionHandler> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Intenta convertir la excepcion en una respuesta HTTP conocida.
    /// </summary>
    /// <param name="httpContext">Contexto de la peticion.</param>
    /// <param name="exception">Excepcion capturada.</param>
    /// <param name="cancellationToken">Token de cancelacion.</param>
    /// <returns><c>true</c> si la excepcion fue manejada.</returns>
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(httpContext);

        switch (exception)
        {
            case ValidationException validationException:
                await WriteAsync(
                    httpContext,
                    StatusCodes.Status400BadRequest,
                    ValidationErrorCode,
                    ValidationMessage,
                    ToDetails(validationException),
                    cancellationToken).ConfigureAwait(false);
                return true;

            case DomainException domainException:
                // Una invariante de dominio violada es, de cara al cliente, un dato invalido: se
                // presenta igual que un fallo del Validator para que no tenga que distinguir en
                // que capa se rechazo su peticion.
                await WriteAsync(
                    httpContext,
                    StatusCodes.Status400BadRequest,
                    ValidationErrorCode,
                    ValidationMessage,
                    ToDetails(domainException),
                    cancellationToken).ConfigureAwait(false);
                return true;

            case NotFoundException notFoundException:
                await WriteAsync(
                    httpContext,
                    StatusCodes.Status404NotFound,
                    "NotFound",
                    notFoundException.Message,
                    details: null,
                    cancellationToken).ConfigureAwait(false);
                return true;

            case IdempotencyConflictException conflictException:
                // 409 y no 400: los datos enviados pueden ser validos; lo que falla es reutilizar
                // una clave para crear algo distinto.
                await WriteAsync(
                    httpContext,
                    StatusCodes.Status409Conflict,
                    "Conflict",
                    conflictException.Message,
                    details: null,
                    cancellationToken).ConfigureAwait(false);
                return true;

            case InvalidCredentialsException:
                // Sin detalle adicional: la respuesta es identica para correo inexistente y para
                // contrasena incorrecta.
                await WriteAsync(
                    httpContext,
                    StatusCodes.Status401Unauthorized,
                    "Unauthorized",
                    InvalidCredentialsException.GenericMessage,
                    details: null,
                    cancellationToken).ConfigureAwait(false);
                return true;

            default:
                _logger.LogError(exception, "Excepcion no controlada");
                return false;
        }
    }

    /// <summary>
    /// Convierte los fallos de FluentValidation en el arreglo <c>details</c> del contrato.
    /// </summary>
    private static IReadOnlyList<ApiErrorDetail> ToDetails(ValidationException exception) =>
        exception.Errors
            .Select(failure => new ApiErrorDetail(
                ToCamelCase(failure.PropertyName),
                failure.ErrorMessage))
            .ToList();

    /// <summary>
    /// Convierte una violacion de invariante de dominio en el arreglo <c>details</c>. Si la
    /// excepcion no identifica un campo concreto, no se emite detalle: <c>message</c> basta.
    /// </summary>
    private static IReadOnlyList<ApiErrorDetail>? ToDetails(DomainException exception) =>
        string.IsNullOrEmpty(exception.Field)
            ? null
            : new[] { new ApiErrorDetail(exception.Field, exception.Message) };

    /// <summary>
    /// Pasa un nombre de propiedad de PascalCase a camelCase.
    /// <para>
    /// FluentValidation entrega el nombre tal como esta declarado en el Command (<c>EndDate</c>),
    /// pero el contrato expone las propiedades en camelCase (<c>endDate</c>). Sin esta conversion,
    /// el cliente recibiria un nombre de campo que no existe en el cuerpo que el mismo envio.
    /// </para>
    /// </summary>
    private static string ToCamelCase(string propertyName)
    {
        if (string.IsNullOrEmpty(propertyName) || char.IsLower(propertyName[0]))
        {
            return propertyName;
        }

        return string.Create(
            propertyName.Length,
            propertyName,
            (destination, source) =>
            {
                source.AsSpan().CopyTo(destination);
                destination[0] = char.ToLower(source[0], CultureInfo.InvariantCulture);
            });
    }

    private static async Task WriteAsync(
        HttpContext httpContext,
        int statusCode,
        string error,
        string message,
        IReadOnlyList<ApiErrorDetail>? details,
        CancellationToken cancellationToken)
    {
        var body = new ApiError(statusCode, error, message, details);

        httpContext.Response.StatusCode = statusCode;
        await httpContext.Response.WriteAsJsonAsync(
            body,
            options: null,
            contentType: "application/json",
            cancellationToken).ConfigureAwait(false);
    }
}
