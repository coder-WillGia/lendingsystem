using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LendingSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateCollectorCredentialsAndAppVersions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AppBuildNumber",
                table: "collector_app_credentials",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AppVersion",
                table: "collector_app_credentials",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DeviceModel",
                table: "collector_app_credentials",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastVersionCheckAt",
                table: "collector_app_credentials",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Platform",
                table: "collector_app_credentials",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "RevokedByUserId",
                table: "collector_app_credentials",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "app_versions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    platform = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    version = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    build_number = table.Column<int>(type: "integer", nullable: false),
                    download_url = table.Column<string>(type: "text", nullable: false),
                    file_hash = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    changelog = table.Column<string>(type: "text", nullable: false),
                    is_required = table.Column<bool>(type: "boolean", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    published_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_app_versions", x => x.id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "app_versions");

            migrationBuilder.DropColumn(
                name: "AppBuildNumber",
                table: "collector_app_credentials");

            migrationBuilder.DropColumn(
                name: "AppVersion",
                table: "collector_app_credentials");

            migrationBuilder.DropColumn(
                name: "DeviceModel",
                table: "collector_app_credentials");

            migrationBuilder.DropColumn(
                name: "LastVersionCheckAt",
                table: "collector_app_credentials");

            migrationBuilder.DropColumn(
                name: "Platform",
                table: "collector_app_credentials");

            migrationBuilder.DropColumn(
                name: "RevokedByUserId",
                table: "collector_app_credentials");
        }
    }
}
