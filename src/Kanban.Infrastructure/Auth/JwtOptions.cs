namespace Kanban.Infrastructure.Auth;

/// <summary>
/// Configuracion del token de sesion, seccion <c>Jwt</c>.
/// </summary>
public sealed class JwtOptions
{
    /// <summary>
    /// Nombre de la seccion de configuracion.
    /// </summary>
    public const string SectionName = "Jwt";

    /// <summary>
    /// Longitud minima exigida a la clave de firma. Por debajo de 32 bytes HS256 pierde margen de
    /// seguridad, asi que la Api rechaza arrancar.
    /// </summary>
    public const int MinimumSecretBytes = 32;

    /// <summary>
    /// Clave simetrica de firma. Llega por <c>Jwt__Secret</c>.
    /// </summary>
    public string Secret { get; set; } = string.Empty;

    /// <summary>
    /// Emisor esperado del token.
    /// </summary>
    public string Issuer { get; set; } = "flowboard";

    /// <summary>
    /// Audiencia esperada del token.
    /// </summary>
    public string Audience { get; set; } = "flowboard-clients";

    /// <summary>
    /// Vigencia del token en minutos. La consume el generador de tokens (prerrequisito DE-1); la
    /// validacion de expiracion la aplica el propio handler a partir del claim <c>exp</c>.
    /// </summary>
    public int LifetimeMinutes { get; set; } = 60;
}
