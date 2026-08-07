using Kanban.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kanban.Infrastructure.Persistence.Configuration;

/// <summary>
/// Mapeo explicito entre la entidad puente <see cref="ProjectUser"/> y la tabla
/// <c>usuarios_proyectos</c>, que resuelve la relacion muchos-a-muchos entre <c>usuarios</c> y
/// <c>proyectos</c> con clave primaria compuesta.
/// </summary>
public sealed class ProjectUserConfiguration : IEntityTypeConfiguration<ProjectUser>
{
    public void Configure(EntityTypeBuilder<ProjectUser> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.ToTable("usuarios_proyectos");

        builder.HasKey(asignacion => new { asignacion.UserId, asignacion.ProjectId })
            .HasName("pk_usuarios_proyectos");

        builder.Property(asignacion => asignacion.UserId)
            .HasColumnName("usuario_id");

        builder.Property(asignacion => asignacion.ProjectId)
            .HasColumnName("proyecto_id");

        builder.HasOne(asignacion => asignacion.User)
            .WithMany(usuario => usuario.ProjectUsers)
            .HasForeignKey(asignacion => asignacion.UserId)
            .HasConstraintName("fk_usuarios_proyectos_usuario")
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();

        builder.HasOne(asignacion => asignacion.Project)
            .WithMany(proyecto => proyecto.ProjectUsers)
            .HasForeignKey(asignacion => asignacion.ProjectId)
            .HasConstraintName("fk_usuarios_proyectos_proyecto")
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();
    }
}
