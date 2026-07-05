using LendingSystem.Core.Modules.Auth.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LendingSystem.Infrastructure.Modules.Auth.Persistence
{
    public sealed class TenantEntityConfiguration : IEntityTypeConfiguration<Tenant>
    {
        public void Configure(EntityTypeBuilder<Tenant> builder)
        {
            builder.ToTable("tenants", t => t.HasComment("Almacena las empresas o inquilinos de la plataforma para aislamiento multi-empresa."));

            builder.Property(e => e.Id)
                .HasColumnName("id")
                .HasComment("Identificador único de la empresa.");

            builder.Property(e => e.Name)
                .IsRequired()
                .HasColumnName("name")
                .HasMaxLength(150)
                .HasComment("Nombre oficial o razón social de la empresa.");

            builder.Property(e => e.BusinessName)
                .IsRequired()
                .HasColumnName("business_name")
                .HasMaxLength(150)
                .HasComment("Nombre comercial descriptivo de la empresa.");

            builder.Property(e => e.Ruc)
                .IsRequired()
                .HasColumnName("ruc")
                .HasMaxLength(20)
                .HasComment("Registro único de contribuyente (identificador tributario único).");

            builder.HasIndex(e => e.Ruc)
                .IsUnique();

            builder.Property(e => e.IsActive)
                .HasColumnName("is_active")
                .HasComment("Indica si la empresa está activa o suspendida en el sistema.");
        }
    }
}
