using LendingSystem.Core.Modules.Auth.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LendingSystem.Infrastructure.Modules.Auth.Persistence
{
    public sealed class PermissionEntityConfiguration : IEntityTypeConfiguration<Permission>
    {
        public void Configure(EntityTypeBuilder<Permission> builder)
        {
            builder.ToTable("rbac_permissions");
            builder.Property(e => e.Code).IsRequired().HasColumnName("code").HasMaxLength(50);
            builder.HasIndex(e => e.Code).IsUnique();
            builder.Property(e => e.Description).HasColumnName("description").HasMaxLength(250);
            builder.Property(e => e.IsActive).HasColumnName("is_active");
        }
    }
}
