using Kanban.Domain.Exceptions;

namespace Kanban.Domain.Entities;

/// <summary>
/// Proyecto agil de Flowboard. Refleja la tabla <c>proyectos</c>.
/// <para>
/// Los tipos de fecha son <see cref="DateTimeOffset"/> y no <see cref="DateTime"/> porque las
/// columnas son <c>timestamptz</c>: la fecha no debe depender de la zona horaria del contenedor.
/// </para>
/// <para>
/// Esta entidad es la UNICA fuente de verdad de la invariante <c>EndDate &gt;= StartDate</c>
/// (spec, FR-019). Ningun Validator, Handler ni Controller la duplica: quien quiera crear o
/// modificar un proyecto pasa obligatoriamente por el constructor o por <see cref="Update"/>, y
/// ambos la aplican.
/// </para>
/// </summary>
public sealed class Project
{
    /// <summary>
    /// Mensaje en espanol de la invariante de fechas, dirigido al usuario final.
    /// </summary>
    public const string InvalidDateRangeMessage =
        "La fecha de fin no puede ser anterior a la fecha de inicio.";

    /// <summary>
    /// Nombre del campo culpable en el contrato HTTP, en camelCase. Permite que la capa de
    /// comunicacion construya <c>details[].field</c> sin interpretar el texto del mensaje.
    /// </summary>
    private const string EndDateField = "endDate";

    /// <summary>
    /// Crea un proyecto valido.
    /// </summary>
    /// <param name="name">Nombre del proyecto.</param>
    /// <param name="description">Descripcion del proyecto.</param>
    /// <param name="startDate">Fecha de inicio.</param>
    /// <param name="endDate">Fecha de fin; igual o posterior a <paramref name="startDate"/>.</param>
    /// <param name="statusId">Identificador del estado del catalogo.</param>
    /// <exception cref="DomainException">Si la fecha de fin es anterior a la de inicio.</exception>
    public Project(
        string name,
        string description,
        DateTimeOffset startDate,
        DateTimeOffset endDate,
        Guid statusId)
    {
        EnsureDatesAreValid(startDate, endDate);

        Id = Guid.NewGuid();
        Name = name;
        Description = description;
        StartDate = startDate;
        EndDate = endDate;
        StatusId = statusId;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    /// <summary>
    /// Constructor sin parametros que EF Core usa para materializar filas. NEVER se invoca desde
    /// codigo de aplicacion: crear un proyecto sin pasar por la invariante es exactamente lo que
    /// esta entidad impide.
    /// </summary>
    private Project()
    {
    }

    public Guid Id { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string Description { get; private set; } = string.Empty;

    public DateTimeOffset StartDate { get; private set; }

    public DateTimeOffset EndDate { get; private set; }

    public Guid StatusId { get; private set; }

    /// <summary>
    /// Estado del proyecto. Referencia obligatoria al catalogo <c>estados</c>.
    /// </summary>
    public StatusProject Status { get; private set; } = null!;

    public DateTimeOffset CreatedAt { get; private set; }

    /// <summary>
    /// Nulo mientras el proyecto no se haya actualizado nunca (la columna admite NULL).
    /// </summary>
    public DateTimeOffset? UpdatedAt { get; private set; }

    /// <summary>
    /// Usuarios asignados al proyecto, a traves de la tabla puente <c>usuarios_proyectos</c>.
    /// Es el lado inverso de <see cref="ProjectUser.Project"/>.
    /// </summary>
    public ICollection<ProjectUser> ProjectUsers { get; } = new List<ProjectUser>();

    /// <summary>
    /// Reemplaza por completo los datos del proyecto. No es una modificacion parcial: quien llama
    /// envia todos los campos (spec, A-3).
    /// </summary>
    /// <param name="name">Nuevo nombre.</param>
    /// <param name="description">Nueva descripcion.</param>
    /// <param name="startDate">Nueva fecha de inicio.</param>
    /// <param name="endDate">Nueva fecha de fin; igual o posterior a <paramref name="startDate"/>.</param>
    /// <param name="statusId">Nuevo estado. Cualquier transicion es valida (spec, FR-020a).</param>
    /// <exception cref="DomainException">Si la fecha de fin es anterior a la de inicio.</exception>
    public void Update(
        string name,
        string description,
        DateTimeOffset startDate,
        DateTimeOffset endDate,
        Guid statusId)
    {
        // La comprobacion va ANTES de cualquier asignacion: un rechazo nunca deja la entidad a
        // medio actualizar.
        EnsureDatesAreValid(startDate, endDate);

        Name = name;
        Description = description;
        StartDate = startDate;
        EndDate = endDate;
        StatusId = statusId;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    /// <summary>
    /// Aplica la invariante de fechas. Es el unico lugar del sistema donde vive esta regla.
    /// </summary>
    private static void EnsureDatesAreValid(DateTimeOffset startDate, DateTimeOffset endDate)
    {
        // La regla es ">=", no ">": un proyecto que empieza y termina en el mismo instante es
        // valido.
        if (endDate < startDate)
        {
            throw new DomainException(InvalidDateRangeMessage, EndDateField);
        }
    }
}
