using System;
using LendingSystem.Core.Modules.Shared.Domain.Entities;
using LendingSystem.Core.Modules.ApkBuilds.Domain.Enums;

namespace LendingSystem.Core.Modules.ApkBuilds.Domain.Entities
{
    public class ApkBuild : BaseEntity
    {
        public Guid TenantId { get; private set; }
        public Guid CollectorId { get; private set; }
        public ApkBuildStatus Status { get; private set; }
        public string? SecureUrl { get; private set; }
        public string? CloudinaryPublicId { get; private set; }
        public DateTime? ExpiresAt { get; private set; }

        protected ApkBuild() { }

        public ApkBuild(Guid tenantId, Guid collectorId)
        {
            if (tenantId == Guid.Empty)
                throw new ArgumentException("Tenant ID cannot be empty.", nameof(tenantId));
            if (collectorId == Guid.Empty)
                throw new ArgumentException("Collector ID cannot be empty.", nameof(collectorId));

            Id = Guid.NewGuid();
            TenantId = tenantId;
            CollectorId = collectorId;
            Status = ApkBuildStatus.Pending;
            CreatedAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
        }

        public void Complete(string secureUrl, string cloudinaryPublicId)
        {
            if (string.IsNullOrWhiteSpace(secureUrl))
                throw new ArgumentException("Secure URL cannot be empty.", nameof(secureUrl));
            if (string.IsNullOrWhiteSpace(cloudinaryPublicId))
                throw new ArgumentException("Cloudinary Public ID cannot be empty.", nameof(cloudinaryPublicId));

            SecureUrl = secureUrl;
            CloudinaryPublicId = cloudinaryPublicId;
            Status = ApkBuildStatus.Completed;

            // Calcular expiración: exactamente a las 11:00 PM (23:00) hora de Lima, Perú del día de compilación
            TimeZoneInfo peruZone;
            try
            {
                peruZone = TimeZoneInfo.FindSystemTimeZoneById("America/Lima");
            }
            catch (TimeZoneNotFoundException)
            {
                try
                {
                    peruZone = TimeZoneInfo.FindSystemTimeZoneById("SA Pacific Standard Time");
                }
                catch (TimeZoneNotFoundException)
                {
                    peruZone = TimeZoneInfo.CreateCustomTimeZone("PET", TimeSpan.FromHours(-5), "Peru Time", "Peru Time");
                }
            }

            var nowInPeru = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, peruZone);
            var nextExecution = nowInPeru.Date.AddHours(23); // 23:00 de hoy en Lima

            // Si ya pasó de las 11:00 PM del día actual, expira a las 11:00 PM de mañana
            if (nowInPeru >= nextExecution)
            {
                nextExecution = nextExecution.AddDays(1);
            }

            ExpiresAt = TimeZoneInfo.ConvertTimeToUtc(nextExecution, peruZone);
            UpdateModifiedDate();
        }

        public void Fail()
        {
            Status = ApkBuildStatus.Failed;
            UpdateModifiedDate();
        }

        public void Expire()
        {
            Status = ApkBuildStatus.Expired;
            UpdateModifiedDate();
        }
    }
}
