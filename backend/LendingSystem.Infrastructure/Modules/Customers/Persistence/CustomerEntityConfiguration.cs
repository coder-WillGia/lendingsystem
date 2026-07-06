using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LendingSystem.Core.Modules.Customers.Domain;

namespace LendingSystem.Infrastructure.Modules.Customers.Persistence
{
    public class CustomerEntityConfiguration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.ToTable("customers", t => t.HasComment("Almacena los clientes o prestatarios de la plataforma."));

            builder.Property(e => e.TenantId)
                .HasColumnName("tenant_id")
                .HasComment("Identificador de la empresa (tenant) a la que pertenece el cliente.");

            builder.Property(e => e.Name)
                .IsRequired()
                .HasColumnName("name")
                .HasMaxLength(200)
                .HasComment("Nombre completo o razón social del cliente.");

            builder.Property(e => e.PhoneNumber)
                .HasColumnName("phone_number")
                .HasMaxLength(20)
                .HasComment("Número telefónico de contacto del cliente.");

            builder.Property(e => e.Address)
                .HasColumnName("address")
                .HasMaxLength(300)
                .HasComment("Dirección domiciliaria física o ubicación del cliente.");

            builder.Property(e => e.BusinessName)
                .HasColumnName("business_name")
                .HasMaxLength(150)
                .HasComment("Nombre del negocio o actividad comercial del cliente (opcional).");

            builder.Property(e => e.NationalId)
                .IsRequired()
                .HasColumnName("national_id")
                .HasMaxLength(20)
                .HasComment("Documento nacional de identidad oficial del cliente (DNI, Cédula, RFC, etc.).");

            builder.Property(e => e.IsActive)
                .HasColumnName("is_active")
                .HasComment("Indica si la cuenta del cliente está activa y apta para recibir préstamos.");

            // Composite unique index to avoid duplication inside same tenant
            builder.HasIndex(e => new { e.TenantId, e.NationalId }).IsUnique();
            builder.HasIndex(e => new { e.TenantId, e.PhoneNumber }).IsUnique();

            builder.OwnsOne(e => e.Location, loc =>
            {
                loc.Property(l => l.Latitude)
                    .HasColumnName("latitude")
                    .HasComment("Coordenada de latitud de la ubicación geográfica del cliente.");

                loc.Property(l => l.Longitude)
                    .HasColumnName("longitude")
                    .HasComment("Coordenada de longitud de la ubicación geográfica del cliente.");
            });
        }
    }
}
