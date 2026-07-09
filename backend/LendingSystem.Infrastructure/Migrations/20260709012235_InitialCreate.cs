using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LendingSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "apk_builds",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    collector_id = table.Column<Guid>(type: "uuid", nullable: false),
                    status = table.Column<string>(type: "text", nullable: false),
                    secure_url = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    cloudinary_public_id = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    expires_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_apk_builds", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "cash_movements",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false, comment: "Identificador de la empresa (tenant)."),
                    collector_id = table.Column<Guid>(type: "uuid", nullable: false, comment: "Identificador del cobrador involucrado en el movimiento."),
                    timestamp = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, comment: "Fecha y hora del movimiento de efectivo."),
                    type = table.Column<string>(type: "text", nullable: false, comment: "Tipo de movimiento (ej: CashIn, CashOut)."),
                    amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false, comment: "Monto total del dinero movilizado."),
                    description = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false, comment: "Explicación o detalle del propósito del movimiento."),
                    authorized_by_id = table.Column<Guid>(type: "uuid", nullable: true, comment: "Identificador del administrador que autorizó la transacción."),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cash_movements", x => x.id);
                },
                comment: "Registro de movimientos de caja chica, transferencias de dinero o rendición de cuentas.");

            migrationBuilder.CreateTable(
                name: "customers",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false, comment: "Identificador de la empresa (tenant) a la que pertenece el cliente."),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false, comment: "Nombre completo o razón social del cliente."),
                    phone_number = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, comment: "Número telefónico de contacto del cliente."),
                    address = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false, comment: "Dirección domiciliaria física o ubicación del cliente."),
                    business_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true, comment: "Nombre del negocio o actividad comercial del cliente (opcional)."),
                    national_id = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, comment: "Documento nacional de identidad oficial del cliente (DNI, Cédula, RFC, etc.)."),
                    latitude = table.Column<double>(type: "double precision", nullable: true, comment: "Coordenada de latitud de la ubicación geográfica del cliente."),
                    longitude = table.Column<double>(type: "double precision", nullable: true, comment: "Coordenada de longitud de la ubicación geográfica del cliente."),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, comment: "Indica si la cuenta del cliente está activa y apta para recibir préstamos."),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_customers", x => x.id);
                },
                comment: "Almacena los clientes o prestatarios de la plataforma.");

            migrationBuilder.CreateTable(
                name: "expenses",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false, comment: "Identificador de la empresa (tenant)."),
                    collector_id = table.Column<Guid>(type: "uuid", nullable: false, comment: "Identificador del cobrador que efectuó el gasto."),
                    expense_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, comment: "Fecha en la que se incurrió en el gasto."),
                    expense_category_id = table.Column<Guid>(type: "uuid", nullable: false, comment: "Identificador del rubro o categoría de gasto."),
                    amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false, comment: "Monto gastado."),
                    description = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true, comment: "Detalle descriptivo del gasto realizado."),
                    receipt_photo_url = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true, comment: "Enlace de la fotografía del comprobante de pago o boleta."),
                    latitude = table.Column<double>(type: "double precision", nullable: false, comment: "Coordenada de latitud de la ubicación geográfica del gasto."),
                    longitude = table.Column<double>(type: "double precision", nullable: false, comment: "Coordenada de longitud de la ubicación geográfica del gasto."),
                    expense_address = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true, comment: "Dirección física donde se realizó la compra o consumo."),
                    status = table.Column<string>(type: "text", nullable: false, comment: "Estado actual de aprobación del gasto (ej: Pending, Approved, Rejected)."),
                    admin_comment = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true, comment: "Observaciones o comentarios del administrador al evaluar el gasto."),
                    approved_by_id = table.Column<Guid>(type: "uuid", nullable: true, comment: "Identificador del administrador que evaluó el gasto."),
                    approved_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true, comment: "Fecha y hora de aprobación/rechazo."),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_expenses", x => x.id);
                },
                comment: "Registro de gastos operativos o viáticos reportados por los cobradores.");

            migrationBuilder.CreateTable(
                name: "loan_configurations",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false, comment: "Identificador único de la configuración."),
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

            migrationBuilder.CreateTable(
                name: "rbac_permissions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false, comment: "Identificador único del permiso."),
                    code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false, comment: "Código técnico granular único del permiso usado en validaciones (ej: 'collectors.credentials.generate')."),
                    description = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false, comment: "Descripción legible del propósito de este permiso en la aplicación."),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, comment: "Indica si el permiso está activo y habilitado para control de accesos."),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_rbac_permissions", x => x.id);
                },
                comment: "Almacena los permisos atómicos o privilegios del sistema (ej: 'loans.create', 'collectors.credentials.generate').");

            migrationBuilder.CreateTable(
                name: "rbac_roles",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false, comment: "Identificador único del rol."),
                    name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false, comment: "Nombre único del rol de seguridad."),
                    description = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false, comment: "Explicación corta de las capacidades y responsabilidades del rol."),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, comment: "Indica si el rol está habilitado en el sistema."),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_rbac_roles", x => x.id);
                },
                comment: "Define los roles de seguridad del sistema (ej: Admin, Collector).");

            migrationBuilder.CreateTable(
                name: "tenants",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false, comment: "Identificador único de la empresa."),
                    name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false, comment: "Nombre oficial o razón social de la empresa."),
                    business_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false, comment: "Nombre comercial descriptivo de la empresa."),
                    ruc = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, comment: "Registro único de contribuyente (identificador tributario único)."),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, comment: "Indica si la empresa está activa o suspendida en el sistema."),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tenants", x => x.id);
                },
                comment: "Almacena las empresas o inquilinos de la plataforma para aislamiento multi-empresa.");

            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false, comment: "Identificador único de la cuenta de usuario."),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true, comment: "Identificador de la empresa (tenant) a la que pertenece el usuario. Nulo para administradores globales."),
                    full_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false, comment: "Nombre completo del operador."),
                    email = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false, comment: "Correo electrónico único (utilizado como identificador de login)."),
                    password_hash = table.Column<string>(type: "text", nullable: false, comment: "Hash encriptado de la contraseña del usuario (Bcrypt/Argon2)."),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, comment: "Indica si el usuario está activo o suspendido."),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_users", x => x.id);
                },
                comment: "Almacena las cuentas de usuario globales del sistema (credenciales de acceso).");

            migrationBuilder.CreateTable(
                name: "rbac_routes",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    path = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false, comment: "Ruta URL de acceso en el frontend (ej: '/collectors/create')."),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false, comment: "Nombre amigable de la ruta que se mostrará en el menú de navegación."),
                    is_landing = table.Column<bool>(type: "boolean", nullable: false, comment: "Indica si es la página de inicio (Landing Page) por defecto para el rol."),
                    permission_id = table.Column<Guid>(type: "uuid", nullable: false, comment: "Identificador del permiso requerido para poder acceder a esta ruta."),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_rbac_routes", x => x.id);
                    table.ForeignKey(
                        name: "FK_rbac_routes_rbac_permissions_permission_id",
                        column: x => x.permission_id,
                        principalTable: "rbac_permissions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "Almacena las rutas o páginas de la interfaz web permitidas según los permisos del usuario.");

            migrationBuilder.CreateTable(
                name: "rbac_role_assignments",
                columns: table => new
                {
                    source_role_id = table.Column<Guid>(type: "uuid", nullable: false, comment: "Identificador del rol origen (rol contenedor o de mayor rango en la jerarquía)."),
                    target_role_id = table.Column<Guid>(type: "uuid", nullable: false, comment: "Identificador del rol destino (rol heredado o de menor rango en la jerarquía).")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_rbac_role_assignments", x => new { x.source_role_id, x.target_role_id });
                    table.ForeignKey(
                        name: "FK_rbac_role_assignments_rbac_roles_source_role_id",
                        column: x => x.source_role_id,
                        principalTable: "rbac_roles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_rbac_role_assignments_rbac_roles_target_role_id",
                        column: x => x.target_role_id,
                        principalTable: "rbac_roles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "Define la jerarquía o asignaciones entre roles de seguridad (permite herencia de roles).");

            migrationBuilder.CreateTable(
                name: "rbac_role_permissions",
                columns: table => new
                {
                    role_id = table.Column<Guid>(type: "uuid", nullable: false, comment: "Identificador del rol de seguridad."),
                    permission_id = table.Column<Guid>(type: "uuid", nullable: false, comment: "Identificador del permiso granular asignado al rol.")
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
                },
                comment: "Tabla intermedia de asociación de muchos a muchos entre roles y sus respectivos permisos granulares.");

            migrationBuilder.CreateTable(
                name: "secret_launcher_codes",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false, comment: "Identificador único del registro del código secreto."),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false, comment: "Identificador de la empresa (tenant) al que pertenece el código secreto."),
                    launcher_code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false, comment: "Código secreto (caracteres o patrón) requerido para acceder al Launcher de la app móvil."),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, comment: "Indica si el código secreto está activo para el tenant."),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, comment: "Fecha de creación del registro."),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true, comment: "Fecha de última actualización del registro.")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_secret_launcher_codes", x => x.id);
                    table.ForeignKey(
                        name: "FK_secret_launcher_codes_tenants_tenant_id",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "Almacena los códigos secretos del Launcher para el primer filtro de seguridad de la aplicación móvil de cada empresa (tenant).");

            migrationBuilder.CreateTable(
                name: "app_versions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false, comment: "Identificador único del registro de versión de la aplicación."),
                    platform = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, comment: "Sistema operativo móvil al que pertenece la versión (Android, iOS)."),
                    version = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false, comment: "Versión semántica pública de la aplicación (ej: '1.4.2')."),
                    build_number = table.Column<int>(type: "integer", nullable: false, comment: "Número secuencial correlativo de la compilación interna de la APK."),
                    download_url = table.Column<string>(type: "text", nullable: false, comment: "Ruta de descarga directa o almacenamiento en la nube del archivo APK."),
                    file_hash = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false, comment: "Firma checksum SHA256 del archivo de la APK para validar integridad y evitar suplantación."),
                    changelog = table.Column<string>(type: "text", nullable: false, comment: "Notas de lanzamiento o lista detallada de cambios introducidos en la versión."),
                    is_required = table.Column<bool>(type: "boolean", nullable: false, comment: "Indica si esta versión es obligatoria (fuerza la actualización en el dispositivo del cobrador)."),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, comment: "Indica si la versión se encuentra disponible para su distribución y uso."),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true, comment: "Identificador del usuario administrador que registró y publicó la versión."),
                    published_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true, comment: "Fecha y hora exacta en la que se publicó esta versión."),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, comment: "Fecha de creación del registro."),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true, comment: "Fecha de última actualización del registro.")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_app_versions", x => x.id);
                    table.ForeignKey(
                        name: "FK_app_versions_users_created_by_user_id",
                        column: x => x.created_by_user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                },
                comment: "Historial y catálogo de versiones publicadas de la APK para control de actualizaciones obligatorias de la app móvil.");

            migrationBuilder.CreateTable(
                name: "collectors",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false, comment: "Identificador de la empresa (tenant) a la que pertenece el cobrador."),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false, comment: "Identificador de la cuenta de usuario global vinculada (relación 1:1)."),
                    phone_number = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, comment: "Número de teléfono móvil del cobrador."),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, comment: "Indica si el cobrador está activo y habilitado para operar en campo."),
                    is_office_box = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false, comment: "Indica si este cobrador representa la caja de oficina central (caja administrativa)."),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_collectors", x => x.id);
                    table.ForeignKey(
                        name: "FK_collectors_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                },
                comment: "Perfil operativo del cobrador en campo, enlazado a su cuenta de usuario.");

            migrationBuilder.CreateTable(
                name: "loans",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false, comment: "Identificador de la empresa (tenant) a la que pertenece el préstamo."),
                    customer_id = table.Column<Guid>(type: "uuid", nullable: false, comment: "Identificador del cliente prestatario."),
                    created_by_collector_id = table.Column<Guid>(type: "uuid", nullable: true, comment: "Identificador del cobrador o caja central que originó y aprobó el préstamo."),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: false, comment: "Identificador del usuario (administrador o cobrador) que registró el préstamo."),
                    loan_config_id = table.Column<Guid>(type: "uuid", nullable: true, comment: "Identificador de la configuración de plazo y tasa de interés aplicada."),
                    principal_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false, comment: "Monto principal prestado originalmente (capital sin intereses)."),
                    interest_rate = table.Column<decimal>(type: "numeric(5,4)", precision: 5, scale: 4, nullable: false, comment: "Tasa de interés aplicada al préstamo en formato decimal (ej: 0.1890 para 18.90%)."),
                    term_in_days = table.Column<int>(type: "integer", nullable: false, comment: "Plazo total del préstamo expresado en días."),
                    total_to_pay = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false, comment: "Monto total a pagar por el cliente (capital más intereses)."),
                    outstanding_balance = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false, comment: "Saldo pendiente por pagar actual del préstamo."),
                    status = table.Column<string>(type: "text", nullable: false, comment: "Estado actual del préstamo (ej: Pending, Active, Paid, Defaulted)."),
                    start_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, comment: "Fecha y hora de inicio del préstamo."),
                    due_date = table.Column<DateOnly>(type: "date", nullable: false, comment: "Fecha de vencimiento final del préstamo (local de negocio)."),
                    first_payment_date = table.Column<DateOnly>(type: "date", nullable: false, comment: "Fecha del primer pago planificado (local de negocio)."),
                    last_payment_date = table.Column<DateOnly>(type: "date", nullable: false, comment: "Fecha del último pago planificado (local de negocio)."),
                    exclude_sundays = table.Column<bool>(type: "boolean", nullable: false, comment: "Indica si se excluyen los domingos del cronograma de cobro."),
                    total_installments = table.Column<int>(type: "integer", nullable: false, comment: "Cantidad real de cuotas cobrables generadas."),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_loans", x => x.id);
                    table.ForeignKey(
                        name: "FK_loans_customers_customer_id",
                        column: x => x.customer_id,
                        principalTable: "customers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_loans_loan_configurations_loan_config_id",
                        column: x => x.loan_config_id,
                        principalTable: "loan_configurations",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_loans_users_created_by_user_id",
                        column: x => x.created_by_user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                },
                comment: "Almacena los préstamos otorgados a los clientes.");

            migrationBuilder.CreateTable(
                name: "rbac_user_roles",
                columns: table => new
                {
                    user_id = table.Column<Guid>(type: "uuid", nullable: false, comment: "Identificador único del usuario asociado."),
                    role_id = table.Column<Guid>(type: "uuid", nullable: false, comment: "Identificador único del rol asignado.")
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
                },
                comment: "Tabla intermedia relacional que asocia usuarios con sus respectivos roles de seguridad.");

            migrationBuilder.CreateTable(
                name: "user_sessions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false, comment: "Identificador único del registro de sesión."),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false, comment: "Identificador del usuario asociado a la sesión."),
                    session_id = table.Column<Guid>(type: "uuid", nullable: false, comment: "Identificador único UUID de la sesión (enviado como Refresh Token)."),
                    expires_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, comment: "Fecha de expiración de la sesión."),
                    revoked_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true, comment: "Fecha y hora exacta en la que la sesión fue cerrada o revocada."),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, comment: "Indica si la sesión sigue activa y es válida para refrescar tokens."),
                    device_id = table.Column<string>(type: "text", nullable: true, comment: "Identificador lógico del dispositivo (UUID de instalación en móviles)."),
                    device_name = table.Column<string>(type: "text", nullable: true, comment: "Nombre legible del dispositivo (ej: 'Samsung Galaxy S23' o 'Chrome/Windows')."),
                    ip_address = table.Column<string>(type: "character varying(45)", maxLength: 45, nullable: true, comment: "Dirección IP desde donde se inició sesión."),
                    user_agent = table.Column<string>(type: "text", nullable: true, comment: "User Agent del navegador o cliente HTTP que realizó la conexión."),
                    last_activity_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true, comment: "Fecha de última actividad/petición de esta sesión (para expiración por inactividad)."),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, comment: "Fecha de inicio de la sesión."),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true, comment: "Fecha de última actualización del registro.")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user_sessions", x => x.id);
                    table.ForeignKey(
                        name: "FK_user_sessions_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "Registra las sesiones de usuario activas, utilizadas para el control de Refresh Tokens y auditoría de accesos.");

            migrationBuilder.CreateTable(
                name: "collector_app_credentials",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false, comment: "Identificador único del registro de credencial."),
                    collector_id = table.Column<Guid>(type: "uuid", nullable: false, comment: "Identificador único del cobrador al que pertenece la credencial."),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false, comment: "Identificador de la cuenta de usuario vinculada al cobrador."),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false, comment: "Identificador de la empresa (tenant) a la que pertenece el cobrador."),
                    credential_hash = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false, comment: "Hash unidireccional HMAC-SHA256 del token plano para validación de acceso segura."),
                    credential_prefix = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false, comment: "Prefijo legible de la credencial (primeros 16 caracteres) utilizado para identificación y auditoría visual."),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, comment: "Estado operativo de la credencial (ej: Active, Revoked, Rotated)."),
                    credential_version = table.Column<int>(type: "integer", nullable: false, defaultValue: 1, comment: "Versión secuencial del par de llaves del cobrador (se incrementa al rotar)."),
                    rotation_reason = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "Motivo explicativo por el cual se revocó o rotó la credencial."),
                    installation_id = table.Column<Guid>(type: "uuid", nullable: true, comment: "Identificador único persistente de instalación de la aplicación en el dispositivo móvil (Device Binding)."),
                    device_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true, comment: "Nombre amigable o de hardware del teléfono móvil (ej: 'Samsung Galaxy A54')."),
                    device_model = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: true, comment: "Modelo comercial de hardware del teléfono móvil (ej: 'SM-M346B')."),
                    platform = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "Plataforma o sistema operativo del dispositivo móvil (ej: Android, iOS)."),
                    app_version = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true, comment: "Versión visible semántica de la APK instalada (ej: '1.2.3')."),
                    app_build_number = table.Column<int>(type: "integer", nullable: true, comment: "Número de compilación interna de la APK que reportó el dispositivo móvil."),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true, comment: "Identificador del usuario administrador que aprovisionó la credencial."),
                    revoked_by_user_id = table.Column<Guid>(type: "uuid", nullable: true, comment: "Identificador del usuario administrador que revocó o rotó la credencial."),
                    expires_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true, comment: "Fecha límite opcional de expiración para la validez de la credencial."),
                    revoked_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true, comment: "Fecha y hora exacta en la que se revocó o inactivó esta credencial."),
                    last_used_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true, comment: "Fecha y hora del último inicio de sesión de la APK usando esta credencial."),
                    last_version_check_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true, comment: "Fecha del último control de versión o actualización que realizó el dispositivo móvil."),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, comment: "Fecha y hora de creación de la credencial."),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true, comment: "Fecha de última actualización del registro.")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_collector_app_credentials", x => x.id);
                    table.ForeignKey(
                        name: "FK_collector_app_credentials_collectors_collector_id",
                        column: x => x.collector_id,
                        principalTable: "collectors",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_collector_app_credentials_tenants_tenant_id",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_collector_app_credentials_users_created_by_user_id",
                        column: x => x.created_by_user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_collector_app_credentials_users_revoked_by_user_id",
                        column: x => x.revoked_by_user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_collector_app_credentials_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "Almacena las credenciales criptográficas de activación y vinculación de dispositivos para la APK móvil de los cobradores.");

            migrationBuilder.CreateTable(
                name: "payment_schedules",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false, comment: "Identificador de la empresa (tenant)."),
                    loan_id = table.Column<Guid>(type: "uuid", nullable: false, comment: "Identificador del préstamo al que pertenece esta cuota."),
                    installment_number = table.Column<int>(type: "integer", nullable: false, comment: "Número secuencial de la cuota (ej: 1, 2, 3, etc.)."),
                    due_date = table.Column<DateOnly>(type: "date", nullable: false, comment: "Fecha límite de pago de esta cuota (local de negocio)."),
                    amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false, comment: "Monto total planificado a pagar en esta cuota."),
                    paid_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false, comment: "Monto que ya ha sido pagado de esta cuota."),
                    paid_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true, comment: "Fecha y hora en la que se terminó de pagar esta cuota."),
                    status = table.Column<string>(type: "text", nullable: false, comment: "Estado actual de la cuota (ej: Pending, Paid, Overdue)."),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_payment_schedules", x => x.id);
                    table.ForeignKey(
                        name: "FK_payment_schedules_loans_loan_id",
                        column: x => x.loan_id,
                        principalTable: "loans",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "Cuotas o amortizaciones planificadas para el pago de un préstamo (cronograma de pagos).");

            migrationBuilder.CreateTable(
                name: "payments",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false, comment: "Identificador de la empresa (tenant)."),
                    loan_id = table.Column<Guid>(type: "uuid", nullable: false, comment: "Identificador del préstamo asociado al pago."),
                    collector_id = table.Column<Guid>(type: "uuid", nullable: false, comment: "Identificador del cobrador que recibió y registró el dinero."),
                    amount_paid = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false, comment: "Monto en efectivo pagado por el cliente."),
                    paid_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, comment: "Fecha y hora exacta en la que se efectuó el pago."),
                    latitude = table.Column<double>(type: "double precision", nullable: false, comment: "Coordenada de latitud del dispositivo al registrar el pago."),
                    longitude = table.Column<double>(type: "double precision", nullable: false, comment: "Coordenada de longitud del dispositivo al registrar el pago."),
                    collection_address = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true, comment: "Dirección física aproximada donde se recolectó el pago."),
                    notes = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true, comment: "Comentarios u observaciones adicionales sobre el pago."),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true, comment: "Identificador del usuario (operador o administrador) que registró el cobro."),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_payments", x => x.id);
                    table.ForeignKey(
                        name: "FK_payments_loans_loan_id",
                        column: x => x.loan_id,
                        principalTable: "loans",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_payments_users_created_by_user_id",
                        column: x => x.created_by_user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                },
                comment: "Transacciones de pago realizadas por los clientes para amortizar sus cuotas.");

            migrationBuilder.CreateIndex(
                name: "IX_app_versions_created_by_user_id",
                table: "app_versions",
                column: "created_by_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_collector_app_credentials_collector_id",
                table: "collector_app_credentials",
                column: "collector_id");

            migrationBuilder.CreateIndex(
                name: "IX_collector_app_credentials_created_by_user_id",
                table: "collector_app_credentials",
                column: "created_by_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_collector_app_credentials_credential_hash",
                table: "collector_app_credentials",
                column: "credential_hash",
                unique: true);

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
                name: "IX_collectors_user_id",
                table: "collectors",
                column: "user_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_customers_tenant_id_national_id",
                table: "customers",
                columns: new[] { "tenant_id", "national_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_customers_tenant_id_phone_number",
                table: "customers",
                columns: new[] { "tenant_id", "phone_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_loans_created_by_user_id",
                table: "loans",
                column: "created_by_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_loans_customer_id",
                table: "loans",
                column: "customer_id");

            migrationBuilder.CreateIndex(
                name: "IX_loans_loan_config_id",
                table: "loans",
                column: "loan_config_id");

            migrationBuilder.CreateIndex(
                name: "IX_payment_schedules_loan_id",
                table: "payment_schedules",
                column: "loan_id");

            migrationBuilder.CreateIndex(
                name: "IX_payments_created_by_user_id",
                table: "payments",
                column: "created_by_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_payments_loan_id",
                table: "payments",
                column: "loan_id");

            migrationBuilder.CreateIndex(
                name: "IX_rbac_permissions_code",
                table: "rbac_permissions",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_rbac_role_assignments_target_role_id",
                table: "rbac_role_assignments",
                column: "target_role_id");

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
                name: "IX_rbac_routes_path",
                table: "rbac_routes",
                column: "path",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_rbac_routes_permission_id",
                table: "rbac_routes",
                column: "permission_id");

            migrationBuilder.CreateIndex(
                name: "IX_rbac_user_roles_role_id",
                table: "rbac_user_roles",
                column: "role_id");

            migrationBuilder.CreateIndex(
                name: "IX_secret_launcher_codes_tenant_id",
                table: "secret_launcher_codes",
                column: "tenant_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tenants_ruc",
                table: "tenants",
                column: "ruc",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_user_sessions_session_id",
                table: "user_sessions",
                column: "session_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_user_sessions_user_id",
                table: "user_sessions",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "IX_users_email",
                table: "users",
                column: "email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "apk_builds");

            migrationBuilder.DropTable(
                name: "app_versions");

            migrationBuilder.DropTable(
                name: "cash_movements");

            migrationBuilder.DropTable(
                name: "collector_app_credentials");

            migrationBuilder.DropTable(
                name: "expenses");

            migrationBuilder.DropTable(
                name: "payment_schedules");

            migrationBuilder.DropTable(
                name: "payments");

            migrationBuilder.DropTable(
                name: "rbac_role_assignments");

            migrationBuilder.DropTable(
                name: "rbac_role_permissions");

            migrationBuilder.DropTable(
                name: "rbac_routes");

            migrationBuilder.DropTable(
                name: "rbac_user_roles");

            migrationBuilder.DropTable(
                name: "secret_launcher_codes");

            migrationBuilder.DropTable(
                name: "user_sessions");

            migrationBuilder.DropTable(
                name: "collectors");

            migrationBuilder.DropTable(
                name: "loans");

            migrationBuilder.DropTable(
                name: "rbac_permissions");

            migrationBuilder.DropTable(
                name: "rbac_roles");

            migrationBuilder.DropTable(
                name: "tenants");

            migrationBuilder.DropTable(
                name: "customers");

            migrationBuilder.DropTable(
                name: "loan_configurations");

            migrationBuilder.DropTable(
                name: "users");
        }
    }
}
