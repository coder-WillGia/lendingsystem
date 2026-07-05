using LendingSystem.Core.Modules.Auth.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LendingSystem.Infrastructure.Modules.Auth.Persistence
{
    public sealed class UserEntityConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("users");
            builder.Property(e => e.TenantId).HasColumnName("tenant_id");
            builder.Property(e => e.FullName).IsRequired().HasColumnName("full_name").HasMaxLength(150);
            builder.Property(e => e.Email).IsRequired().HasColumnName("email").HasMaxLength(150);
            builder.HasIndex(e => e.Email).IsUnique();
            builder.Property(e => e.PasswordHash).IsRequired().HasColumnName("password_hash");
            builder.Property(e => e.IsActive).HasColumnName("is_active");
        }
    }
}
