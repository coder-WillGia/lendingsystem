using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LendingSystem.Core.Modules.AppVersions.Domain.Entities;
using LendingSystem.Core.Modules.Auth.Domain.Entities;

namespace LendingSystem.Infrastructure.Modules.AppVersions.Persistence
{
    public sealed class AppVersionEntityConfiguration : IEntityTypeConfiguration<AppVersion>
    {
        public void Configure(EntityTypeBuilder<AppVersion> builder)
        {
            builder.ToTable("app_versions", t => t.HasComment("Historial y catálogo de versiones publicadas de la APK para control de actualizaciones obligatorias de la app móvil."));

            builder.HasKey(e => e.Id);
            
            builder.Property(e => e.Id)
                .HasColumnName("id")
                .HasComment("Identificador único del registro de versión de la aplicación.");

            builder.Property(e => e.Platform)
                .IsRequired()
                .HasColumnName("platform")
                .HasMaxLength(20)
                .HasConversion<string>()
                .HasComment("Sistema operativo móvil al que pertenece la versión (Android, iOS).");

            builder.Property(e => e.Version)
                .IsRequired()
                .HasColumnName("version")
                .HasMaxLength(50)
                .HasComment("Versión semántica pública de la aplicación (ej: '1.4.2').");

            builder.Property(e => e.BuildNumber)
                .IsRequired()
                .HasColumnName("build_number")
                .HasComment("Número secuencial correlativo de la compilación interna de la APK.");

            builder.Property(e => e.DownloadUrl)
                .IsRequired()
                .HasColumnName("download_url")
                .HasComment("Ruta de descarga directa o almacenamiento en la nube del archivo APK.");

            builder.Property(e => e.FileHash)
                .IsRequired()
                .HasColumnName("file_hash")
                .HasMaxLength(256)
                .HasComment("Firma checksum SHA256 del archivo de la APK para validar integridad y evitar suplantación.");

            builder.Property(e => e.Changelog)
                .IsRequired()
                .HasColumnName("changelog")
                .HasComment("Notas de lanzamiento o lista detallada de cambios introducidos en la versión.");

            builder.Property(e => e.IsRequired)
                .IsRequired()
                .HasColumnName("is_required")
                .HasComment("Indica si esta versión es obligatoria (fuerza la actualización en el dispositivo del cobrador).");

            builder.Property(e => e.IsActive)
                .IsRequired()
                .HasColumnName("is_active")
                .HasComment("Indica si la versión se encuentra disponible para su distribución y uso.");

            builder.Property(e => e.CreatedByUserId)
                .HasColumnName("created_by_user_id")
                .HasComment("Identificador del usuario administrador que registró y publicó la versión.");

            builder.Property(e => e.PublishedAt)
                .HasColumnName("published_at")
                .HasComment("Fecha y hora exacta en la que se publicó esta versión.");

            builder.Property(e => e.CreatedAt)
                .IsRequired()
                .HasColumnName("created_at")
                .HasComment("Fecha de creación del registro.");

            builder.Property(e => e.UpdatedAt)
                .HasColumnName("updated_at")
                .HasComment("Fecha de última actualización del registro.");

            // --- Relación / Clave Foránea Física ---
            builder.HasOne<User>()
                .WithMany()
                .HasForeignKey(e => e.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
