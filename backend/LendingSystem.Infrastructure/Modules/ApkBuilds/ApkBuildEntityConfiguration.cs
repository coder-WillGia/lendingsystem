using LendingSystem.Core.Modules.ApkBuilds.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LendingSystem.Infrastructure.Modules.ApkBuilds
{
    public sealed class ApkBuildEntityConfiguration : IEntityTypeConfiguration<ApkBuild>
    {
        public void Configure(EntityTypeBuilder<ApkBuild> builder)
        {
            builder.ToTable("apk_builds");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.TenantId)
                .HasColumnName("tenant_id")
                .IsRequired();

            builder.Property(e => e.CollectorId)
                .HasColumnName("collector_id")
                .IsRequired();

            builder.Property(e => e.Status)
                .HasColumnName("status")
                .HasConversion<string>()
                .IsRequired();

            builder.Property(e => e.SecureUrl)
                .HasColumnName("secure_url")
                .HasMaxLength(1000)
                .IsRequired(false);

            builder.Property(e => e.CloudinaryPublicId)
                .HasColumnName("cloudinary_public_id")
                .HasMaxLength(500)
                .IsRequired(false);

            builder.Property(e => e.ExpiresAt)
                .HasColumnName("expires_at")
                .IsRequired(false);
        }
    }
}
