using LendingSystem.Core.Modules.Collectors.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LendingSystem.Infrastructure.Modules.Collectors.Persistence
{
    public sealed class CollectorEntityConfiguration : IEntityTypeConfiguration<Collector>
    {
        public void Configure(EntityTypeBuilder<Collector> builder)
        {
            builder.ToTable("collectors", t => t.HasComment("Perfil operativo del cobrador en campo, enlazado a su cuenta de usuario."));

            builder.Property(e => e.TenantId)
                .HasColumnName("tenant_id")
                .HasComment("Identificador de la empresa (tenant) a la que pertenece el cobrador.");

            builder.Property(e => e.UserId)
                .HasColumnName("user_id")
                .HasComment("Identificador de la cuenta de usuario global vinculada (relación 1:1).");

            builder.HasIndex(e => e.UserId)
                .IsUnique();

            builder.Property(e => e.PhoneNumber)
                .HasColumnName("phone_number")
                .HasMaxLength(20)
                .HasComment("Número de teléfono móvil del cobrador.");

            builder.Property(e => e.IsActive)
                .HasColumnName("is_active")
                .HasComment("Indica si el cobrador está activo y habilitado para operar en campo.");

            builder.Property(e => e.IsOfficeBox)
                .HasColumnName("is_office_box")
                .HasDefaultValue(false)
                .IsRequired()
                .HasComment("Indica si este cobrador representa la caja de oficina central (caja administrativa).");

            builder.HasOne(e => e.User)
                .WithOne()
                .HasForeignKey<Collector>(e => e.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
