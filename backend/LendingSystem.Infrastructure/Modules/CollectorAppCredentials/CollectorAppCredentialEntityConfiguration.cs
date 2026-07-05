using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LendingSystem.Core.Modules.CollectorAppCredentials.Domain.Entities;
using LendingSystem.Core.Modules.Collectors.Domain.Entities;
using LendingSystem.Core.Modules.Auth.Domain.Entities;

namespace LendingSystem.Infrastructure.Modules.CollectorAppCredentials
{
    public sealed class CollectorAppCredentialEntityConfiguration : IEntityTypeConfiguration<CollectorAppCredential>
    {
        public void Configure(EntityTypeBuilder<CollectorAppCredential> builder)
        {
            builder.ToTable("collector_app_credentials");

            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasColumnName("id");

            builder.Property(e => e.CollectorId)
                .IsRequired()
                .HasColumnName("collector_id");

            builder.Property(e => e.UserId)
                .IsRequired()
                .HasColumnName("user_id");

            builder.Property(e => e.TenantId)
                .IsRequired()
                .HasColumnName("tenant_id");

            builder.Property(e => e.CredentialHash)
                .IsRequired()
                .HasColumnName("credential_hash")
                .HasMaxLength(256);

            builder.HasIndex(e => e.CredentialHash)
                .IsUnique();

            builder.Property(e => e.CredentialPrefix)
                .IsRequired()
                .HasColumnName("credential_prefix")
                .HasMaxLength(16);

            builder.Property(e => e.Status)
                .IsRequired()
                .HasColumnName("status")
                .HasMaxLength(20)
                .HasConversion<string>();

            builder.Property(e => e.CredentialVersion)
                .IsRequired()
                .HasColumnName("credential_version")
                .HasDefaultValue(1);

            builder.Property(e => e.RotationReason)
                .HasColumnName("rotation_reason")
                .HasMaxLength(100);

            builder.Property(e => e.InstallationId)
                .HasColumnName("installation_id");

            builder.Property(e => e.DeviceName)
                .HasColumnName("device_name")
                .HasMaxLength(150);

            builder.Property(e => e.CreatedByUserId)
                .HasColumnName("created_by_user_id");

            builder.Property(e => e.RevokedByUserId)
                .HasColumnName("revoked_by_user_id");

            builder.Property(e => e.CreatedAt)
                .IsRequired()
                .HasColumnName("created_at");

            builder.Property(e => e.ExpiresAt)
                .HasColumnName("expires_at");

            builder.Property(e => e.RevokedAt)
                .HasColumnName("revoked_at");

            builder.Property(e => e.LastUsedAt)
                .HasColumnName("last_used_at");

            builder.Property(e => e.UpdatedAt)
                .HasColumnName("updated_at");

            builder.Property(e => e.AppBuildNumber)
                .HasColumnName("app_build_number");

            builder.Property(e => e.AppVersion)
                .HasColumnName("app_version")
                .HasMaxLength(30);

            builder.Property(e => e.DeviceModel)
                .HasColumnName("device_model")
                .HasMaxLength(80);

            builder.Property(e => e.LastVersionCheckAt)
                .HasColumnName("last_version_check_at");

            builder.Property(e => e.Platform)
                .HasColumnName("platform")
                .HasMaxLength(20)
                .HasConversion<string>();

            // --- Relaciones / Claves Foráneas Físicas ---
            builder.HasOne<Collector>()
                .WithMany()
                .HasForeignKey(e => e.CollectorId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne<User>()
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne<Tenant>()
                .WithMany()
                .HasForeignKey(e => e.TenantId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne<User>()
                .WithMany()
                .HasForeignKey(e => e.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<User>()
                .WithMany()
                .HasForeignKey(e => e.RevokedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
