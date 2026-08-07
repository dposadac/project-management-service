using Kanban.Domain.Entities;
using Kanban.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Kanban.Application.Tests.Features.Projects;

/// <summary>
/// Fabrica de contextos de datos para las pruebas de los slices de proyectos.
/// <para>
/// El DbContext NO se mockea (Constitucion, Principio V): se usa el proveedor en memoria con un
/// nombre de base distinto por prueba, de modo que ninguna prueba ve los datos de otra.
/// </para>
/// </summary>
internal static class ProjectsTestContext
{
    /// <summary>
    /// Instante fijo usado como fecha de inicio en las pruebas, para que ninguna dependa del reloj.
    /// </summary>
    public static readonly DateTimeOffset Start = new(2026, 8, 1, 0, 0, 0, TimeSpan.Zero);

    /// <summary>
    /// Crea un contexto aislado y le siembra un estado de catalogo.
    /// </summary>
    /// <param name="statusId">Identificador del estado sembrado.</param>
    /// <returns>Contexto listo para usar.</returns>
    public static KanbanDbContext CreateWithSeededStatus(out Guid statusId)
    {
        var context = Create();

        var status = CreateStatus();
        context.StatusProjects.Add(status);
        context.SaveChanges();

        statusId = status.Id;
        return context;
    }

    /// <summary>
    /// Crea un contexto aislado y vacio.
    /// </summary>
    /// <returns>Contexto listo para usar.</returns>
    public static KanbanDbContext Create()
    {
        var options = new DbContextOptionsBuilder<KanbanDbContext>()
            .UseInMemoryDatabase($"kanban-tests-{Guid.NewGuid()}")
            .Options;

        return new KanbanDbContext(options);
    }

    /// <summary>
    /// Construye un estado de catalogo. Se usa reflexion porque <see cref="StatusProject"/> tiene
    /// sus setters privados y no expone constructor: es un catalogo que solo la base puede poblar
    /// (Database First). Las pruebas necesitan una fila para satisfacer FR-020.
    /// </summary>
    private static StatusProject CreateStatus()
    {
        var status = (StatusProject)Activator.CreateInstance(typeof(StatusProject), nonPublic: true)!;

        typeof(StatusProject).GetProperty(nameof(StatusProject.Id))!
            .SetValue(status, Guid.NewGuid());
        typeof(StatusProject).GetProperty(nameof(StatusProject.Name))!
            .SetValue(status, "En progreso");

        return status;
    }
}
