using LendingSystem.Core.Modules.Auth.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LendingSystem.Infrastructure.Modules.Auth.Persistence
{
    public sealed class TenantEntityConfiguration : IEntityTypeConfiguration<Tenant>
    {
        public void Configure(EntityTypeBuilder<Tenant> builder)
        {
            builder.ToTable("tenants");
            builder.Property(e => e.Name).IsRequired().HasColumnName("name").HasMaxLength(150);
            builder.Property(e => e.BusinessName).IsRequired().HasColumnName("business_name").HasMaxLength(150);
            builder.Property(e => e.Ruc).IsRequired().HasColumnName("ruc").HasMaxLength(20);
            builder.HasIndex(e => e.Ruc).IsUnique();
            builder.Property(e => e.IsActive).HasColumnName("is_active");
        }
    }
}
