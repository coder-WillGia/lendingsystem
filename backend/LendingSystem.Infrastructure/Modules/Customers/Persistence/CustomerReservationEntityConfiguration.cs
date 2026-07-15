using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LendingSystem.Core.Modules.Customers.Domain;

namespace LendingSystem.Infrastructure.Modules.Customers.Persistence
{
    public class CustomerReservationEntityConfiguration : IEntityTypeConfiguration<CustomerReservation>
    {
        public void Configure(EntityTypeBuilder<CustomerReservation> builder)
        {
            builder.ToTable("customer_reservations", t => t.HasComment("Almacena las reservas temporales de clientes para cobro en ruta."));

            builder.Property(e => e.TenantId)
                .HasColumnName("tenant_id")
                .IsRequired()
                .HasComment("Identificador de la empresa (tenant) a la que pertenece la reserva.");

            builder.Property(e => e.CustomerId)
                .HasColumnName("customer_id")
                .IsRequired()
                .HasComment("Identificador del cliente reservado.");

            builder.Property(e => e.CollectorId)
                .HasColumnName("collector_id")
                .IsRequired()
                .HasComment("Identificador del cobrador que reservó al cliente.");

            builder.Property(e => e.ReservedAt)
                .HasColumnName("reserved_at")
                .IsRequired()
                .HasComment("Fecha y hora exacta en la que se inició la reserva.");

            builder.Property(e => e.ExpiresAt)
                .HasColumnName("expires_at")
                .IsRequired()
                .HasComment("Fecha y hora en la que expira la reserva (ej: +30 minutos).");

            builder.Property(e => e.AllowRemotePayment)
                .HasColumnName("allow_remote_payment")
                .IsRequired()
                .HasDefaultValue(false)
                .HasComment("Indica si se permite cobro remoto omitiendo validación de proximidad.");

            builder.HasIndex(e => new { e.TenantId, e.CustomerId });
            builder.HasIndex(e => new { e.TenantId, e.CollectorId });
        }
    }
}
