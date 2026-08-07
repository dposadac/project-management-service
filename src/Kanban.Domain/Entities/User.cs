namespace Kanban.Domain.Entities;

/// <summary>
/// Persona que puede autenticarse en Flowboard. Refleja la tabla <c>usuarios</c>.
/// </summary>
public sealed class User
{
    public Guid Id { get; set; }

    public string Email { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public string DisplayName { get; set; } = string.Empty;

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset? UpdatedAt { get; set; }

    /// <summary>
    /// Proyectos en los que participa el usuario, a traves de la tabla puente
    /// <c>usuarios_proyectos</c>. Es el lado inverso de <see cref="ProjectUser.User"/>.
    /// </summary>
    public ICollection<ProjectUser> ProjectUsers { get; } = new List<ProjectUser>();
}
