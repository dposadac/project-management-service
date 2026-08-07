using System.Text.Json.Serialization;

namespace Kanban.Application.Contracts;

/// <summary>
/// Cuerpo estandar de error de la Api (spec, FR-026). Aplica a 400, 401, 404 y 409.
/// <para>
/// No es <c>ProblemDetails</c> de RFC 7807: la HU define una forma propia con <c>error</c> como
/// identificador estable y <c>details</c> como arreglo de objetos, incompatible con el diccionario
/// <c>errors</c> del estandar.
/// </para>
/// </summary>
/// <param name="Status">Codigo HTTP, identico al de la respuesta.</param>
/// <param name="Error">Identificador corto y estable del tipo de error, en PascalCase e ingles.</param>
/// <param name="Message">Mensaje legible en espanol para el usuario final.</param>
/// <param name="Details">
/// Solo presente en errores de validacion con campos concretos invalidos. El atributo
/// <see cref="JsonIgnoreAttribute"/> lo omite del JSON cuando es nulo: el contrato exige que en
/// 401, 404 y 409 la clave este AUSENTE, no presente con valor nulo.
/// </param>
public sealed record ApiError(
    int Status,
    string Error,
    string Message,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    IReadOnlyList<ApiErrorDetail>? Details);
