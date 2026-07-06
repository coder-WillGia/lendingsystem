using LendingSystem.Core.Modules.Auth.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LendingSystem.Infrastructure.Modules.Auth.Persistence
{
    public sealed class RolePermissionEntityConfiguration : IEntityTypeConfiguration<RolePermission>
    {
        public void Configure(EntityTypeBuilder<RolePermission> builder)
        {
            builder.ToTable("rbac_role_permissions", t => t.HasComment("Tabla intermedia de asociación de muchos a muchos entre roles y sus respectivos permisos granulares."));

            builder.HasKey(e => new { e.RoleId, e.PermissionId });

            builder.Property(e => e.RoleId)
                .HasColumnName("role_id")
                .HasComment("Identificador del rol de seguridad.");

            builder.Property(e => e.PermissionId)
                .HasColumnName("permission_id")
                .HasComment("Identificador del permiso granular asignado al rol.");

            builder.HasOne(e => e.Role)
                .WithMany(r => r.RolePermissions)
                .HasForeignKey(e => e.RoleId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(e => e.Permission)
                .WithMany()
                .HasForeignKey(e => e.PermissionId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
