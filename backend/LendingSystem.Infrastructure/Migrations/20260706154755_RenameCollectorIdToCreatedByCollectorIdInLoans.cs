using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LendingSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RenameCollectorIdToCreatedByCollectorIdInLoans : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "collector_id",
                table: "loans",
                newName: "created_by_collector_id");

            migrationBuilder.AlterColumn<Guid>(
                name: "created_by_collector_id",
                table: "loans",
                type: "uuid",
                nullable: true,
                comment: "Identificador del cobrador o caja central que originó y aprobó el préstamo.",
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true,
                oldComment: "Identificador del cobrador que creó y aprobó el préstamo.");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "created_by_collector_id",
                table: "loans",
                newName: "collector_id");

            migrationBuilder.AlterColumn<Guid>(
                name: "collector_id",
                table: "loans",
                type: "uuid",
                nullable: true,
                comment: "Identificador del cobrador que creó y aprobó el préstamo.",
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true,
                oldComment: "Identificador del cobrador o caja central que originó y aprobó el préstamo.");
        }
    }
}
