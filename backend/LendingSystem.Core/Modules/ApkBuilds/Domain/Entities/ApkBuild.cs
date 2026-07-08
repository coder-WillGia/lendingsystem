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
            ExpiresAt = DateTime.UtcNow.AddMinutes(40); // TTL de 40 minutos exactos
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
