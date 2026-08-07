using Kanban.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Kanban.Application.Contracts;

public interface IKanbanDbContext
{
    /// <summary>
    /// Obtiene los usuarios registrados, mapeados contra la tabla <c>usuarios</c>.
    /// </summary>
    DbSet<User> Usuarios { get; }

    /// <summary>
    /// Obtiene los proyectos, mapeados contra la tabla <c>proyectos</c>.
    /// </summary>
    DbSet<Project> Projects { get; }

    /// <summary>
    /// Obtiene el catalogo de estados, mapeado contra la tabla <c>estados</c>.
    /// </summary>
    DbSet<StatusProject> StatusProjects { get; }

    /// <summary>
    /// Obtiene las asignaciones usuario-proyecto, mapeadas contra la tabla puente.
    /// </summary>
    DbSet<ProjectUser> ProjectUsers { get; }

    /// <summary>
    /// Persiste los cambios pendientes del contexto.
    /// </summary>
    /// <param name="cancellationToken">Token de cancelacion.</param>
    /// <returns>Numero de filas afectadas.</returns>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
