using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LendingSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddLoanCreationAuditAndNullableCollector : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<Guid>(
                name: "collector_id",
                table: "loans",
                type: "uuid",
                nullable: true,
                comment: "Identificador del cobrador que creó y aprobó el préstamo.",
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldComment: "Identificador del cobrador que creó y aprobó el préstamo.");

            migrationBuilder.AddColumn<Guid>(
                name: "created_by_user_id",
                table: "loans",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                comment: "Identificador del usuario (administrador o cobrador) que registró el préstamo.");

            migrationBuilder.CreateIndex(
                name: "IX_loans_created_by_user_id",
                table: "loans",
                column: "created_by_user_id");

            migrationBuilder.AddForeignKey(
                name: "FK_loans_users_created_by_user_id",
                table: "loans",
                column: "created_by_user_id",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_loans_users_created_by_user_id",
                table: "loans");

            migrationBuilder.DropIndex(
                name: "IX_loans_created_by_user_id",
                table: "loans");

            migrationBuilder.DropColumn(
                name: "created_by_user_id",
                table: "loans");

            migrationBuilder.AlterColumn<Guid>(
                name: "collector_id",
                table: "loans",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                comment: "Identificador del cobrador que creó y aprobó el préstamo.",
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true,
                oldComment: "Identificador del cobrador que creó y aprobó el préstamo.");
        }
    }
}
