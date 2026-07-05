using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LendingSystem.Core.Modules.Customers.Domain;

namespace LendingSystem.Infrastructure.Modules.Customers.Persistence
{
    public class CustomerEntityConfiguration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.ToTable("customers");
            builder.Property(e => e.TenantId).HasColumnName("tenant_id");
            builder.Property(e => e.Name).IsRequired().HasColumnName("name").HasMaxLength(200);
            builder.Property(e => e.PhoneNumber).HasColumnName("phone_number").HasMaxLength(20);
            builder.Property(e => e.Address).HasColumnName("address").HasMaxLength(300);
            builder.Property(e => e.BusinessName).HasColumnName("business_name").HasMaxLength(150);
            builder.Property(e => e.NationalId).IsRequired().HasColumnName("national_id").HasMaxLength(20);
            builder.Property(e => e.IsActive).HasColumnName("is_active");

            // Composite unique index to avoid duplication inside same tenant
            builder.HasIndex(e => new { e.TenantId, e.NationalId }).IsUnique();
            builder.HasIndex(e => new { e.TenantId, e.PhoneNumber }).IsUnique();

            builder.OwnsOne(e => e.Location, loc =>
            {
                loc.Property(l => l.Latitude).HasColumnName("latitude");
                loc.Property(l => l.Longitude).HasColumnName("longitude");
            });
        }
    }
}
