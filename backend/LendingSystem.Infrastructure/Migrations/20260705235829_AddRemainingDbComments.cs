using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LendingSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddRemainingDbComments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterTable(
                name: "rbac_routes",
                comment: "Almacena las rutas o páginas de la interfaz web permitidas según los permisos del usuario.");

            migrationBuilder.AlterTable(
                name: "rbac_role_permissions",
                comment: "Tabla intermedia de asociación de muchos a muchos entre roles y sus respectivos permisos granulares.");

            migrationBuilder.AlterTable(
                name: "rbac_role_assignments",
                comment: "Define la jerarquía o asignaciones entre roles de seguridad (permite herencia de roles).");

            migrationBuilder.AlterTable(
                name: "payments",
                comment: "Transacciones de pago realizadas por los clientes para amortizar sus cuotas.");

            migrationBuilder.AlterTable(
                name: "loans",
                comment: "Almacena los préstamos otorgados a los clientes.");

            migrationBuilder.AlterTable(
                name: "installments",
                comment: "Cuotas o amortizaciones planificadas para el pago de un préstamo.");

            migrationBuilder.AlterTable(
                name: "expenses",
                comment: "Registro de gastos operativos o viáticos reportados por los cobradores.");

            migrationBuilder.AlterTable(
                name: "customers",
                comment: "Almacena los clientes o prestatarios de la plataforma.");

            migrationBuilder.AlterTable(
                name: "collectors",
                comment: "Perfil operativo del cobrador en campo, enlazado a su cuenta de usuario.");

            migrationBuilder.AlterTable(
                name: "collector_app_credentials",
                comment: "Almacena las credenciales criptográficas de activación y vinculación de dispositivos para la APK móvil de los cobradores.");

            migrationBuilder.AlterTable(
                name: "cash_movements",
                comment: "Registro de movimientos de caja chica, transferencias de dinero o rendición de cuentas.");

            migrationBuilder.AlterTable(
                name: "app_versions",
                comment: "Historial y catálogo de versiones publicadas de la APK para control de actualizaciones obligatorias de la app móvil.");

            migrationBuilder.AlterColumn<Guid>(
                name: "permission_id",
                table: "rbac_routes",
                type: "uuid",
                nullable: false,
                comment: "Identificador del permiso requerido para poder acceder a esta ruta.",
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AlterColumn<string>(
                name: "path",
                table: "rbac_routes",
                type: "character varying(250)",
                maxLength: 250,
                nullable: false,
                comment: "Ruta URL de acceso en el frontend (ej: '/collectors/create').",
                oldClrType: typeof(string),
                oldType: "character varying(250)",
                oldMaxLength: 250);

            migrationBuilder.AlterColumn<string>(
                name: "name",
                table: "rbac_routes",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                comment: "Nombre amigable de la ruta que se mostrará en el menú de navegación.",
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<bool>(
                name: "is_landing",
                table: "rbac_routes",
                type: "boolean",
                nullable: false,
                comment: "Indica si es la página de inicio (Landing Page) por defecto para el rol.",
                oldClrType: typeof(bool),
                oldType: "boolean");

            migrationBuilder.AlterColumn<Guid>(
                name: "permission_id",
                table: "rbac_role_permissions",
                type: "uuid",
                nullable: false,
                comment: "Identificador del permiso granular asignado al rol.",
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AlterColumn<Guid>(
                name: "role_id",
                table: "rbac_role_permissions",
                type: "uuid",
                nullable: false,
                comment: "Identificador del rol de seguridad.",
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AlterColumn<Guid>(
                name: "target_role_id",
                table: "rbac_role_assignments",
                type: "uuid",
                nullable: false,
                comment: "Identificador del rol destino (rol heredado o de menor rango en la jerarquía).",
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AlterColumn<Guid>(
                name: "source_role_id",
                table: "rbac_role_assignments",
                type: "uuid",
                nullable: false,
                comment: "Identificador del rol origen (rol contenedor o de mayor rango en la jerarquía).",
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AlterColumn<Guid>(
                name: "tenant_id",
                table: "payments",
                type: "uuid",
                nullable: false,
                comment: "Identificador de la empresa (tenant).",
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AlterColumn<DateTime>(
                name: "paid_at",
                table: "payments",
                type: "timestamp with time zone",
                nullable: false,
                comment: "Fecha y hora exacta en la que se efectuó el pago.",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");

            migrationBuilder.AlterColumn<string>(
                name: "notes",
                table: "payments",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true,
                comment: "Comentarios u observaciones adicionales sobre el pago.",
                oldClrType: typeof(string),
                oldType: "character varying(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<double>(
                name: "longitude",
                table: "payments",
                type: "double precision",
                nullable: false,
                comment: "Coordenada de longitud del dispositivo al registrar el pago.",
                oldClrType: typeof(double),
                oldType: "double precision");

            migrationBuilder.AlterColumn<Guid>(
                name: "loan_id",
                table: "payments",
                type: "uuid",
                nullable: false,
                comment: "Identificador del préstamo asociado al pago.",
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AlterColumn<double>(
                name: "latitude",
                table: "payments",
                type: "double precision",
                nullable: false,
                comment: "Coordenada de latitud del dispositivo al registrar el pago.",
                oldClrType: typeof(double),
                oldType: "double precision");

            migrationBuilder.AlterColumn<Guid>(
                name: "collector_id",
                table: "payments",
                type: "uuid",
                nullable: false,
                comment: "Identificador del cobrador que recibió y registró el dinero.",
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AlterColumn<string>(
                name: "collection_address",
                table: "payments",
                type: "character varying(300)",
                maxLength: 300,
                nullable: true,
                comment: "Dirección física aproximada donde se recolectó el pago.",
                oldClrType: typeof(string),
                oldType: "character varying(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "amount_paid",
                table: "payments",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                comment: "Monto en efectivo pagado por el cliente.",
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)",
                oldPrecision: 18,
                oldScale: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "total_due",
                table: "loans",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                comment: "Monto total a pagar por el cliente (capital más intereses).",
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)",
                oldPrecision: 18,
                oldScale: 2);

            migrationBuilder.AlterColumn<int>(
                name: "term_in_days",
                table: "loans",
                type: "integer",
                nullable: false,
                comment: "Plazo total del préstamo expresado en días.",
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<Guid>(
                name: "tenant_id",
                table: "loans",
                type: "uuid",
                nullable: false,
                comment: "Identificador de la empresa (tenant) a la que pertenece el préstamo.",
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AlterColumn<string>(
                name: "status",
                table: "loans",
                type: "text",
                nullable: false,
                comment: "Estado actual del préstamo (ej: Pending, Active, Paid, Defaulted).",
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<DateTime>(
                name: "start_date",
                table: "loans",
                type: "timestamp with time zone",
                nullable: false,
                comment: "Fecha de inicio del préstamo.",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");

            migrationBuilder.AlterColumn<decimal>(
                name: "principal_amount",
                table: "loans",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                comment: "Monto principal prestado originalmente (capital sin intereses).",
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)",
                oldPrecision: 18,
                oldScale: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "outstanding_balance",
                table: "loans",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                comment: "Saldo pendiente por pagar actual del préstamo.",
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)",
                oldPrecision: 18,
                oldScale: 2);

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
                oldScale: 4);

            migrationBuilder.AlterColumn<DateTime>(
                name: "due_date",
                table: "loans",
                type: "timestamp with time zone",
                nullable: false,
                comment: "Fecha límite de vencimiento del préstamo.",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");

            migrationBuilder.AlterColumn<Guid>(
                name: "customer_id",
                table: "loans",
                type: "uuid",
                nullable: false,
                comment: "Identificador del cliente prestatario.",
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AlterColumn<Guid>(
                name: "collector_id",
                table: "loans",
                type: "uuid",
                nullable: false,
                comment: "Identificador del cobrador que creó y aprobó el préstamo.",
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AlterColumn<Guid>(
                name: "tenant_id",
                table: "installments",
                type: "uuid",
                nullable: false,
                comment: "Identificador de la empresa (tenant).",
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AlterColumn<string>(
                name: "status",
                table: "installments",
                type: "text",
                nullable: false,
                comment: "Estado actual de la cuota (ej: Pending, Paid, Overdue).",
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<DateTime>(
                name: "paid_at",
                table: "installments",
                type: "timestamp with time zone",
                nullable: true,
                comment: "Fecha y hora en la que se terminó de pagar esta cuota.",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "loan_id",
                table: "installments",
                type: "uuid",
                nullable: false,
                comment: "Identificador del préstamo al que pertenece esta cuota.",
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AlterColumn<int>(
                name: "installment_number",
                table: "installments",
                type: "integer",
                nullable: false,
                comment: "Número secuencial de la cuota (ej: 1, 2, 3, etc.).",
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<DateTime>(
                name: "due_date",
                table: "installments",
                type: "timestamp with time zone",
                nullable: false,
                comment: "Fecha límite de pago de esta cuota.",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");

            migrationBuilder.AlterColumn<decimal>(
                name: "amount_paid",
                table: "installments",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                comment: "Monto que ya ha sido pagado de esta cuota.",
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)",
                oldPrecision: 18,
                oldScale: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "amount",
                table: "installments",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                comment: "Monto total planificado a pagar en esta cuota.",
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)",
                oldPrecision: 18,
                oldScale: 2);

            migrationBuilder.AlterColumn<Guid>(
                name: "tenant_id",
                table: "expenses",
                type: "uuid",
                nullable: false,
                comment: "Identificador de la empresa (tenant).",
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AlterColumn<string>(
                name: "status",
                table: "expenses",
                type: "text",
                nullable: false,
                comment: "Estado actual de aprobación del gasto (ej: Pending, Approved, Rejected).",
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "receipt_photo_url",
                table: "expenses",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true,
                comment: "Enlace de la fotografía del comprobante de pago o boleta.",
                oldClrType: typeof(string),
                oldType: "character varying(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<double>(
                name: "longitude",
                table: "expenses",
                type: "double precision",
                nullable: false,
                comment: "Coordenada de longitud de la ubicación geográfica del gasto.",
                oldClrType: typeof(double),
                oldType: "double precision");

            migrationBuilder.AlterColumn<double>(
                name: "latitude",
                table: "expenses",
                type: "double precision",
                nullable: false,
                comment: "Coordenada de latitud de la ubicación geográfica del gasto.",
                oldClrType: typeof(double),
                oldType: "double precision");

            migrationBuilder.AlterColumn<DateTime>(
                name: "expense_date",
                table: "expenses",
                type: "timestamp with time zone",
                nullable: false,
                comment: "Fecha en la que se incurrió en el gasto.",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");

            migrationBuilder.AlterColumn<Guid>(
                name: "expense_category_id",
                table: "expenses",
                type: "uuid",
                nullable: false,
                comment: "Identificador del rubro o categoría de gasto.",
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AlterColumn<string>(
                name: "expense_address",
                table: "expenses",
                type: "character varying(300)",
                maxLength: 300,
                nullable: true,
                comment: "Dirección física donde se realizó la compra o consumo.",
                oldClrType: typeof(string),
                oldType: "character varying(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "description",
                table: "expenses",
                type: "character varying(300)",
                maxLength: 300,
                nullable: true,
                comment: "Detalle descriptivo del gasto realizado.",
                oldClrType: typeof(string),
                oldType: "character varying(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "collector_id",
                table: "expenses",
                type: "uuid",
                nullable: false,
                comment: "Identificador del cobrador que efectuó el gasto.",
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AlterColumn<Guid>(
                name: "approved_by_id",
                table: "expenses",
                type: "uuid",
                nullable: true,
                comment: "Identificador del administrador que evaluó el gasto.",
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "approved_at",
                table: "expenses",
                type: "timestamp with time zone",
                nullable: true,
                comment: "Fecha y hora de aprobación/rechazo.",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "amount",
                table: "expenses",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                comment: "Monto gastado.",
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)",
                oldPrecision: 18,
                oldScale: 2);

            migrationBuilder.AlterColumn<string>(
                name: "admin_comment",
                table: "expenses",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true,
                comment: "Observaciones o comentarios del administrador al evaluar el gasto.",
                oldClrType: typeof(string),
                oldType: "character varying(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "tenant_id",
                table: "customers",
                type: "uuid",
                nullable: false,
                comment: "Identificador de la empresa (tenant) a la que pertenece el cliente.",
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AlterColumn<string>(
                name: "phone_number",
                table: "customers",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                comment: "Número telefónico de contacto del cliente.",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "national_id",
                table: "customers",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                comment: "Documento nacional de identidad oficial del cliente (DNI, Cédula, RFC, etc.).",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "name",
                table: "customers",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                comment: "Nombre completo o razón social del cliente.",
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<double>(
                name: "longitude",
                table: "customers",
                type: "double precision",
                nullable: true,
                comment: "Coordenada de longitud de la ubicación geográfica del cliente.",
                oldClrType: typeof(double),
                oldType: "double precision",
                oldNullable: true);

            migrationBuilder.AlterColumn<double>(
                name: "latitude",
                table: "customers",
                type: "double precision",
                nullable: true,
                comment: "Coordenada de latitud de la ubicación geográfica del cliente.",
                oldClrType: typeof(double),
                oldType: "double precision",
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "is_active",
                table: "customers",
                type: "boolean",
                nullable: false,
                comment: "Indica si la cuenta del cliente está activa y apta para recibir préstamos.",
                oldClrType: typeof(bool),
                oldType: "boolean");

            migrationBuilder.AlterColumn<string>(
                name: "business_name",
                table: "customers",
                type: "character varying(150)",
                maxLength: 150,
                nullable: true,
                comment: "Nombre del negocio o actividad comercial del cliente (opcional).",
                oldClrType: typeof(string),
                oldType: "character varying(150)",
                oldMaxLength: 150,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "address",
                table: "customers",
                type: "character varying(300)",
                maxLength: 300,
                nullable: false,
                comment: "Dirección domiciliaria física o ubicación del cliente.",
                oldClrType: typeof(string),
                oldType: "character varying(300)",
                oldMaxLength: 300);

            migrationBuilder.AlterColumn<Guid>(
                name: "user_id",
                table: "collectors",
                type: "uuid",
                nullable: false,
                comment: "Identificador de la cuenta de usuario global vinculada (relación 1:1).",
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AlterColumn<Guid>(
                name: "tenant_id",
                table: "collectors",
                type: "uuid",
                nullable: false,
                comment: "Identificador de la empresa (tenant) a la que pertenece el cobrador.",
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AlterColumn<string>(
                name: "phone_number",
                table: "collectors",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                comment: "Número de teléfono móvil del cobrador.",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<bool>(
                name: "is_active",
                table: "collectors",
                type: "boolean",
                nullable: false,
                comment: "Indica si el cobrador está activo y habilitado para operar en campo.",
                oldClrType: typeof(bool),
                oldType: "boolean");

            migrationBuilder.AlterColumn<Guid>(
                name: "user_id",
                table: "collector_app_credentials",
                type: "uuid",
                nullable: false,
                comment: "Identificador de la cuenta de usuario vinculada al cobrador.",
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AlterColumn<DateTime>(
                name: "updated_at",
                table: "collector_app_credentials",
                type: "timestamp with time zone",
                nullable: true,
                comment: "Fecha de última actualización del registro.",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "tenant_id",
                table: "collector_app_credentials",
                type: "uuid",
                nullable: false,
                comment: "Identificador de la empresa (tenant) a la que pertenece el cobrador.",
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AlterColumn<string>(
                name: "status",
                table: "collector_app_credentials",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                comment: "Estado operativo de la credencial (ej: Active, Revoked, Rotated).",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "rotation_reason",
                table: "collector_app_credentials",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                comment: "Motivo explicativo por el cual se revocó o rotó la credencial.",
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "revoked_by_user_id",
                table: "collector_app_credentials",
                type: "uuid",
                nullable: true,
                comment: "Identificador del usuario administrador que revocó o rotó la credencial.",
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "revoked_at",
                table: "collector_app_credentials",
                type: "timestamp with time zone",
                nullable: true,
                comment: "Fecha y hora exacta en la que se revocó o inactivó esta credencial.",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "platform",
                table: "collector_app_credentials",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                comment: "Plataforma o sistema operativo del dispositivo móvil (ej: Android, iOS).",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "last_version_check_at",
                table: "collector_app_credentials",
                type: "timestamp with time zone",
                nullable: true,
                comment: "Fecha del último control de versión o actualización que realizó el dispositivo móvil.",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "last_used_at",
                table: "collector_app_credentials",
                type: "timestamp with time zone",
                nullable: true,
                comment: "Fecha y hora del último inicio de sesión de la APK usando esta credencial.",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "installation_id",
                table: "collector_app_credentials",
                type: "uuid",
                nullable: true,
                comment: "Identificador único persistente de instalación de la aplicación en el dispositivo móvil (Device Binding).",
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "expires_at",
                table: "collector_app_credentials",
                type: "timestamp with time zone",
                nullable: true,
                comment: "Fecha límite opcional de expiración para la validez de la credencial.",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "device_name",
                table: "collector_app_credentials",
                type: "character varying(150)",
                maxLength: 150,
                nullable: true,
                comment: "Nombre amigable o de hardware del teléfono móvil (ej: 'Samsung Galaxy A54').",
                oldClrType: typeof(string),
                oldType: "character varying(150)",
                oldMaxLength: 150,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "device_model",
                table: "collector_app_credentials",
                type: "character varying(80)",
                maxLength: 80,
                nullable: true,
                comment: "Modelo comercial de hardware del teléfono móvil (ej: 'SM-M346B').",
                oldClrType: typeof(string),
                oldType: "character varying(80)",
                oldMaxLength: 80,
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "credential_version",
                table: "collector_app_credentials",
                type: "integer",
                nullable: false,
                defaultValue: 1,
                comment: "Versión secuencial del par de llaves del cobrador (se incrementa al rotar).",
                oldClrType: typeof(int),
                oldType: "integer",
                oldDefaultValue: 1);

            migrationBuilder.AlterColumn<string>(
                name: "credential_prefix",
                table: "collector_app_credentials",
                type: "character varying(16)",
                maxLength: 16,
                nullable: false,
                comment: "Prefijo legible de la credencial (primeros 16 caracteres) utilizado para identificación y auditoría visual.",
                oldClrType: typeof(string),
                oldType: "character varying(16)",
                oldMaxLength: 16);

            migrationBuilder.AlterColumn<string>(
                name: "credential_hash",
                table: "collector_app_credentials",
                type: "character varying(256)",
                maxLength: 256,
                nullable: false,
                comment: "Hash unidireccional HMAC-SHA256 del token plano para validación de acceso segura.",
                oldClrType: typeof(string),
                oldType: "character varying(256)",
                oldMaxLength: 256);

            migrationBuilder.AlterColumn<Guid>(
                name: "created_by_user_id",
                table: "collector_app_credentials",
                type: "uuid",
                nullable: true,
                comment: "Identificador del usuario administrador que aprovisionó la credencial.",
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "created_at",
                table: "collector_app_credentials",
                type: "timestamp with time zone",
                nullable: false,
                comment: "Fecha y hora de creación de la credencial.",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");

            migrationBuilder.AlterColumn<Guid>(
                name: "collector_id",
                table: "collector_app_credentials",
                type: "uuid",
                nullable: false,
                comment: "Identificador único del cobrador al que pertenece la credencial.",
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AlterColumn<string>(
                name: "app_version",
                table: "collector_app_credentials",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true,
                comment: "Versión visible semántica de la APK instalada (ej: '1.2.3').",
                oldClrType: typeof(string),
                oldType: "character varying(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "app_build_number",
                table: "collector_app_credentials",
                type: "integer",
                nullable: true,
                comment: "Número de compilación interna de la APK que reportó el dispositivo móvil.",
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "id",
                table: "collector_app_credentials",
                type: "uuid",
                nullable: false,
                comment: "Identificador único del registro de credencial.",
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AlterColumn<string>(
                name: "type",
                table: "cash_movements",
                type: "text",
                nullable: false,
                comment: "Tipo de movimiento (ej: CashIn, CashOut).",
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<DateTime>(
                name: "timestamp",
                table: "cash_movements",
                type: "timestamp with time zone",
                nullable: false,
                comment: "Fecha y hora del movimiento de efectivo.",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");

            migrationBuilder.AlterColumn<Guid>(
                name: "tenant_id",
                table: "cash_movements",
                type: "uuid",
                nullable: false,
                comment: "Identificador de la empresa (tenant).",
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AlterColumn<string>(
                name: "description",
                table: "cash_movements",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                comment: "Explicación o detalle del propósito del movimiento.",
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<Guid>(
                name: "collector_id",
                table: "cash_movements",
                type: "uuid",
                nullable: false,
                comment: "Identificador del cobrador involucrado en el movimiento.",
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AlterColumn<Guid>(
                name: "authorized_by_id",
                table: "cash_movements",
                type: "uuid",
                nullable: true,
                comment: "Identificador del administrador que autorizó la transacción.",
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "amount",
                table: "cash_movements",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                comment: "Monto total del dinero movilizado.",
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)",
                oldPrecision: 18,
                oldScale: 2);

            migrationBuilder.AlterColumn<string>(
                name: "version",
                table: "app_versions",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                comment: "Versión semántica pública de la aplicación (ej: '1.4.2').",
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<DateTime>(
                name: "updated_at",
                table: "app_versions",
                type: "timestamp with time zone",
                nullable: true,
                comment: "Fecha de última actualización del registro.",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "published_at",
                table: "app_versions",
                type: "timestamp with time zone",
                nullable: true,
                comment: "Fecha y hora exacta en la que se publicó esta versión.",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "platform",
                table: "app_versions",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                comment: "Sistema operativo móvil al que pertenece la versión (Android, iOS).",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<bool>(
                name: "is_required",
                table: "app_versions",
                type: "boolean",
                nullable: false,
                comment: "Indica si esta versión es obligatoria (fuerza la actualización en el dispositivo del cobrador).",
                oldClrType: typeof(bool),
                oldType: "boolean");

            migrationBuilder.AlterColumn<bool>(
                name: "is_active",
                table: "app_versions",
                type: "boolean",
                nullable: false,
                comment: "Indica si la versión se encuentra disponible para su distribución y uso.",
                oldClrType: typeof(bool),
                oldType: "boolean");

            migrationBuilder.AlterColumn<string>(
                name: "file_hash",
                table: "app_versions",
                type: "character varying(256)",
                maxLength: 256,
                nullable: false,
                comment: "Firma checksum SHA256 del archivo de la APK para validar integridad y evitar suplantación.",
                oldClrType: typeof(string),
                oldType: "character varying(256)",
                oldMaxLength: 256);

            migrationBuilder.AlterColumn<string>(
                name: "download_url",
                table: "app_versions",
                type: "text",
                nullable: false,
                comment: "Ruta de descarga directa o almacenamiento en la nube del archivo APK.",
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<Guid>(
                name: "created_by_user_id",
                table: "app_versions",
                type: "uuid",
                nullable: true,
                comment: "Identificador del usuario administrador que registró y publicó la versión.",
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "created_at",
                table: "app_versions",
                type: "timestamp with time zone",
                nullable: false,
                comment: "Fecha de creación del registro.",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");

            migrationBuilder.AlterColumn<string>(
                name: "changelog",
                table: "app_versions",
                type: "text",
                nullable: false,
                comment: "Notas de lanzamiento o lista detallada de cambios introducidos en la versión.",
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<int>(
                name: "build_number",
                table: "app_versions",
                type: "integer",
                nullable: false,
                comment: "Número secuencial correlativo de la compilación interna de la APK.",
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<Guid>(
                name: "id",
                table: "app_versions",
                type: "uuid",
                nullable: false,
                comment: "Identificador único del registro de versión de la aplicación.",
                oldClrType: typeof(Guid),
                oldType: "uuid");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterTable(
                name: "rbac_routes",
                oldComment: "Almacena las rutas o páginas de la interfaz web permitidas según los permisos del usuario.");

            migrationBuilder.AlterTable(
                name: "rbac_role_permissions",
                oldComment: "Tabla intermedia de asociación de muchos a muchos entre roles y sus respectivos permisos granulares.");

            migrationBuilder.AlterTable(
                name: "rbac_role_assignments",
                oldComment: "Define la jerarquía o asignaciones entre roles de seguridad (permite herencia de roles).");

            migrationBuilder.AlterTable(
                name: "payments",
                oldComment: "Transacciones de pago realizadas por los clientes para amortizar sus cuotas.");

            migrationBuilder.AlterTable(
                name: "loans",
                oldComment: "Almacena los préstamos otorgados a los clientes.");

            migrationBuilder.AlterTable(
                name: "installments",
                oldComment: "Cuotas o amortizaciones planificadas para el pago de un préstamo.");

            migrationBuilder.AlterTable(
                name: "expenses",
                oldComment: "Registro de gastos operativos o viáticos reportados por los cobradores.");

            migrationBuilder.AlterTable(
                name: "customers",
                oldComment: "Almacena los clientes o prestatarios de la plataforma.");

            migrationBuilder.AlterTable(
                name: "collectors",
                oldComment: "Perfil operativo del cobrador en campo, enlazado a su cuenta de usuario.");

            migrationBuilder.AlterTable(
                name: "collector_app_credentials",
                oldComment: "Almacena las credenciales criptográficas de activación y vinculación de dispositivos para la APK móvil de los cobradores.");

            migrationBuilder.AlterTable(
                name: "cash_movements",
                oldComment: "Registro de movimientos de caja chica, transferencias de dinero o rendición de cuentas.");

            migrationBuilder.AlterTable(
                name: "app_versions",
                oldComment: "Historial y catálogo de versiones publicadas de la APK para control de actualizaciones obligatorias de la app móvil.");

            migrationBuilder.AlterColumn<Guid>(
                name: "permission_id",
                table: "rbac_routes",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldComment: "Identificador del permiso requerido para poder acceder a esta ruta.");

            migrationBuilder.AlterColumn<string>(
                name: "path",
                table: "rbac_routes",
                type: "character varying(250)",
                maxLength: 250,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(250)",
                oldMaxLength: 250,
                oldComment: "Ruta URL de acceso en el frontend (ej: '/collectors/create').");

            migrationBuilder.AlterColumn<string>(
                name: "name",
                table: "rbac_routes",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldComment: "Nombre amigable de la ruta que se mostrará en el menú de navegación.");

            migrationBuilder.AlterColumn<bool>(
                name: "is_landing",
                table: "rbac_routes",
                type: "boolean",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "boolean",
                oldComment: "Indica si es la página de inicio (Landing Page) por defecto para el rol.");

            migrationBuilder.AlterColumn<Guid>(
                name: "permission_id",
                table: "rbac_role_permissions",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldComment: "Identificador del permiso granular asignado al rol.");

            migrationBuilder.AlterColumn<Guid>(
                name: "role_id",
                table: "rbac_role_permissions",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldComment: "Identificador del rol de seguridad.");

            migrationBuilder.AlterColumn<Guid>(
                name: "target_role_id",
                table: "rbac_role_assignments",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldComment: "Identificador del rol destino (rol heredado o de menor rango en la jerarquía).");

            migrationBuilder.AlterColumn<Guid>(
                name: "source_role_id",
                table: "rbac_role_assignments",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldComment: "Identificador del rol origen (rol contenedor o de mayor rango en la jerarquía).");

            migrationBuilder.AlterColumn<Guid>(
                name: "tenant_id",
                table: "payments",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldComment: "Identificador de la empresa (tenant).");

            migrationBuilder.AlterColumn<DateTime>(
                name: "paid_at",
                table: "payments",
                type: "timestamp with time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldComment: "Fecha y hora exacta en la que se efectuó el pago.");

            migrationBuilder.AlterColumn<string>(
                name: "notes",
                table: "payments",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(500)",
                oldMaxLength: 500,
                oldNullable: true,
                oldComment: "Comentarios u observaciones adicionales sobre el pago.");

            migrationBuilder.AlterColumn<double>(
                name: "longitude",
                table: "payments",
                type: "double precision",
                nullable: false,
                oldClrType: typeof(double),
                oldType: "double precision",
                oldComment: "Coordenada de longitud del dispositivo al registrar el pago.");

            migrationBuilder.AlterColumn<Guid>(
                name: "loan_id",
                table: "payments",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldComment: "Identificador del préstamo asociado al pago.");

            migrationBuilder.AlterColumn<double>(
                name: "latitude",
                table: "payments",
                type: "double precision",
                nullable: false,
                oldClrType: typeof(double),
                oldType: "double precision",
                oldComment: "Coordenada de latitud del dispositivo al registrar el pago.");

            migrationBuilder.AlterColumn<Guid>(
                name: "collector_id",
                table: "payments",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldComment: "Identificador del cobrador que recibió y registró el dinero.");

            migrationBuilder.AlterColumn<string>(
                name: "collection_address",
                table: "payments",
                type: "character varying(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(300)",
                oldMaxLength: 300,
                oldNullable: true,
                oldComment: "Dirección física aproximada donde se recolectó el pago.");

            migrationBuilder.AlterColumn<decimal>(
                name: "amount_paid",
                table: "payments",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)",
                oldPrecision: 18,
                oldScale: 2,
                oldComment: "Monto en efectivo pagado por el cliente.");

            migrationBuilder.AlterColumn<decimal>(
                name: "total_due",
                table: "loans",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)",
                oldPrecision: 18,
                oldScale: 2,
                oldComment: "Monto total a pagar por el cliente (capital más intereses).");

            migrationBuilder.AlterColumn<int>(
                name: "term_in_days",
                table: "loans",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldComment: "Plazo total del préstamo expresado en días.");

            migrationBuilder.AlterColumn<Guid>(
                name: "tenant_id",
                table: "loans",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldComment: "Identificador de la empresa (tenant) a la que pertenece el préstamo.");

            migrationBuilder.AlterColumn<string>(
                name: "status",
                table: "loans",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text",
                oldComment: "Estado actual del préstamo (ej: Pending, Active, Paid, Defaulted).");

            migrationBuilder.AlterColumn<DateTime>(
                name: "start_date",
                table: "loans",
                type: "timestamp with time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldComment: "Fecha de inicio del préstamo.");

            migrationBuilder.AlterColumn<decimal>(
                name: "principal_amount",
                table: "loans",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)",
                oldPrecision: 18,
                oldScale: 2,
                oldComment: "Monto principal prestado originalmente (capital sin intereses).");

            migrationBuilder.AlterColumn<decimal>(
                name: "outstanding_balance",
                table: "loans",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)",
                oldPrecision: 18,
                oldScale: 2,
                oldComment: "Saldo pendiente por pagar actual del préstamo.");

            migrationBuilder.AlterColumn<decimal>(
                name: "interest_rate",
                table: "loans",
                type: "numeric(5,4)",
                precision: 5,
                scale: 4,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(5,4)",
                oldPrecision: 5,
                oldScale: 4,
                oldComment: "Tasa de interés aplicada al préstamo en formato decimal (ej: 0.2000 para 20%).");

            migrationBuilder.AlterColumn<DateTime>(
                name: "due_date",
                table: "loans",
                type: "timestamp with time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldComment: "Fecha límite de vencimiento del préstamo.");

            migrationBuilder.AlterColumn<Guid>(
                name: "customer_id",
                table: "loans",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldComment: "Identificador del cliente prestatario.");

            migrationBuilder.AlterColumn<Guid>(
                name: "collector_id",
                table: "loans",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldComment: "Identificador del cobrador que creó y aprobó el préstamo.");

            migrationBuilder.AlterColumn<Guid>(
                name: "tenant_id",
                table: "installments",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldComment: "Identificador de la empresa (tenant).");

            migrationBuilder.AlterColumn<string>(
                name: "status",
                table: "installments",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text",
                oldComment: "Estado actual de la cuota (ej: Pending, Paid, Overdue).");

            migrationBuilder.AlterColumn<DateTime>(
                name: "paid_at",
                table: "installments",
                type: "timestamp with time zone",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldNullable: true,
                oldComment: "Fecha y hora en la que se terminó de pagar esta cuota.");

            migrationBuilder.AlterColumn<Guid>(
                name: "loan_id",
                table: "installments",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldComment: "Identificador del préstamo al que pertenece esta cuota.");

            migrationBuilder.AlterColumn<int>(
                name: "installment_number",
                table: "installments",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldComment: "Número secuencial de la cuota (ej: 1, 2, 3, etc.).");

            migrationBuilder.AlterColumn<DateTime>(
                name: "due_date",
                table: "installments",
                type: "timestamp with time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldComment: "Fecha límite de pago de esta cuota.");

            migrationBuilder.AlterColumn<decimal>(
                name: "amount_paid",
                table: "installments",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)",
                oldPrecision: 18,
                oldScale: 2,
                oldComment: "Monto que ya ha sido pagado de esta cuota.");

            migrationBuilder.AlterColumn<decimal>(
                name: "amount",
                table: "installments",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)",
                oldPrecision: 18,
                oldScale: 2,
                oldComment: "Monto total planificado a pagar en esta cuota.");

            migrationBuilder.AlterColumn<Guid>(
                name: "tenant_id",
                table: "expenses",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldComment: "Identificador de la empresa (tenant).");

            migrationBuilder.AlterColumn<string>(
                name: "status",
                table: "expenses",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text",
                oldComment: "Estado actual de aprobación del gasto (ej: Pending, Approved, Rejected).");

            migrationBuilder.AlterColumn<string>(
                name: "receipt_photo_url",
                table: "expenses",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(500)",
                oldMaxLength: 500,
                oldNullable: true,
                oldComment: "Enlace de la fotografía del comprobante de pago o boleta.");

            migrationBuilder.AlterColumn<double>(
                name: "longitude",
                table: "expenses",
                type: "double precision",
                nullable: false,
                oldClrType: typeof(double),
                oldType: "double precision",
                oldComment: "Coordenada de longitud de la ubicación geográfica del gasto.");

            migrationBuilder.AlterColumn<double>(
                name: "latitude",
                table: "expenses",
                type: "double precision",
                nullable: false,
                oldClrType: typeof(double),
                oldType: "double precision",
                oldComment: "Coordenada de latitud de la ubicación geográfica del gasto.");

            migrationBuilder.AlterColumn<DateTime>(
                name: "expense_date",
                table: "expenses",
                type: "timestamp with time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldComment: "Fecha en la que se incurrió en el gasto.");

            migrationBuilder.AlterColumn<Guid>(
                name: "expense_category_id",
                table: "expenses",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldComment: "Identificador del rubro o categoría de gasto.");

            migrationBuilder.AlterColumn<string>(
                name: "expense_address",
                table: "expenses",
                type: "character varying(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(300)",
                oldMaxLength: 300,
                oldNullable: true,
                oldComment: "Dirección física donde se realizó la compra o consumo.");

            migrationBuilder.AlterColumn<string>(
                name: "description",
                table: "expenses",
                type: "character varying(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(300)",
                oldMaxLength: 300,
                oldNullable: true,
                oldComment: "Detalle descriptivo del gasto realizado.");

            migrationBuilder.AlterColumn<Guid>(
                name: "collector_id",
                table: "expenses",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldComment: "Identificador del cobrador que efectuó el gasto.");

            migrationBuilder.AlterColumn<Guid>(
                name: "approved_by_id",
                table: "expenses",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true,
                oldComment: "Identificador del administrador que evaluó el gasto.");

            migrationBuilder.AlterColumn<DateTime>(
                name: "approved_at",
                table: "expenses",
                type: "timestamp with time zone",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldNullable: true,
                oldComment: "Fecha y hora de aprobación/rechazo.");

            migrationBuilder.AlterColumn<decimal>(
                name: "amount",
                table: "expenses",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)",
                oldPrecision: 18,
                oldScale: 2,
                oldComment: "Monto gastado.");

            migrationBuilder.AlterColumn<string>(
                name: "admin_comment",
                table: "expenses",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(500)",
                oldMaxLength: 500,
                oldNullable: true,
                oldComment: "Observaciones o comentarios del administrador al evaluar el gasto.");

            migrationBuilder.AlterColumn<Guid>(
                name: "tenant_id",
                table: "customers",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldComment: "Identificador de la empresa (tenant) a la que pertenece el cliente.");

            migrationBuilder.AlterColumn<string>(
                name: "phone_number",
                table: "customers",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldComment: "Número telefónico de contacto del cliente.");

            migrationBuilder.AlterColumn<string>(
                name: "national_id",
                table: "customers",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldComment: "Documento nacional de identidad oficial del cliente (DNI, Cédula, RFC, etc.).");

            migrationBuilder.AlterColumn<string>(
                name: "name",
                table: "customers",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200,
                oldComment: "Nombre completo o razón social del cliente.");

            migrationBuilder.AlterColumn<double>(
                name: "longitude",
                table: "customers",
                type: "double precision",
                nullable: true,
                oldClrType: typeof(double),
                oldType: "double precision",
                oldNullable: true,
                oldComment: "Coordenada de longitud de la ubicación geográfica del cliente.");

            migrationBuilder.AlterColumn<double>(
                name: "latitude",
                table: "customers",
                type: "double precision",
                nullable: true,
                oldClrType: typeof(double),
                oldType: "double precision",
                oldNullable: true,
                oldComment: "Coordenada de latitud de la ubicación geográfica del cliente.");

            migrationBuilder.AlterColumn<bool>(
                name: "is_active",
                table: "customers",
                type: "boolean",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "boolean",
                oldComment: "Indica si la cuenta del cliente está activa y apta para recibir préstamos.");

            migrationBuilder.AlterColumn<string>(
                name: "business_name",
                table: "customers",
                type: "character varying(150)",
                maxLength: 150,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(150)",
                oldMaxLength: 150,
                oldNullable: true,
                oldComment: "Nombre del negocio o actividad comercial del cliente (opcional).");

            migrationBuilder.AlterColumn<string>(
                name: "address",
                table: "customers",
                type: "character varying(300)",
                maxLength: 300,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(300)",
                oldMaxLength: 300,
                oldComment: "Dirección domiciliaria física o ubicación del cliente.");

            migrationBuilder.AlterColumn<Guid>(
                name: "user_id",
                table: "collectors",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldComment: "Identificador de la cuenta de usuario global vinculada (relación 1:1).");

            migrationBuilder.AlterColumn<Guid>(
                name: "tenant_id",
                table: "collectors",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldComment: "Identificador de la empresa (tenant) a la que pertenece el cobrador.");

            migrationBuilder.AlterColumn<string>(
                name: "phone_number",
                table: "collectors",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldComment: "Número de teléfono móvil del cobrador.");

            migrationBuilder.AlterColumn<bool>(
                name: "is_active",
                table: "collectors",
                type: "boolean",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "boolean",
                oldComment: "Indica si el cobrador está activo y habilitado para operar en campo.");

            migrationBuilder.AlterColumn<Guid>(
                name: "user_id",
                table: "collector_app_credentials",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldComment: "Identificador de la cuenta de usuario vinculada al cobrador.");

            migrationBuilder.AlterColumn<DateTime>(
                name: "updated_at",
                table: "collector_app_credentials",
                type: "timestamp with time zone",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldNullable: true,
                oldComment: "Fecha de última actualización del registro.");

            migrationBuilder.AlterColumn<Guid>(
                name: "tenant_id",
                table: "collector_app_credentials",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldComment: "Identificador de la empresa (tenant) a la que pertenece el cobrador.");

            migrationBuilder.AlterColumn<string>(
                name: "status",
                table: "collector_app_credentials",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldComment: "Estado operativo de la credencial (ej: Active, Revoked, Rotated).");

            migrationBuilder.AlterColumn<string>(
                name: "rotation_reason",
                table: "collector_app_credentials",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldNullable: true,
                oldComment: "Motivo explicativo por el cual se revocó o rotó la credencial.");

            migrationBuilder.AlterColumn<Guid>(
                name: "revoked_by_user_id",
                table: "collector_app_credentials",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true,
                oldComment: "Identificador del usuario administrador que revocó o rotó la credencial.");

            migrationBuilder.AlterColumn<DateTime>(
                name: "revoked_at",
                table: "collector_app_credentials",
                type: "timestamp with time zone",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldNullable: true,
                oldComment: "Fecha y hora exacta en la que se revocó o inactivó esta credencial.");

            migrationBuilder.AlterColumn<string>(
                name: "platform",
                table: "collector_app_credentials",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldNullable: true,
                oldComment: "Plataforma o sistema operativo del dispositivo móvil (ej: Android, iOS).");

            migrationBuilder.AlterColumn<DateTime>(
                name: "last_version_check_at",
                table: "collector_app_credentials",
                type: "timestamp with time zone",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldNullable: true,
                oldComment: "Fecha del último control de versión o actualización que realizó el dispositivo móvil.");

            migrationBuilder.AlterColumn<DateTime>(
                name: "last_used_at",
                table: "collector_app_credentials",
                type: "timestamp with time zone",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldNullable: true,
                oldComment: "Fecha y hora del último inicio de sesión de la APK usando esta credencial.");

            migrationBuilder.AlterColumn<Guid>(
                name: "installation_id",
                table: "collector_app_credentials",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true,
                oldComment: "Identificador único persistente de instalación de la aplicación en el dispositivo móvil (Device Binding).");

            migrationBuilder.AlterColumn<DateTime>(
                name: "expires_at",
                table: "collector_app_credentials",
                type: "timestamp with time zone",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldNullable: true,
                oldComment: "Fecha límite opcional de expiración para la validez de la credencial.");

            migrationBuilder.AlterColumn<string>(
                name: "device_name",
                table: "collector_app_credentials",
                type: "character varying(150)",
                maxLength: 150,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(150)",
                oldMaxLength: 150,
                oldNullable: true,
                oldComment: "Nombre amigable o de hardware del teléfono móvil (ej: 'Samsung Galaxy A54').");

            migrationBuilder.AlterColumn<string>(
                name: "device_model",
                table: "collector_app_credentials",
                type: "character varying(80)",
                maxLength: 80,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(80)",
                oldMaxLength: 80,
                oldNullable: true,
                oldComment: "Modelo comercial de hardware del teléfono móvil (ej: 'SM-M346B').");

            migrationBuilder.AlterColumn<int>(
                name: "credential_version",
                table: "collector_app_credentials",
                type: "integer",
                nullable: false,
                defaultValue: 1,
                oldClrType: typeof(int),
                oldType: "integer",
                oldDefaultValue: 1,
                oldComment: "Versión secuencial del par de llaves del cobrador (se incrementa al rotar).");

            migrationBuilder.AlterColumn<string>(
                name: "credential_prefix",
                table: "collector_app_credentials",
                type: "character varying(16)",
                maxLength: 16,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(16)",
                oldMaxLength: 16,
                oldComment: "Prefijo legible de la credencial (primeros 16 caracteres) utilizado para identificación y auditoría visual.");

            migrationBuilder.AlterColumn<string>(
                name: "credential_hash",
                table: "collector_app_credentials",
                type: "character varying(256)",
                maxLength: 256,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(256)",
                oldMaxLength: 256,
                oldComment: "Hash unidireccional HMAC-SHA256 del token plano para validación de acceso segura.");

            migrationBuilder.AlterColumn<Guid>(
                name: "created_by_user_id",
                table: "collector_app_credentials",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true,
                oldComment: "Identificador del usuario administrador que aprovisionó la credencial.");

            migrationBuilder.AlterColumn<DateTime>(
                name: "created_at",
                table: "collector_app_credentials",
                type: "timestamp with time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldComment: "Fecha y hora de creación de la credencial.");

            migrationBuilder.AlterColumn<Guid>(
                name: "collector_id",
                table: "collector_app_credentials",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldComment: "Identificador único del cobrador al que pertenece la credencial.");

            migrationBuilder.AlterColumn<string>(
                name: "app_version",
                table: "collector_app_credentials",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(30)",
                oldMaxLength: 30,
                oldNullable: true,
                oldComment: "Versión visible semántica de la APK instalada (ej: '1.2.3').");

            migrationBuilder.AlterColumn<int>(
                name: "app_build_number",
                table: "collector_app_credentials",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true,
                oldComment: "Número de compilación interna de la APK que reportó el dispositivo móvil.");

            migrationBuilder.AlterColumn<Guid>(
                name: "id",
                table: "collector_app_credentials",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldComment: "Identificador único del registro de credencial.");

            migrationBuilder.AlterColumn<string>(
                name: "type",
                table: "cash_movements",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text",
                oldComment: "Tipo de movimiento (ej: CashIn, CashOut).");

            migrationBuilder.AlterColumn<DateTime>(
                name: "timestamp",
                table: "cash_movements",
                type: "timestamp with time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldComment: "Fecha y hora del movimiento de efectivo.");

            migrationBuilder.AlterColumn<Guid>(
                name: "tenant_id",
                table: "cash_movements",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldComment: "Identificador de la empresa (tenant).");

            migrationBuilder.AlterColumn<string>(
                name: "description",
                table: "cash_movements",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200,
                oldComment: "Explicación o detalle del propósito del movimiento.");

            migrationBuilder.AlterColumn<Guid>(
                name: "collector_id",
                table: "cash_movements",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldComment: "Identificador del cobrador involucrado en el movimiento.");

            migrationBuilder.AlterColumn<Guid>(
                name: "authorized_by_id",
                table: "cash_movements",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true,
                oldComment: "Identificador del administrador que autorizó la transacción.");

            migrationBuilder.AlterColumn<decimal>(
                name: "amount",
                table: "cash_movements",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)",
                oldPrecision: 18,
                oldScale: 2,
                oldComment: "Monto total del dinero movilizado.");

            migrationBuilder.AlterColumn<string>(
                name: "version",
                table: "app_versions",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldComment: "Versión semántica pública de la aplicación (ej: '1.4.2').");

            migrationBuilder.AlterColumn<DateTime>(
                name: "updated_at",
                table: "app_versions",
                type: "timestamp with time zone",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldNullable: true,
                oldComment: "Fecha de última actualización del registro.");

            migrationBuilder.AlterColumn<DateTime>(
                name: "published_at",
                table: "app_versions",
                type: "timestamp with time zone",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldNullable: true,
                oldComment: "Fecha y hora exacta en la que se publicó esta versión.");

            migrationBuilder.AlterColumn<string>(
                name: "platform",
                table: "app_versions",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldComment: "Sistema operativo móvil al que pertenece la versión (Android, iOS).");

            migrationBuilder.AlterColumn<bool>(
                name: "is_required",
                table: "app_versions",
                type: "boolean",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "boolean",
                oldComment: "Indica si esta versión es obligatoria (fuerza la actualización en el dispositivo del cobrador).");

            migrationBuilder.AlterColumn<bool>(
                name: "is_active",
                table: "app_versions",
                type: "boolean",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "boolean",
                oldComment: "Indica si la versión se encuentra disponible para su distribución y uso.");

            migrationBuilder.AlterColumn<string>(
                name: "file_hash",
                table: "app_versions",
                type: "character varying(256)",
                maxLength: 256,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(256)",
                oldMaxLength: 256,
                oldComment: "Firma checksum SHA256 del archivo de la APK para validar integridad y evitar suplantación.");

            migrationBuilder.AlterColumn<string>(
                name: "download_url",
                table: "app_versions",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text",
                oldComment: "Ruta de descarga directa o almacenamiento en la nube del archivo APK.");

            migrationBuilder.AlterColumn<Guid>(
                name: "created_by_user_id",
                table: "app_versions",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true,
                oldComment: "Identificador del usuario administrador que registró y publicó la versión.");

            migrationBuilder.AlterColumn<DateTime>(
                name: "created_at",
                table: "app_versions",
                type: "timestamp with time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldComment: "Fecha de creación del registro.");

            migrationBuilder.AlterColumn<string>(
                name: "changelog",
                table: "app_versions",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text",
                oldComment: "Notas de lanzamiento o lista detallada de cambios introducidos en la versión.");

            migrationBuilder.AlterColumn<int>(
                name: "build_number",
                table: "app_versions",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldComment: "Número secuencial correlativo de la compilación interna de la APK.");

            migrationBuilder.AlterColumn<Guid>(
                name: "id",
                table: "app_versions",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldComment: "Identificador único del registro de versión de la aplicación.");
        }
    }
}
