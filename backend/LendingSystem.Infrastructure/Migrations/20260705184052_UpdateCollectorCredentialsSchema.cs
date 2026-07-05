using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LendingSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateCollectorCredentialsSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "device_id",
                table: "collector_app_credentials");

            migrationBuilder.AddColumn<int>(
                name: "credential_version",
                table: "collector_app_credentials",
                type: "integer",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<Guid>(
                name: "installation_id",
                table: "collector_app_credentials",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "rotation_reason",
                table: "collector_app_credentials",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "credential_version",
                table: "collector_app_credentials");

            migrationBuilder.DropColumn(
                name: "installation_id",
                table: "collector_app_credentials");

            migrationBuilder.DropColumn(
                name: "rotation_reason",
                table: "collector_app_credentials");

            migrationBuilder.AddColumn<string>(
                name: "device_id",
                table: "collector_app_credentials",
                type: "text",
                nullable: true);
        }
    }
}
