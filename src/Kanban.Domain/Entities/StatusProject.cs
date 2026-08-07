namespace Kanban.Domain.Entities;

public sealed class StatusProject
{
    public Guid Id { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    /// <summary>
    /// Proyectos que actualmente estan en este estado. Lado inverso de <see cref="Project.Status"/>.
    /// </summary>
    public ICollection<Project> Projects { get; } = new List<Project>();
}
