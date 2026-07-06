using LendingSystem.Core.Modules.Auth.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LendingSystem.Infrastructure.Modules.Auth.Persistence
{
    public sealed class RbacRouteEntityConfiguration : IEntityTypeConfiguration<RbacRoute>
    {
        public void Configure(EntityTypeBuilder<RbacRoute> builder)
        {
            builder.ToTable("rbac_routes", t => t.HasComment("Almacena las rutas o páginas de la interfaz web permitidas según los permisos del usuario."));

            builder.Property(e => e.Path)
                .IsRequired()
                .HasColumnName("path")
                .HasMaxLength(250)
                .HasComment("Ruta URL de acceso en el frontend (ej: '/collectors/create').");

            builder.HasIndex(e => e.Path)
                .IsUnique();

            builder.Property(e => e.Name)
                .IsRequired()
                .HasColumnName("name")
                .HasMaxLength(100)
                .HasComment("Nombre amigable de la ruta que se mostrará en el menú de navegación.");

            builder.Property(e => e.IsLanding)
                .HasColumnName("is_landing")
                .HasComment("Indica si es la página de inicio (Landing Page) por defecto para el rol.");

            builder.Property(e => e.PermissionId)
                .HasColumnName("permission_id")
                .HasComment("Identificador del permiso requerido para poder acceder a esta ruta.");

            builder.HasOne(e => e.Permission)
                .WithMany()
                .HasForeignKey(e => e.PermissionId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
