using System;
using LendingSystem.Core.Modules.Shared.Domain.Entities;

namespace LendingSystem.Core.Modules.LauncherSecrets.Domain.Entities
{
    public class SecretLauncherCode : BaseEntity
    {
        public Guid TenantId { get; private set; }
        public string LauncherCode { get; private set; } = null!;
        public bool IsActive { get; private set; }

        protected SecretLauncherCode() { }

        public SecretLauncherCode(Guid id, Guid tenantId, string launcherCode, bool isActive = true)
        {
            if (id == Guid.Empty)
                throw new ArgumentException("Id cannot be empty.", nameof(id));
            if (tenantId == Guid.Empty)
                throw new ArgumentException("TenantId cannot be empty.", nameof(tenantId));
            if (string.IsNullOrWhiteSpace(launcherCode))
                throw new ArgumentException("Launcher code cannot be empty.", nameof(launcherCode));

            Id = id;
            TenantId = tenantId;
            LauncherCode = launcherCode;
            IsActive = isActive;
        }

        public void UpdateCode(string newLauncherCode)
        {
            if (string.IsNullOrWhiteSpace(newLauncherCode))
                throw new ArgumentException("Launcher code cannot be empty.", nameof(newLauncherCode));

            LauncherCode = newLauncherCode;
            UpdateModifiedDate();
        }

        public void Activate()
        {
            IsActive = true;
            UpdateModifiedDate();
        }

        public void Deactivate()
        {
            IsActive = false;
            UpdateModifiedDate();
        }
    }
}
