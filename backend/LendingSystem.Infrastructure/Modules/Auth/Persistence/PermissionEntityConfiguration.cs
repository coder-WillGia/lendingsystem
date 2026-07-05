using LendingSystem.Core.Modules.Auth.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LendingSystem.Infrastructure.Modules.Auth.Persistence
{
    public sealed class PermissionEntityConfiguration : IEntityTypeConfiguration<Permission>
    {
        public void Configure(EntityTypeBuilder<Permission> builder)
        {
            builder.ToTable("rbac_permissions", t => t.HasComment("Almacena los permisos atómicos o privilegios del sistema (ej: 'loans.create', 'collectors.credentials.generate')."));

            builder.Property(e => e.Id)
                .HasColumnName("id")
                .HasComment("Identificador único del permiso.");

            builder.Property(e => e.Code)
                .IsRequired()
                .HasColumnName("code")
                .HasMaxLength(50)
                .HasComment("Código técnico granular único del permiso usado en validaciones (ej: 'collectors.credentials.generate').");

            builder.HasIndex(e => e.Code)
                .IsUnique();

            builder.Property(e => e.Description)
                .HasColumnName("description")
                .HasMaxLength(250)
                .HasComment("Descripción legible del propósito de este permiso en la aplicación.");

            builder.Property(e => e.IsActive)
                .HasColumnName("is_active")
                .HasComment("Indica si el permiso está activo y habilitado para control de accesos.");
        }
    }
}
