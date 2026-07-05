using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LendingSystem.Core.Modules.AppVersions.Domain.Entities;
using LendingSystem.Core.Modules.Auth.Domain.Entities;

namespace LendingSystem.Infrastructure.Modules.AppVersions.Persistence
{
    public sealed class AppVersionEntityConfiguration : IEntityTypeConfiguration<AppVersion>
    {
        public void Configure(EntityTypeBuilder<AppVersion> builder)
        {
            builder.ToTable("app_versions");

            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasColumnName("id");

            builder.Property(e => e.Platform)
                .IsRequired()
                .HasColumnName("platform")
                .HasMaxLength(20)
                .HasConversion<string>();

            builder.Property(e => e.Version)
                .IsRequired()
                .HasColumnName("version")
                .HasMaxLength(50);

            builder.Property(e => e.BuildNumber)
                .IsRequired()
                .HasColumnName("build_number");

            builder.Property(e => e.DownloadUrl)
                .IsRequired()
                .HasColumnName("download_url");

            builder.Property(e => e.FileHash)
                .IsRequired()
                .HasColumnName("file_hash")
                .HasMaxLength(256);

            builder.Property(e => e.Changelog)
                .IsRequired()
                .HasColumnName("changelog");

            builder.Property(e => e.IsRequired)
                .IsRequired()
                .HasColumnName("is_required");

            builder.Property(e => e.IsActive)
                .IsRequired()
                .HasColumnName("is_active");

            builder.Property(e => e.CreatedByUserId)
                .HasColumnName("created_by_user_id");

            builder.Property(e => e.PublishedAt)
                .HasColumnName("published_at");

            builder.Property(e => e.CreatedAt)
                .IsRequired()
                .HasColumnName("created_at");

            builder.Property(e => e.UpdatedAt)
                .HasColumnName("updated_at");

            // --- Relación / Clave Foránea Física ---
            builder.HasOne<User>()
                .WithMany()
                .HasForeignKey(e => e.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
