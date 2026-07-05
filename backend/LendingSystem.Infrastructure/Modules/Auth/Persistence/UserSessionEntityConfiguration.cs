using LendingSystem.Core.Modules.Auth.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LendingSystem.Infrastructure.Modules.Auth.Persistence
{
    public sealed class UserSessionEntityConfiguration : IEntityTypeConfiguration<UserSession>
    {
        public void Configure(EntityTypeBuilder<UserSession> builder)
        {
            builder.ToTable("user_sessions", t => t.HasComment("Registra las sesiones de usuario activas, utilizadas para el control de Refresh Tokens y auditoría de accesos."));

            builder.Property(e => e.Id)
                .HasColumnName("id")
                .HasComment("Identificador único del registro de sesión.");

            builder.Property(e => e.UserId)
                .IsRequired()
                .HasColumnName("user_id")
                .HasComment("Identificador del usuario asociado a la sesión.");

            builder.Property(e => e.SessionId)
                .IsRequired()
                .HasColumnName("session_id")
                .HasComment("Identificador único UUID de la sesión (enviado como Refresh Token).");

            builder.HasIndex(e => e.SessionId)
                .IsUnique();

            builder.Property(e => e.CreatedAt)
                .IsRequired()
                .HasColumnName("created_at")
                .HasComment("Fecha de inicio de la sesión.");

            builder.Property(e => e.ExpiresAt)
                .IsRequired()
                .HasColumnName("expires_at")
                .HasComment("Fecha de expiración de la sesión.");

            builder.Property(e => e.RevokedAt)
                .HasColumnName("revoked_at")
                .HasComment("Fecha y hora exacta en la que la sesión fue cerrada o revocada.");

            builder.Property(e => e.IsActive)
                .IsRequired()
                .HasColumnName("is_active")
                .HasComment("Indica si la sesión sigue activa y es válida para refrescar tokens.");

            builder.Property(e => e.DeviceId)
                .HasColumnName("device_id")
                .HasComment("Identificador lógico del dispositivo (UUID de instalación en móviles).");

            builder.Property(e => e.DeviceName)
                .HasColumnName("device_name")
                .HasComment("Nombre legible del dispositivo (ej: 'Samsung Galaxy S23' o 'Chrome/Windows').");

            builder.Property(e => e.IpAddress)
                .HasColumnName("ip_address")
                .HasMaxLength(45)
                .HasComment("Dirección IP desde donde se inició sesión.");

            builder.Property(e => e.UserAgent)
                .HasColumnName("user_agent")
                .HasComment("User Agent del navegador o cliente HTTP que realizó la conexión.");

            builder.Property(e => e.LastActivityAt)
                .HasColumnName("last_activity_at")
                .HasComment("Fecha de última actividad/petición de esta sesión (para expiración por inactividad).");

            builder.Property(e => e.UpdatedAt)
                .HasColumnName("updated_at")
                .HasComment("Fecha de última actualización del registro.");

            builder.HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
