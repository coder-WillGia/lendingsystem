using LendingSystem.Core.Modules.Auth.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LendingSystem.Infrastructure.Modules.Auth.Persistence
{
    public sealed class RoleEntityConfiguration : IEntityTypeConfiguration<Role>
    {
        public void Configure(EntityTypeBuilder<Role> builder)
        {
            builder.ToTable("rbac_roles", t => t.HasComment("Define los roles de seguridad del sistema (ej: Admin, Collector)."));

            builder.Property(e => e.Id)
                .HasColumnName("id")
                .HasComment("Identificador único del rol.");

            builder.Property(e => e.Name)
                .IsRequired()
                .HasColumnName("name")
                .HasMaxLength(50)
                .HasComment("Nombre único del rol de seguridad.");

            builder.HasIndex(e => e.Name)
                .IsUnique();

            builder.Property(e => e.Description)
                .HasColumnName("description")
                .HasMaxLength(250)
                .HasComment("Explicación corta de las capacidades y responsabilidades del rol.");

            builder.Property(e => e.IsActive)
                .HasColumnName("is_active")
                .HasComment("Indica si el rol está habilitado en el sistema.");
        }
    }
}
