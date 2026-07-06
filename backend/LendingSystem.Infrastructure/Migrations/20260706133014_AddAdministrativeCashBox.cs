using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LendingSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddAdministrativeCashBox : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "created_by_user_id",
                table: "payments",
                type: "uuid",
                nullable: true,
                comment: "Identificador del usuario (operador o administrador) que registró el cobro.");

            migrationBuilder.AddColumn<bool>(
                name: "is_office_box",
                table: "collectors",
                type: "boolean",
                nullable: false,
                defaultValue: false,
                comment: "Indica si este cobrador representa la caja de oficina central (caja administrativa).");

            migrationBuilder.CreateIndex(
                name: "IX_payments_created_by_user_id",
                table: "payments",
                column: "created_by_user_id");

            migrationBuilder.AddForeignKey(
                name: "FK_payments_users_created_by_user_id",
                table: "payments",
                column: "created_by_user_id",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_payments_users_created_by_user_id",
                table: "payments");

            migrationBuilder.DropIndex(
                name: "IX_payments_created_by_user_id",
                table: "payments");

            migrationBuilder.DropColumn(
                name: "created_by_user_id",
                table: "payments");

            migrationBuilder.DropColumn(
                name: "is_office_box",
                table: "collectors");
        }
    }
}
