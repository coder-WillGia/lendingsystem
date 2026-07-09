using System;

namespace LendingSystem.Core.Modules.ApkBuilds.Application.UseCases.GetApkBuildHistory
{
    /// <summary>
    /// Objeto de transferencia de datos que representa una entrada en el historial de compilaciones de APK.
    /// </summary>
    public sealed class ApkBuildHistoryItemDto
    {
        /// <summary>
        /// Identificador único de la compilación de la APK.
        /// </summary>
        public Guid BuildId { get; }

        /// <summary>
        /// Estado registrado de la compilación (Pending, Completed, Failed, Expired).
        /// </summary>
        public string Status { get; }

        /// <summary>
        /// Fecha y hora (en UTC) cuando se creó la solicitud.
        /// </summary>
        public DateTime CreatedAt { get; }

        /// <summary>
        /// Fecha y hora (en UTC) límite de validez para su descarga.
        /// </summary>
        public DateTime? ExpiresAt { get; }

        /// <summary>
        /// Indica si la compilación ya ha expirado físicamente.
        /// </summary>
        public bool IsExpired { get; }

        /// <summary>
        /// Inicializa una nueva instancia de la clase ApkBuildHistoryItemDto.
        /// </summary>
        public ApkBuildHistoryItemDto(Guid buildId, string status, DateTime createdAt, DateTime? expiresAt, bool isExpired)
        {
            BuildId = buildId;
            Status = status;
            CreatedAt = createdAt;
            ExpiresAt = expiresAt;
            IsExpired = isExpired;
        }
    }
}
