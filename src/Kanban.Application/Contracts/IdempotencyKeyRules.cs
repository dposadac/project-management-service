using FluentValidation;

namespace Kanban.Application.Contracts;

/// <summary>
/// Regla de formato unica para la cabecera <c>Idempotency-Key</c>.
/// <para>
/// Vive aqui y no repetida en cada Validator porque los cuatro endpoints exigen exactamente lo
/// mismo. Duplicarla haria que un cambio de limite quedase aplicado a medias, con un endpoint
/// aceptando lo que otro rechaza.
/// </para>
/// </summary>
public static class IdempotencyKeyRules
{
    /// <summary>
    /// Longitud maxima admitida para la clave.
    /// </summary>
    public const int MaxLength = 200;

    /// <summary>
    /// Exige una clave de idempotencia presente y de longitud razonable.
    /// </summary>
    /// <typeparam name="T">Tipo de la peticion validada.</typeparam>
    /// <param name="rule">Constructor de regla sobre la propiedad de la clave.</param>
    /// <returns>La regla, para poder encadenarla.</returns>
    public static IRuleBuilderOptions<T, string> ValidIdempotencyKey<T>(this IRuleBuilder<T, string> rule)
        where T : IIdempotentRequest
    {
        ArgumentNullException.ThrowIfNull(rule);

        return rule
            .NotEmpty().WithMessage("La cabecera Idempotency-Key es obligatoria.")
            .MaximumLength(MaxLength)
            .WithMessage($"La cabecera Idempotency-Key no puede superar los {MaxLength} caracteres.");
    }
}
