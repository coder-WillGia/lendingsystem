using LendingSystem.Core.Modules.Auth.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LendingSystem.Infrastructure.Modules.Auth.Persistence
{
    public sealed class UserSessionEntityConfiguration : IEntityTypeConfiguration<UserSession>
    {
        public void Configure(EntityTypeBuilder<UserSession> builder)
        {
            builder.ToTable("user_sessions");
            builder.Property(e => e.UserId).IsRequired().HasColumnName("user_id");
            builder.Property(e => e.SessionId).IsRequired().HasColumnName("session_id");
            builder.HasIndex(e => e.SessionId).IsUnique();
            builder.Property(e => e.CreatedAt).IsRequired().HasColumnName("created_at");
            builder.Property(e => e.ExpiresAt).IsRequired().HasColumnName("expires_at");
            builder.Property(e => e.RevokedAt).HasColumnName("revoked_at");
            builder.Property(e => e.IsActive).IsRequired().HasColumnName("is_active");
            builder.Property(e => e.DeviceId).HasColumnName("device_id");
            builder.Property(e => e.DeviceName).HasColumnName("device_name");
            builder.Property(e => e.IpAddress).HasColumnName("ip_address").HasMaxLength(45);
            builder.Property(e => e.UserAgent).HasColumnName("user_agent");
            builder.Property(e => e.LastActivityAt).HasColumnName("last_activity_at");
            builder.Property(e => e.UpdatedAt).HasColumnName("updated_at");

            builder.HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
