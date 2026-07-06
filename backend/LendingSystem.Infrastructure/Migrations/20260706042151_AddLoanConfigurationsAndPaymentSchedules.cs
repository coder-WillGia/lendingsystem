using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace LendingSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddLoanConfigurationsAndPaymentSchedules : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_installments_loans_loan_id",
                table: "installments");

            migrationBuilder.DropPrimaryKey(
                name: "PK_installments",
                table: "installments");

            migrationBuilder.RenameTable(
                name: "installments",
                newName: "payment_schedules");

            migrationBuilder.RenameColumn(
                name: "total_due",
                table: "loans",
                newName: "total_to_pay");

            migrationBuilder.RenameColumn(
                name: "amount_paid",
                table: "payment_schedules",
                newName: "paid_amount");

            migrationBuilder.RenameIndex(
                name: "IX_installments_loan_id",
                table: "payment_schedules",
                newName: "IX_payment_schedules_loan_id");

            migrationBuilder.AlterTable(
                name: "payment_schedules",
                comment: "Cuotas o amortizaciones planificadas para el pago de un préstamo (cronograma de pagos).",
                oldComment: "Cuotas o amortizaciones planificadas para el pago de un préstamo.");

            migrationBuilder.AlterColumn<DateTime>(
                name: "start_date",
                table: "loans",
                type: "timestamp with time zone",
                nullable: false,
                comment: "Fecha y hora de inicio del préstamo.",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldComment: "Fecha de inicio del préstamo.");

            migrationBuilder.AlterColumn<decimal>(
                name: "interest_rate",
                table: "loans",
                type: "numeric(5,4)",
                precision: 5,
                scale: 4,
                nullable: false,
                comment: "Tasa de interés aplicada al préstamo en formato decimal (ej: 0.1890 para 18.90%).",
                oldClrType: typeof(decimal),
                oldType: "numeric(5,4)",
                oldPrecision: 5,
                oldScale: 4,
                oldComment: "Tasa de interés aplicada al préstamo en formato decimal (ej: 0.2000 para 20%).");

            migrationBuilder.AlterColumn<DateOnly>(
                name: "due_date",
                table: "loans",
                type: "date",
                nullable: false,
                comment: "Fecha de vencimiento final del préstamo (local de negocio).",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldComment: "Fecha límite de vencimiento del préstamo.");

            migrationBuilder.AddColumn<bool>(
                name: "exclude_sundays",
                table: "loans",
                type: "boolean",
                nullable: false,
                defaultValue: false,
                comment: "Indica si se excluyen los domingos del cronograma de cobro.");

            migrationBuilder.AddColumn<DateOnly>(
                name: "first_payment_date",
                table: "loans",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1),
                comment: "Fecha del primer pago planificado (local de negocio).");

            migrationBuilder.AddColumn<DateOnly>(
                name: "last_payment_date",
                table: "loans",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1),
                comment: "Fecha del último pago planificado (local de negocio).");

            migrationBuilder.AddColumn<int>(
                name: "loan_config_id",
                table: "loans",
                type: "integer",
                nullable: true,
                comment: "Identificador de la configuración de plazo y tasa de interés aplicada.");

            migrationBuilder.AddColumn<int>(
                name: "total_installments",
                table: "loans",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                comment: "Cantidad real de cuotas cobrables generadas.");

            migrationBuilder.AlterColumn<DateOnly>(
                name: "due_date",
                table: "payment_schedules",
                type: "date",
                nullable: false,
                comment: "Fecha límite de pago de esta cuota (local de negocio).",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldComment: "Fecha límite de pago de esta cuota.");

            migrationBuilder.AddPrimaryKey(
                name: "PK_payment_schedules",
                table: "payment_schedules",
                column: "id");

            migrationBuilder.CreateTable(
                name: "loan_configurations",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false, comment: "Identificador único de la configuración.")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    term_in_days = table.Column<int>(type: "integer", nullable: false, comment: "Plazo total del préstamo expresado en días."),
                    interest_rate = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false, comment: "Tasa de interés expresada en porcentaje (ej: 18.90 para 18.90%)."),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true, comment: "Indica si la configuración está activa para nuevos préstamos."),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, comment: "Fecha de creación del registro."),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true, comment: "Fecha de última actualización del registro.")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_loan_configurations", x => x.id);
                },
                comment: "Almacena la configuración de plazos y tasas de interés predefinidas para los préstamos.");

            migrationBuilder.CreateIndex(
                name: "IX_loans_loan_config_id",
                table: "loans",
                column: "loan_config_id");

            migrationBuilder.AddForeignKey(
                name: "FK_loans_loan_configurations_loan_config_id",
                table: "loans",
                column: "loan_config_id",
                principalTable: "loan_configurations",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_payment_schedules_loans_loan_id",
                table: "payment_schedules",
                column: "loan_id",
                principalTable: "loans",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_loans_loan_configurations_loan_config_id",
                table: "loans");

            migrationBuilder.DropForeignKey(
                name: "FK_payment_schedules_loans_loan_id",
                table: "payment_schedules");

            migrationBuilder.DropTable(
                name: "loan_configurations");

            migrationBuilder.DropIndex(
                name: "IX_loans_loan_config_id",
                table: "loans");

            migrationBuilder.DropPrimaryKey(
                name: "PK_payment_schedules",
                table: "payment_schedules");

            migrationBuilder.DropColumn(
                name: "exclude_sundays",
                table: "loans");

            migrationBuilder.DropColumn(
                name: "first_payment_date",
                table: "loans");

            migrationBuilder.DropColumn(
                name: "last_payment_date",
                table: "loans");

            migrationBuilder.DropColumn(
                name: "loan_config_id",
                table: "loans");

            migrationBuilder.DropColumn(
                name: "total_installments",
                table: "loans");

            migrationBuilder.RenameTable(
                name: "payment_schedules",
                newName: "installments");

            migrationBuilder.RenameColumn(
                name: "total_to_pay",
                table: "loans",
                newName: "total_due");

            migrationBuilder.RenameColumn(
                name: "paid_amount",
                table: "installments",
                newName: "amount_paid");

            migrationBuilder.RenameIndex(
                name: "IX_payment_schedules_loan_id",
                table: "installments",
                newName: "IX_installments_loan_id");

            migrationBuilder.AlterTable(
                name: "installments",
                comment: "Cuotas o amortizaciones planificadas para el pago de un préstamo.",
                oldComment: "Cuotas o amortizaciones planificadas para el pago de un préstamo (cronograma de pagos).");

            migrationBuilder.AlterColumn<DateTime>(
                name: "start_date",
                table: "loans",
                type: "timestamp with time zone",
                nullable: false,
                comment: "Fecha de inicio del préstamo.",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldComment: "Fecha y hora de inicio del préstamo.");

            migrationBuilder.AlterColumn<decimal>(
                name: "interest_rate",
                table: "loans",
                type: "numeric(5,4)",
                precision: 5,
                scale: 4,
                nullable: false,
                comment: "Tasa de interés aplicada al préstamo en formato decimal (ej: 0.2000 para 20%).",
                oldClrType: typeof(decimal),
                oldType: "numeric(5,4)",
                oldPrecision: 5,
                oldScale: 4,
                oldComment: "Tasa de interés aplicada al préstamo en formato decimal (ej: 0.1890 para 18.90%).");

            migrationBuilder.AlterColumn<DateTime>(
                name: "due_date",
                table: "loans",
                type: "timestamp with time zone",
                nullable: false,
                comment: "Fecha límite de vencimiento del préstamo.",
                oldClrType: typeof(DateOnly),
                oldType: "date",
                oldComment: "Fecha de vencimiento final del préstamo (local de negocio).");

            migrationBuilder.AlterColumn<DateTime>(
                name: "due_date",
                table: "installments",
                type: "timestamp with time zone",
                nullable: false,
                comment: "Fecha límite de pago de esta cuota.",
                oldClrType: typeof(DateOnly),
                oldType: "date",
                oldComment: "Fecha límite de pago de esta cuota (local de negocio).");

            migrationBuilder.AddPrimaryKey(
                name: "PK_installments",
                table: "installments",
                column: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_installments_loans_loan_id",
                table: "installments",
                column: "loan_id",
                principalTable: "loans",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
