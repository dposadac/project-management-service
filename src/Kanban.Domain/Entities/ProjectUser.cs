namespace Kanban.Domain.Entities;

/// <summary>
/// Asignacion de un usuario a un proyecto. Refleja la tabla puente <c>usuarios_proyectos</c>,
/// cuya clave primaria es compuesta (<c>usuario_id</c>, <c>proyecto_id</c>).
/// <para>
/// Se modela como entidad explicita y no como relacion muchos-a-muchos implicita porque la tabla
/// existe en el esquema y HUs futuras pueden anadirle columnas propias (ej. rol dentro del
/// proyecto) sin rehacer el mapeo.
/// </para>
/// </summary>
public sealed class ProjectUser
{
    public Guid UserId { get; private set; }

    public Guid ProjectId { get; private set; }

    public User User { get; private set; } = null!;

    public Project Project { get; private set; } = null!;
}
