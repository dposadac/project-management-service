using Kanban.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kanban.Infrastructure.Persistence.Configuration;

/// <summary>
/// Mapeo explicito entre la entidad <see cref="User"/> y la tabla <c>users</c>.
/// </summary>
public sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.ToTable("usuarios");

        builder.HasKey(usuario => usuario.Id)
            .HasName("usuarios_pkey");

        builder.Property(usuario => usuario.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

        builder.Property(usuario => usuario.DisplayName)
            .HasColumnName("nombre")
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(usuario => usuario.Email)
            .HasColumnName("correo")
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(usuario => usuario.PasswordHash)
            .HasColumnName("contrasena")
            .HasColumnType("text")
            .IsRequired();

        builder.Property(usuario => usuario.CreatedAt)
            .HasColumnName("fecha_creacion")
            .ValueGeneratedOnAdd();

        builder.Property(usuario => usuario.UpdatedAt)
            .HasColumnName("fecha_actualizacion");

        builder.HasIndex(usuario => usuario.Email)
            .IsUnique()
            .HasDatabaseName("usuarios_correo_key");
    }
}
