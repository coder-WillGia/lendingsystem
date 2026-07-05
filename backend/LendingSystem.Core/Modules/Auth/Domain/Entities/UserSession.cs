using System;
using LendingSystem.Core.Modules.Shared.Domain.Entities;

namespace LendingSystem.Core.Modules.Auth.Domain.Entities
{
    public class UserSession : BaseEntity
    {
        public Guid UserId { get; private set; }
        public Guid SessionId { get; private set; }
        public DateTime ExpiresAt { get; private set; }
        public DateTime? RevokedAt { get; private set; }
        public bool IsActive { get; private set; }

        // Optional metadata fields
        public string? DeviceId { get; private set; }
        public string? DeviceName { get; private set; }
        public string? IpAddress { get; private set; }
        public string? UserAgent { get; private set; }
        public DateTime? LastActivityAt { get; private set; }

        // Navigation property
        public User User { get; private set; } = null!;

        protected UserSession() { }

        public UserSession(
            Guid id,
            Guid userId,
            Guid sessionId,
            DateTime expiresAt,
            string? deviceId = null,
            string? deviceName = null,
            string? ipAddress = null,
            string? userAgent = null)
        {
            if (userId == Guid.Empty)
                throw new ArgumentException("User ID cannot be empty.", nameof(userId));
            if (sessionId == Guid.Empty)
                throw new ArgumentException("Session ID cannot be empty.", nameof(sessionId));
            if (expiresAt <= DateTime.UtcNow)
                throw new ArgumentException("Expiration date must be in the future.", nameof(expiresAt));

            Id = id;
            UserId = userId;
            SessionId = sessionId;
            CreatedAt = DateTime.UtcNow;
            ExpiresAt = expiresAt;
            IsActive = true;
            DeviceId = deviceId;
            DeviceName = deviceName;
            IpAddress = ipAddress;
            UserAgent = userAgent;
            LastActivityAt = DateTime.UtcNow;
        }

        public void Revoke()
        {
            IsActive = false;
            RevokedAt = DateTime.UtcNow;
        }

        public void UpdateActivity()
        {
            LastActivityAt = DateTime.UtcNow;
        }
    }
}
