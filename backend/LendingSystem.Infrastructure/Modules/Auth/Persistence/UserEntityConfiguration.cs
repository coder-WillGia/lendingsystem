using LendingSystem.Core.Modules.Auth.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LendingSystem.Infrastructure.Modules.Auth.Persistence
{
    public sealed class UserEntityConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("users", t => t.HasComment("Almacena las cuentas de usuario globales del sistema (credenciales de acceso)."));

            builder.Property(e => e.Id)
                .HasColumnName("id")
                .HasComment("Identificador único de la cuenta de usuario.");

            builder.Property(e => e.TenantId)
                .HasColumnName("tenant_id")
                .HasComment("Identificador de la empresa (tenant) a la que pertenece el usuario. Nulo para administradores globales.");

            builder.Property(e => e.FullName)
                .IsRequired()
                .HasColumnName("full_name")
                .HasMaxLength(150)
                .HasComment("Nombre completo del operador.");

            builder.Property(e => e.Email)
                .IsRequired()
                .HasColumnName("email")
                .HasMaxLength(150)
                .HasComment("Correo electrónico único (utilizado como identificador de login).");

            builder.HasIndex(e => e.Email)
                .IsUnique();

            builder.Property(e => e.PasswordHash)
                .IsRequired()
                .HasColumnName("password_hash")
                .HasComment("Hash encriptado de la contraseña del usuario (Bcrypt/Argon2).");

            builder.Property(e => e.IsActive)
                .HasColumnName("is_active")
                .HasComment("Indica si el usuario está activo o suspendido.");
        }
    }
}
