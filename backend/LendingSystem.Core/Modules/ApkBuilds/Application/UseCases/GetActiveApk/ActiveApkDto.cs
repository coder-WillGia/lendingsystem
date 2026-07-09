using System;

namespace LendingSystem.Core.Modules.ApkBuilds.Application.UseCases.GetActiveApk
{
    /// <summary>
    /// Objeto de transferencia de datos que representa el estado y detalles de la APK activa de un cobrador.
    /// </summary>
    public sealed class ActiveApkDto
    {
        /// <summary>
        /// Identificador único de la solicitud de compilación del APK.
        /// </summary>
        public Guid BuildId { get; }

        /// <summary>
        /// Estado actual del proceso de compilación (Pending, Completed, Failed, Expired).
        /// </summary>
        public string Status { get; }

        /// <summary>
        /// Fecha y hora (en UTC) cuando se solicitó la compilación de la APK.
        /// </summary>
        public DateTime CreatedAt { get; }

        /// <summary>
        /// Fecha y hora (en UTC) límite de validez del enlace de descarga temporal.
        /// </summary>
        public DateTime? ExpiresAt { get; }

        /// <summary>
        /// URL de descarga directa y segura del APK. Será null si el archivo aún se encuentra pendiente, si falló o si ya expiró.
        /// </summary>
        public string? DownloadUrl { get; }

        /// <summary>
        /// Inicializa una nueva instancia de la clase ActiveApkDto con sus propiedades básicas.
        /// </summary>
        public ActiveApkDto(Guid buildId, string status, DateTime createdAt, DateTime? expiresAt, string? downloadUrl)
        {
            BuildId = buildId;
            Status = status;
            CreatedAt = createdAt;
            ExpiresAt = expiresAt;
            DownloadUrl = downloadUrl;
        }
    }
}
