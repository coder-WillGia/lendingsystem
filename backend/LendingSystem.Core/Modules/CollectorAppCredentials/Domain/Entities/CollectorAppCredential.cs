using System;
using LendingSystem.Core.Modules.Shared.Domain.Entities;
using LendingSystem.Core.Modules.CollectorAppCredentials.Domain.ValueObjects;
using LendingSystem.Core.Modules.AppVersions.Domain.ValueObjects;

namespace LendingSystem.Core.Modules.CollectorAppCredentials.Domain.Entities
{
    public class CollectorAppCredential : BaseEntity
    {
        public Guid CollectorId { get; private set; }
        public Guid UserId { get; private set; }
        public Guid TenantId { get; private set; }
        public string CredentialHash { get; private set; } = null!;
        public string CredentialPrefix { get; private set; } = null!;
        public CollectorAppCredentialStatus Status { get; private set; }
        public int CredentialVersion { get; private set; }
        public string? RotationReason { get; private set; }
        public Guid? InstallationId { get; private set; }
        public string? DeviceName { get; private set; }
        public string? DeviceModel { get; private set; }
        public AppPlatform? Platform { get; private set; }
        public string? AppVersion { get; private set; }
        public int? AppBuildNumber { get; private set; }
        public Guid? CreatedByUserId { get; private set; }
        public Guid? RevokedByUserId { get; private set; }
        public DateTime? ExpiresAt { get; private set; }
        public DateTime? RevokedAt { get; private set; }
        public DateTime? LastUsedAt { get; private set; }
        public DateTime? LastVersionCheckAt { get; private set; }

        protected CollectorAppCredential() { }

        public CollectorAppCredential(
            Guid id,
            Guid collectorId,
            Guid userId,
            Guid tenantId,
            string credentialHash,
            string credentialPrefix,
            Guid? createdByUserId,
            int credentialVersion = 1,
            DateTime? expiresAt = null)
        {
            if (id == Guid.Empty)
                throw new ArgumentException("Id cannot be empty.", nameof(id));
            if (collectorId == Guid.Empty)
                throw new ArgumentException("CollectorId cannot be empty.", nameof(collectorId));
            if (userId == Guid.Empty)
                throw new ArgumentException("UserId cannot be empty.", nameof(userId));
            if (tenantId == Guid.Empty)
                throw new ArgumentException("TenantId cannot be empty.", nameof(tenantId));
            if (string.IsNullOrWhiteSpace(credentialHash))
                throw new ArgumentException("Credential hash cannot be empty.", nameof(credentialHash));
            if (string.IsNullOrWhiteSpace(credentialPrefix))
                throw new ArgumentException("Credential prefix cannot be empty.", nameof(credentialPrefix));
            if (credentialVersion <= 0)
                throw new ArgumentException("Credential version must be positive.", nameof(credentialVersion));

            Id = id;
            CollectorId = collectorId;
            UserId = userId;
            TenantId = tenantId;
            CredentialHash = credentialHash;
            CredentialPrefix = credentialPrefix;
            Status = CollectorAppCredentialStatus.Active;
            CredentialVersion = credentialVersion;
            CreatedByUserId = createdByUserId;
            ExpiresAt = expiresAt;
        }

        public void Revoke(Guid? revokedByUserId = null, string? rotationReason = null)
        {
            if (Status == CollectorAppCredentialStatus.Revoked) return;
            Status = CollectorAppCredentialStatus.Revoked;
            RevokedAt = DateTime.UtcNow;
            RevokedByUserId = revokedByUserId;
            RotationReason = rotationReason;
            UpdateModifiedDate();
        }

        public void Rotate(string? rotationReason = null)
        {
            if (Status == CollectorAppCredentialStatus.Rotated) return;
            Status = CollectorAppCredentialStatus.Rotated;
            RevokedAt = DateTime.UtcNow;
            RotationReason = rotationReason;
            UpdateModifiedDate();
        }

        public void Use(
            Guid installationId, 
            string? deviceName, 
            string? deviceModel, 
            AppPlatform? platform, 
            string? appVersion, 
            int? appBuildNumber)
        {
            LastUsedAt = DateTime.UtcNow;
            InstallationId = installationId;
            DeviceName = deviceName;
            DeviceModel = deviceModel;
            Platform = platform;
            AppVersion = appVersion;
            AppBuildNumber = appBuildNumber;
            UpdateModifiedDate();
        }

        public void UpdateLastVersionCheck()
        {
            LastVersionCheckAt = DateTime.UtcNow;
            UpdateModifiedDate();
        }

        public void Expire()
        {
            Status = CollectorAppCredentialStatus.Expired;
            UpdateModifiedDate();
        }

        public void Restore()
        {
            if (Status != CollectorAppCredentialStatus.Revoked)
                throw new InvalidOperationException("Solo se pueden restaurar credenciales que estén en estado revocadas.");

            Status = CollectorAppCredentialStatus.Active;
            RevokedAt = null;
            RevokedByUserId = null;
            RotationReason = null;
            UpdateModifiedDate();
        }
    }
}
