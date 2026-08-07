using Kanban.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kanban.Infrastructure.Persistence.Configuration;

/// <summary>
/// Mapeo explicito entre la entidad <see cref="StatusProject"/> y la tabla de catalogo
/// <c>estados</c>.
/// </summary>
public sealed class ProjectStatusConfiguration : IEntityTypeConfiguration<StatusProject>
{
    public void Configure(EntityTypeBuilder<StatusProject> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.ToTable("estados");

        builder.HasKey(estado => estado.Id)
            .HasName("estados_pkey");

        builder.Property(estado => estado.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

        builder.Property(estado => estado.Name)
            .HasColumnName("nombre")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(estado => estado.Description)
            .HasColumnName("descripcion")
            .HasColumnType("text");

        builder.HasIndex(estado => estado.Name)
            .IsUnique()
            .HasDatabaseName("uq_estados_proyecto_nombre");
    }
}
