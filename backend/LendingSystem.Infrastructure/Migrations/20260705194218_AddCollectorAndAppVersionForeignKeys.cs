using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LendingSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddCollectorAndAppVersionForeignKeys : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "RevokedByUserId",
                table: "collector_app_credentials",
                newName: "revoked_by_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_collector_app_credentials_collector_id",
                table: "collector_app_credentials",
                column: "collector_id");

            migrationBuilder.CreateIndex(
                name: "IX_collector_app_credentials_created_by_user_id",
                table: "collector_app_credentials",
                column: "created_by_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_collector_app_credentials_revoked_by_user_id",
                table: "collector_app_credentials",
                column: "revoked_by_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_collector_app_credentials_tenant_id",
                table: "collector_app_credentials",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "IX_collector_app_credentials_user_id",
                table: "collector_app_credentials",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "IX_app_versions_created_by_user_id",
                table: "app_versions",
                column: "created_by_user_id");

            migrationBuilder.AddForeignKey(
                name: "FK_app_versions_users_created_by_user_id",
                table: "app_versions",
                column: "created_by_user_id",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_collector_app_credentials_collectors_collector_id",
                table: "collector_app_credentials",
                column: "collector_id",
                principalTable: "collectors",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_collector_app_credentials_tenants_tenant_id",
                table: "collector_app_credentials",
                column: "tenant_id",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_collector_app_credentials_users_created_by_user_id",
                table: "collector_app_credentials",
                column: "created_by_user_id",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_collector_app_credentials_users_revoked_by_user_id",
                table: "collector_app_credentials",
                column: "revoked_by_user_id",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_collector_app_credentials_users_user_id",
                table: "collector_app_credentials",
                column: "user_id",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_app_versions_users_created_by_user_id",
                table: "app_versions");

            migrationBuilder.DropForeignKey(
                name: "FK_collector_app_credentials_collectors_collector_id",
                table: "collector_app_credentials");

            migrationBuilder.DropForeignKey(
                name: "FK_collector_app_credentials_tenants_tenant_id",
                table: "collector_app_credentials");

            migrationBuilder.DropForeignKey(
                name: "FK_collector_app_credentials_users_created_by_user_id",
                table: "collector_app_credentials");

            migrationBuilder.DropForeignKey(
                name: "FK_collector_app_credentials_users_revoked_by_user_id",
                table: "collector_app_credentials");

            migrationBuilder.DropForeignKey(
                name: "FK_collector_app_credentials_users_user_id",
                table: "collector_app_credentials");

            migrationBuilder.DropIndex(
                name: "IX_collector_app_credentials_collector_id",
                table: "collector_app_credentials");

            migrationBuilder.DropIndex(
                name: "IX_collector_app_credentials_created_by_user_id",
                table: "collector_app_credentials");

            migrationBuilder.DropIndex(
                name: "IX_collector_app_credentials_revoked_by_user_id",
                table: "collector_app_credentials");

            migrationBuilder.DropIndex(
                name: "IX_collector_app_credentials_tenant_id",
                table: "collector_app_credentials");

            migrationBuilder.DropIndex(
                name: "IX_collector_app_credentials_user_id",
                table: "collector_app_credentials");

            migrationBuilder.DropIndex(
                name: "IX_app_versions_created_by_user_id",
                table: "app_versions");

            migrationBuilder.RenameColumn(
                name: "revoked_by_user_id",
                table: "collector_app_credentials",
                newName: "RevokedByUserId");
        }
    }
}
