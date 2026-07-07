using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LendingSystem.Core.Modules.LauncherSecrets.Domain.Entities;
using LendingSystem.Core.Modules.Auth.Domain.Entities;

namespace LendingSystem.Infrastructure.Modules.LauncherSecrets
{
    public sealed class SecretLauncherCodeEntityConfiguration : IEntityTypeConfiguration<SecretLauncherCode>
    {
        public void Configure(EntityTypeBuilder<SecretLauncherCode> builder)
        {
            builder.ToTable("secret_launcher_codes", t => t.HasComment("Almacena los códigos secretos del Launcher para el primer filtro de seguridad de la aplicación móvil de cada empresa (tenant)."));

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id)
                .HasColumnName("id")
                .HasComment("Identificador único del registro del código secreto.");

            builder.Property(e => e.TenantId)
                .IsRequired()
                .HasColumnName("tenant_id")
                .HasComment("Identificador de la empresa (tenant) al que pertenece el código secreto.");

            builder.Property(e => e.LauncherCode)
                .IsRequired()
                .HasColumnName("launcher_code")
                .HasMaxLength(50)
                .HasComment("Código secreto (caracteres o patrón) requerido para acceder al Launcher de la app móvil.");

            builder.Property(e => e.IsActive)
                .IsRequired()
                .HasColumnName("is_active")
                .HasComment("Indica si el código secreto está activo para el tenant.");

            builder.Property(e => e.CreatedAt)
                .IsRequired()
                .HasColumnName("created_at")
                .HasComment("Fecha de creación del registro.");

            builder.Property(e => e.UpdatedAt)
                .HasColumnName("updated_at")
                .HasComment("Fecha de última actualización del registro.");

            // Relación con Tenant
            builder.HasOne<Tenant>()
                .WithMany()
                .HasForeignKey(e => e.TenantId)
                .OnDelete(DeleteBehavior.Cascade);

            // Regla: Cada tenant solo puede tener un registro de código de seguridad (índice único)
            builder.HasIndex(e => e.TenantId)
                .IsUnique();
        }
    }
}
