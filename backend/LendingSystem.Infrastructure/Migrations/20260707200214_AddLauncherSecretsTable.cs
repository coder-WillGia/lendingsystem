using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LendingSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddLauncherSecretsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "secret_launcher_codes",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false, comment: "Identificador único del registro del código secreto."),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false, comment: "Identificador de la empresa (tenant) al que pertenece el código secreto."),
                    launcher_code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false, comment: "Código secreto (caracteres o patrón) requerido para acceder al Launcher de la app móvil."),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, comment: "Indica si el código secreto está activo para el tenant."),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, comment: "Fecha de creación del registro."),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true, comment: "Fecha de última actualización del registro.")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_secret_launcher_codes", x => x.id);
                    table.ForeignKey(
                        name: "FK_secret_launcher_codes_tenants_tenant_id",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "Almacena los códigos secretos del Launcher para el primer filtro de seguridad de la aplicación móvil de cada empresa (tenant).");

            migrationBuilder.CreateIndex(
                name: "IX_secret_launcher_codes_tenant_id",
                table: "secret_launcher_codes",
                column: "tenant_id",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "secret_launcher_codes");
        }
    }
}
