using LendingSystem.Core.Modules.Auth.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LendingSystem.Infrastructure.Modules.Auth.Persistence
{
    public sealed class RoleAssignmentEntityConfiguration : IEntityTypeConfiguration<RoleAssignment>
    {
        public void Configure(EntityTypeBuilder<RoleAssignment> builder)
        {
            builder.ToTable("rbac_role_assignments", t => t.HasComment("Define la jerarquía o asignaciones entre roles de seguridad (permite herencia de roles)."));

            builder.HasKey(e => new { e.SourceRoleId, e.TargetRoleId });

            builder.Property(e => e.SourceRoleId)
                .HasColumnName("source_role_id")
                .HasComment("Identificador del rol origen (rol contenedor o de mayor rango en la jerarquía).");

            builder.Property(e => e.TargetRoleId)
                .HasColumnName("target_role_id")
                .HasComment("Identificador del rol destino (rol heredado o de menor rango en la jerarquía).");

            builder.HasOne(e => e.SourceRole)
                .WithMany()
                .HasForeignKey(e => e.SourceRoleId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(e => e.TargetRole)
                .WithMany()
                .HasForeignKey(e => e.TargetRoleId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
