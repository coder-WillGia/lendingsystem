using LendingSystem.Core.Modules.Collectors.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LendingSystem.Infrastructure.Modules.Collectors.Persistence
{
    public sealed class CollectorEntityConfiguration : IEntityTypeConfiguration<Collector>
    {
        public void Configure(EntityTypeBuilder<Collector> builder)
        {
            builder.ToTable("collectors");
            builder.Property(e => e.TenantId).HasColumnName("tenant_id");
            builder.Property(e => e.UserId).HasColumnName("user_id");
            builder.HasIndex(e => e.UserId).IsUnique();
            builder.Property(e => e.PhoneNumber).HasColumnName("phone_number").HasMaxLength(20);
            builder.Property(e => e.IsActive).HasColumnName("is_active");

            builder.HasOne(e => e.User)
                .WithOne()
                .HasForeignKey<Collector>(e => e.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
