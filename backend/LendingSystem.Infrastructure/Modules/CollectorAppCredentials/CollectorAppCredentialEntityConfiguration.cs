using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LendingSystem.Core.Modules.CollectorAppCredentials.Domain.Entities;
using LendingSystem.Core.Modules.Collectors.Domain.Entities;
using LendingSystem.Core.Modules.Auth.Domain.Entities;

namespace LendingSystem.Infrastructure.Modules.CollectorAppCredentials
{
    public sealed class CollectorAppCredentialEntityConfiguration : IEntityTypeConfiguration<CollectorAppCredential>
    {
        public void Configure(EntityTypeBuilder<CollectorAppCredential> builder)
        {
            builder.ToTable("collector_app_credentials", t => t.HasComment("Almacena las credenciales criptográficas de activación y vinculación de dispositivos para la APK móvil de los cobradores."));

            builder.HasKey(e => e.Id);
            
            builder.Property(e => e.Id)
                .HasColumnName("id")
                .HasComment("Identificador único del registro de credencial.");

            builder.Property(e => e.CollectorId)
                .IsRequired()
                .HasColumnName("collector_id")
                .HasComment("Identificador único del cobrador al que pertenece la credencial.");

            builder.Property(e => e.UserId)
                .IsRequired()
                .HasColumnName("user_id")
                .HasComment("Identificador de la cuenta de usuario vinculada al cobrador.");

            builder.Property(e => e.TenantId)
                .IsRequired()
                .HasColumnName("tenant_id")
                .HasComment("Identificador de la empresa (tenant) a la que pertenece el cobrador.");

            builder.Property(e => e.CredentialHash)
                .IsRequired()
                .HasColumnName("credential_hash")
                .HasMaxLength(256)
                .HasComment("Hash unidireccional HMAC-SHA256 del token plano para validación de acceso segura.");

            builder.HasIndex(e => e.CredentialHash)
                .IsUnique();

            builder.Property(e => e.CredentialPrefix)
                .IsRequired()
                .HasColumnName("credential_prefix")
                .HasMaxLength(16)
                .HasComment("Prefijo legible de la credencial (primeros 16 caracteres) utilizado para identificación y auditoría visual.");

            builder.Property(e => e.Status)
                .IsRequired()
                .HasColumnName("status")
                .HasMaxLength(20)
                .HasConversion<string>()
                .HasComment("Estado operativo de la credencial (ej: Active, Revoked, Rotated).");

            builder.Property(e => e.CredentialVersion)
                .IsRequired()
                .HasColumnName("credential_version")
                .HasDefaultValue(1)
                .HasComment("Versión secuencial del par de llaves del cobrador (se incrementa al rotar).");

            builder.Property(e => e.RotationReason)
                .HasColumnName("rotation_reason")
                .HasMaxLength(100)
                .HasComment("Motivo explicativo por el cual se revocó o rotó la credencial.");

            builder.Property(e => e.InstallationId)
                .HasColumnName("installation_id")
                .HasComment("Identificador único persistente de instalación de la aplicación en el dispositivo móvil (Device Binding).");

            builder.Property(e => e.DeviceName)
                .HasColumnName("device_name")
                .HasMaxLength(150)
                .HasComment("Nombre amigable o de hardware del teléfono móvil (ej: 'Samsung Galaxy A54').");

            builder.Property(e => e.CreatedByUserId)
                .HasColumnName("created_by_user_id")
                .HasComment("Identificador del usuario administrador que aprovisionó la credencial.");

            builder.Property(e => e.RevokedByUserId)
                .HasColumnName("revoked_by_user_id")
                .HasComment("Identificador del usuario administrador que revocó o rotó la credencial.");

            builder.Property(e => e.CreatedAt)
                .IsRequired()
                .HasColumnName("created_at")
                .HasComment("Fecha y hora de creación de la credencial.");

            builder.Property(e => e.ExpiresAt)
                .HasColumnName("expires_at")
                .HasComment("Fecha límite opcional de expiración para la validez de la credencial.");

            builder.Property(e => e.RevokedAt)
                .HasColumnName("revoked_at")
                .HasComment("Fecha y hora exacta en la que se revocó o inactivó esta credencial.");

            builder.Property(e => e.LastUsedAt)
                .HasColumnName("last_used_at")
                .HasComment("Fecha y hora del último inicio de sesión de la APK usando esta credencial.");

            builder.Property(e => e.UpdatedAt)
                .HasColumnName("updated_at")
                .HasComment("Fecha de última actualización del registro.");

            builder.Property(e => e.AppBuildNumber)
                .HasColumnName("app_build_number")
                .HasComment("Número de compilación interna de la APK que reportó el dispositivo móvil.");

            builder.Property(e => e.AppVersion)
                .HasColumnName("app_version")
                .HasMaxLength(30)
                .HasComment("Versión visible semántica de la APK instalada (ej: '1.2.3').");

            builder.Property(e => e.DeviceModel)
                .HasColumnName("device_model")
                .HasMaxLength(80)
                .HasComment("Modelo comercial de hardware del teléfono móvil (ej: 'SM-M346B').");

            builder.Property(e => e.LastVersionCheckAt)
                .HasColumnName("last_version_check_at")
                .HasComment("Fecha del último control de versión o actualización que realizó el dispositivo móvil.");

            builder.Property(e => e.Platform)
                .HasColumnName("platform")
                .HasMaxLength(20)
                .HasConversion<string>()
                .HasComment("Plataforma o sistema operativo del dispositivo móvil (ej: Android, iOS).");

            // --- Relaciones / Claves Foráneas Físicas ---
            builder.HasOne<Collector>()
                .WithMany()
                .HasForeignKey(e => e.CollectorId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne<User>()
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne<Tenant>()
                .WithMany()
                .HasForeignKey(e => e.TenantId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne<User>()
                .WithMany()
                .HasForeignKey(e => e.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<User>()
                .WithMany()
                .HasForeignKey(e => e.RevokedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
