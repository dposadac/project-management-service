namespace Kanban.Application.Contracts;

/// <summary>
/// Resultado ya producido por una peticion idempotente, listo para reproducirse.
/// </summary>
/// <param name="Fingerprint">
/// Huella del cuerpo de la peticion original. Permite distinguir un reenvio legitimo (misma
/// huella, se reproduce) de una reutilizacion de la clave con datos distintos (huella distinta,
/// es conflicto).
/// </param>
/// <param name="Response">
/// Respuesta original COMPLETA, congelada. Se guarda el objeto tal cual y nunca se vuelve a
/// consultar la base: un replay devuelve la foto del momento en que se ejecuto, aunque el recurso
/// se haya modificado o eliminado despues. Es <c>null</c> solo si el caso de uso no produjo
/// resultado.
/// </param>
public sealed record IdempotencyRecord(string Fingerprint, object? Response);
