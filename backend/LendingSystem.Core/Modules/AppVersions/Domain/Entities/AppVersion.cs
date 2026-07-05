using System;
using LendingSystem.Core.Modules.Shared.Domain.Entities;
using LendingSystem.Core.Modules.AppVersions.Domain.ValueObjects;

namespace LendingSystem.Core.Modules.AppVersions.Domain.Entities
{
    public class AppVersion : BaseEntity
    {
        public AppPlatform Platform { get; private set; }
        public string Version { get; private set; } = null!;
        public int BuildNumber { get; private set; }
        public string DownloadUrl { get; private set; } = null!;
        public string FileHash { get; private set; } = null!;
        public string Changelog { get; private set; } = null!;
        public bool IsRequired { get; private set; }
        public bool IsActive { get; private set; }
        public Guid? CreatedByUserId { get; private set; }
        public DateTime? PublishedAt { get; private set; }

        protected AppVersion() { }

        public AppVersion(
            Guid id,
            AppPlatform platform,
            string version,
            int buildNumber,
            string downloadUrl,
            string fileHash,
            string changelog,
            bool isRequired,
            Guid? createdByUserId)
        {
            if (id == Guid.Empty)
                throw new ArgumentException("Id cannot be empty.", nameof(id));
            if (string.IsNullOrWhiteSpace(version))
                throw new ArgumentException("Version cannot be empty.", nameof(version));
            if (buildNumber <= 0)
                throw new ArgumentException("Build number must be positive.", nameof(buildNumber));
            if (string.IsNullOrWhiteSpace(downloadUrl))
                throw new ArgumentException("Download URL cannot be empty.", nameof(downloadUrl));
            if (string.IsNullOrWhiteSpace(fileHash))
                throw new ArgumentException("File hash cannot be empty.", nameof(fileHash));
            if (string.IsNullOrWhiteSpace(changelog))
                throw new ArgumentException("Changelog cannot be empty.", nameof(changelog));

            Id = id;
            Platform = platform;
            Version = version;
            BuildNumber = buildNumber;
            DownloadUrl = downloadUrl;
            FileHash = fileHash;
            Changelog = changelog;
            IsRequired = isRequired;
            IsActive = true;
            CreatedByUserId = createdByUserId;
        }

        public void Deactivate()
        {
            IsActive = false;
            UpdateModifiedDate();
        }

        public void Activate()
        {
            IsActive = true;
            UpdateModifiedDate();
        }

        public void Publish()
        {
            PublishedAt = DateTime.UtcNow;
            IsActive = true;
            UpdateModifiedDate();
        }
    }
}
