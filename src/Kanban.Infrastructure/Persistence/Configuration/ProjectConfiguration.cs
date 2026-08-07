using Kanban.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kanban.Infrastructure.Persistence.Configuration;

/// <summary>
/// Mapeo explicito entre la entidad <see cref="Project"/> y la tabla <c>proyectos</c>.
/// </summary>
public sealed class ProjectConfiguration : IEntityTypeConfiguration<Project>
{
    public void Configure(EntityTypeBuilder<Project> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.ToTable("proyectos");

        builder.HasKey(proyecto => proyecto.Id)
            .HasName("proyectos_pkey");

        builder.Property(proyecto => proyecto.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

        builder.Property(proyecto => proyecto.Name)
            .HasColumnName("nombre")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(proyecto => proyecto.Description)
            .HasColumnName("descripcion")
            .HasColumnType("text")
            .IsRequired();

        builder.Property(proyecto => proyecto.StartDate)
            .HasColumnName("fecha_inicio")
            .IsRequired();

        builder.Property(proyecto => proyecto.EndDate)
            .HasColumnName("fecha_fin")
            .IsRequired();

        builder.Property(proyecto => proyecto.StatusId)
            .HasColumnName("estado_id")
            .IsRequired();

        builder.Property(proyecto => proyecto.CreatedAt)
            .HasColumnName("fecha_creacion")
            .ValueGeneratedOnAdd();

        builder.Property(proyecto => proyecto.UpdatedAt)
            .HasColumnName("fecha_actualizacion");

        builder.HasOne(proyecto => proyecto.Status)
            .WithMany(estado => estado.Projects)
            .HasForeignKey(proyecto => proyecto.StatusId)
            .HasConstraintName("fk_proyectos_estado")
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();
    }
}
