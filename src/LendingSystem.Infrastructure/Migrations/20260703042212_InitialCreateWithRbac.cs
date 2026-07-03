using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace LendingSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreateWithRbac : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "name",
                table: "collectors");

            migrationBuilder.DropColumn(
                name: "password_hash",
                table: "collectors");

            migrationBuilder.AddColumn<Guid>(
                name: "user_id",
                table: "collectors",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateTable(
                name: "rbac_permissions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    description = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_rbac_permissions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "rbac_roles",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    description = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_rbac_roles", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    full_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    email = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    password_hash = table.Column<string>(type: "text", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_users", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "rbac_role_permissions",
                columns: table => new
                {
                    role_id = table.Column<Guid>(type: "uuid", nullable: false),
                    permission_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_rbac_role_permissions", x => new { x.role_id, x.permission_id });
                    table.ForeignKey(
                        name: "FK_rbac_role_permissions_rbac_permissions_permission_id",
                        column: x => x.permission_id,
                        principalTable: "rbac_permissions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_rbac_role_permissions_rbac_roles_role_id",
                        column: x => x.role_id,
                        principalTable: "rbac_roles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "rbac_user_roles",
                columns: table => new
                {
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    role_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_rbac_user_roles", x => new { x.user_id, x.role_id });
                    table.ForeignKey(
                        name: "FK_rbac_user_roles_rbac_roles_role_id",
                        column: x => x.role_id,
                        principalTable: "rbac_roles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_rbac_user_roles_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "rbac_permissions",
                columns: new[] { "id", "code", "created_at", "description", "is_active" },
                values: new object[,]
                {
                    { new Guid("44444444-4444-4444-4444-000000000001"), "users.manage", new DateTime(2026, 7, 3, 4, 22, 11, 990, DateTimeKind.Utc).AddTicks(9120), "Manage platform users", true },
                    { new Guid("44444444-4444-4444-4444-000000000002"), "collectors.manage", new DateTime(2026, 7, 3, 4, 22, 11, 991, DateTimeKind.Utc).AddTicks(70), "Manage field collectors", true },
                    { new Guid("44444444-4444-4444-4444-000000000003"), "customers.read", new DateTime(2026, 7, 3, 4, 22, 11, 991, DateTimeKind.Utc).AddTicks(94), "View customer profiles", true },
                    { new Guid("44444444-4444-4444-4444-000000000004"), "customers.create", new DateTime(2026, 7, 3, 4, 22, 11, 991, DateTimeKind.Utc).AddTicks(112), "Create new customers", true },
                    { new Guid("44444444-4444-4444-4444-000000000005"), "customers.update", new DateTime(2026, 7, 3, 4, 22, 11, 991, DateTimeKind.Utc).AddTicks(129), "Update customer profiles", true },
                    { new Guid("44444444-4444-4444-4444-000000000006"), "loans.read", new DateTime(2026, 7, 3, 4, 22, 11, 991, DateTimeKind.Utc).AddTicks(151), "View all loans", true },
                    { new Guid("44444444-4444-4444-4444-000000000007"), "loans.read.own", new DateTime(2026, 7, 3, 4, 22, 11, 991, DateTimeKind.Utc).AddTicks(180), "View own assigned loans", true },
                    { new Guid("44444444-4444-4444-4444-000000000008"), "loans.create", new DateTime(2026, 7, 3, 4, 22, 11, 991, DateTimeKind.Utc).AddTicks(198), "Request a loan for a customer", true },
                    { new Guid("44444444-4444-4444-4444-000000000009"), "payments.read", new DateTime(2026, 7, 3, 4, 22, 11, 991, DateTimeKind.Utc).AddTicks(215), "View all payment history", true },
                    { new Guid("44444444-4444-4444-4444-000000000010"), "payments.read.own", new DateTime(2026, 7, 3, 4, 22, 11, 991, DateTimeKind.Utc).AddTicks(234), "View own recorded payments", true },
                    { new Guid("44444444-4444-4444-4444-000000000011"), "payments.create", new DateTime(2026, 7, 3, 4, 22, 11, 991, DateTimeKind.Utc).AddTicks(251), "Record payment for loan installments", true },
                    { new Guid("44444444-4444-4444-4444-000000000012"), "expenses.read", new DateTime(2026, 7, 3, 4, 22, 11, 991, DateTimeKind.Utc).AddTicks(268), "View all route expenses", true },
                    { new Guid("44444444-4444-4444-4444-000000000013"), "expenses.read.own", new DateTime(2026, 7, 3, 4, 22, 11, 991, DateTimeKind.Utc).AddTicks(286), "View own route expenses", true },
                    { new Guid("44444444-4444-4444-4444-000000000014"), "expenses.create", new DateTime(2026, 7, 3, 4, 22, 11, 991, DateTimeKind.Utc).AddTicks(304), "Register fuel/route expenses", true },
                    { new Guid("44444444-4444-4444-4444-000000000015"), "expenses.approve", new DateTime(2026, 7, 3, 4, 22, 11, 991, DateTimeKind.Utc).AddTicks(322), "Approve/Reject collector expenses", true },
                    { new Guid("44444444-4444-4444-4444-000000000016"), "cash_movements.read", new DateTime(2026, 7, 3, 4, 22, 11, 991, DateTimeKind.Utc).AddTicks(338), "View cash register audits", true },
                    { new Guid("44444444-4444-4444-4444-000000000017"), "cash_movements.read.own", new DateTime(2026, 7, 3, 4, 22, 11, 991, DateTimeKind.Utc).AddTicks(356), "View own cash balances", true },
                    { new Guid("44444444-4444-4444-4444-000000000018"), "cash_movements.create", new DateTime(2026, 7, 3, 4, 22, 11, 991, DateTimeKind.Utc).AddTicks(375), "Log manual box movements", true },
                    { new Guid("44444444-4444-4444-4444-000000000019"), "reports.read", new DateTime(2026, 7, 3, 4, 22, 11, 991, DateTimeKind.Utc).AddTicks(393), "Access financial analytics reports", true }
                });

            migrationBuilder.InsertData(
                table: "rbac_roles",
                columns: new[] { "id", "created_at", "description", "is_active", "name" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), new DateTime(2026, 7, 3, 4, 22, 11, 989, DateTimeKind.Utc).AddTicks(9198), "System Administrator", true, "Admin" },
                    { new Guid("22222222-2222-2222-2222-222222222222"), new DateTime(2026, 7, 3, 4, 22, 11, 990, DateTimeKind.Utc).AddTicks(272), "Field Money Collector", true, "Collector" }
                });

            migrationBuilder.InsertData(
                table: "users",
                columns: new[] { "id", "created_at", "email", "full_name", "is_active", "password_hash" },
                values: new object[] { new Guid("33333333-3333-3333-3333-333333333333"), new DateTime(2026, 7, 3, 4, 22, 11, 991, DateTimeKind.Utc).AddTicks(2820), "admin@lending.com", "System Administrator", true, "AQAAAAEAACcQAAAAEGl4t5+N8uF5W7xXvU6fIe4S42v7lF9X/8L8t2rQ8X1z==" });

            migrationBuilder.InsertData(
                table: "rbac_role_permissions",
                columns: new[] { "permission_id", "role_id" },
                values: new object[,]
                {
                    { new Guid("44444444-4444-4444-4444-000000000001"), new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("44444444-4444-4444-4444-000000000002"), new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("44444444-4444-4444-4444-000000000003"), new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("44444444-4444-4444-4444-000000000004"), new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("44444444-4444-4444-4444-000000000005"), new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("44444444-4444-4444-4444-000000000006"), new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("44444444-4444-4444-4444-000000000008"), new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("44444444-4444-4444-4444-000000000009"), new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("44444444-4444-4444-4444-000000000012"), new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("44444444-4444-4444-4444-000000000015"), new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("44444444-4444-4444-4444-000000000016"), new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("44444444-4444-4444-4444-000000000019"), new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("44444444-4444-4444-4444-000000000003"), new Guid("22222222-2222-2222-2222-222222222222") },
                    { new Guid("44444444-4444-4444-4444-000000000004"), new Guid("22222222-2222-2222-2222-222222222222") },
                    { new Guid("44444444-4444-4444-4444-000000000007"), new Guid("22222222-2222-2222-2222-222222222222") },
                    { new Guid("44444444-4444-4444-4444-000000000008"), new Guid("22222222-2222-2222-2222-222222222222") },
                    { new Guid("44444444-4444-4444-4444-000000000010"), new Guid("22222222-2222-2222-2222-222222222222") },
                    { new Guid("44444444-4444-4444-4444-000000000011"), new Guid("22222222-2222-2222-2222-222222222222") },
                    { new Guid("44444444-4444-4444-4444-000000000013"), new Guid("22222222-2222-2222-2222-222222222222") },
                    { new Guid("44444444-4444-4444-4444-000000000014"), new Guid("22222222-2222-2222-2222-222222222222") },
                    { new Guid("44444444-4444-4444-4444-000000000017"), new Guid("22222222-2222-2222-2222-222222222222") },
                    { new Guid("44444444-4444-4444-4444-000000000018"), new Guid("22222222-2222-2222-2222-222222222222") }
                });

            migrationBuilder.InsertData(
                table: "rbac_user_roles",
                columns: new[] { "role_id", "user_id" },
                values: new object[] { new Guid("11111111-1111-1111-1111-111111111111"), new Guid("33333333-3333-3333-3333-333333333333") });

            migrationBuilder.CreateIndex(
                name: "IX_collectors_user_id",
                table: "collectors",
                column: "user_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_rbac_permissions_code",
                table: "rbac_permissions",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_rbac_role_permissions_permission_id",
                table: "rbac_role_permissions",
                column: "permission_id");

            migrationBuilder.CreateIndex(
                name: "IX_rbac_roles_name",
                table: "rbac_roles",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_rbac_user_roles_role_id",
                table: "rbac_user_roles",
                column: "role_id");

            migrationBuilder.CreateIndex(
                name: "IX_users_email",
                table: "users",
                column: "email",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_collectors_users_user_id",
                table: "collectors",
                column: "user_id",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_collectors_users_user_id",
                table: "collectors");

            migrationBuilder.DropTable(
                name: "rbac_role_permissions");

            migrationBuilder.DropTable(
                name: "rbac_user_roles");

            migrationBuilder.DropTable(
                name: "rbac_permissions");

            migrationBuilder.DropTable(
                name: "rbac_roles");

            migrationBuilder.DropTable(
                name: "users");

            migrationBuilder.DropIndex(
                name: "IX_collectors_user_id",
                table: "collectors");

            migrationBuilder.DropColumn(
                name: "user_id",
                table: "collectors");

            migrationBuilder.AddColumn<string>(
                name: "name",
                table: "collectors",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "password_hash",
                table: "collectors",
                type: "text",
                nullable: false,
                defaultValue: "");
        }
    }
}
