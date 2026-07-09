using System;
using System.Threading;
using System.Threading.Tasks;

namespace LendingSystem.Core.Modules.ApkBuilds.Application.Ports
{
    /// <summary>
    /// Puerto de salida para gestionar la eliminación de recursos remotos de APK (Cloudinary y GitHub).
    /// </summary>
    public interface IApkStorageService
    {
        /// <summary>
        /// Elimina físicamente el recurso de APK del almacenamiento remoto correspondiente (Cloudinary o GitHub Releases).
        /// </summary>
        /// <param name="publicId">Identificador único del recurso (ej: id de Cloudinary o tag de GitHub).</param>
        /// <param name="ct">Token de cancelación.</param>
        Task<bool> DestroyRawResourceAsync(string publicId, CancellationToken ct);
    }
}
