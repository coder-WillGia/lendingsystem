using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LendingSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class NormalizeCollectorCredentialsSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Platform",
                table: "collector_app_credentials",
                newName: "platform");

            migrationBuilder.RenameColumn(
                name: "LastVersionCheckAt",
                table: "collector_app_credentials",
                newName: "last_version_check_at");

            migrationBuilder.RenameColumn(
                name: "DeviceModel",
                table: "collector_app_credentials",
                newName: "device_model");

            migrationBuilder.RenameColumn(
                name: "AppVersion",
                table: "collector_app_credentials",
                newName: "app_version");

            migrationBuilder.RenameColumn(
                name: "AppBuildNumber",
                table: "collector_app_credentials",
                newName: "app_build_number");

            migrationBuilder.AlterColumn<string>(
                name: "platform",
                table: "collector_app_credentials",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "platform",
                table: "collector_app_credentials",
                newName: "Platform");

            migrationBuilder.RenameColumn(
                name: "last_version_check_at",
                table: "collector_app_credentials",
                newName: "LastVersionCheckAt");

            migrationBuilder.RenameColumn(
                name: "device_model",
                table: "collector_app_credentials",
                newName: "DeviceModel");

            migrationBuilder.RenameColumn(
                name: "app_version",
                table: "collector_app_credentials",
                newName: "AppVersion");

            migrationBuilder.RenameColumn(
                name: "app_build_number",
                table: "collector_app_credentials",
                newName: "AppBuildNumber");

            migrationBuilder.AlterColumn<int>(
                name: "Platform",
                table: "collector_app_credentials",
                type: "integer",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldNullable: true);
        }
    }
}
