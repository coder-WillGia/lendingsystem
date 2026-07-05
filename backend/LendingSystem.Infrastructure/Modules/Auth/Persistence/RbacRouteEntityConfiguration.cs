using LendingSystem.Core.Modules.Auth.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LendingSystem.Infrastructure.Modules.Auth.Persistence
{
    public sealed class RbacRouteEntityConfiguration : IEntityTypeConfiguration<RbacRoute>
    {
        public void Configure(EntityTypeBuilder<RbacRoute> builder)
        {
            builder.ToTable("rbac_routes");
            builder.Property(e => e.Path).IsRequired().HasColumnName("path").HasMaxLength(250);
            builder.HasIndex(e => e.Path).IsUnique();
            builder.Property(e => e.Name).IsRequired().HasColumnName("name").HasMaxLength(100);
            builder.Property(e => e.IsLanding).HasColumnName("is_landing");
            builder.Property(e => e.PermissionId).HasColumnName("permission_id");

            builder.HasOne(e => e.Permission)
                .WithMany()
                .HasForeignKey(e => e.PermissionId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
