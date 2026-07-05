using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LendingSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddDbCommentsToIdentityAndRbac : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterTable(
                name: "users",
                comment: "Almacena las cuentas de usuario globales del sistema (credenciales de acceso).");

            migrationBuilder.AlterTable(
                name: "user_sessions",
                comment: "Registra las sesiones de usuario activas, utilizadas para el control de Refresh Tokens y auditoría de accesos.");

            migrationBuilder.AlterTable(
                name: "tenants",
                comment: "Almacena las empresas o inquilinos de la plataforma para aislamiento multi-empresa.");

            migrationBuilder.AlterTable(
                name: "rbac_user_roles",
                comment: "Tabla intermedia relacional que asocia usuarios con sus respectivos roles de seguridad.");

            migrationBuilder.AlterTable(
                name: "rbac_roles",
                comment: "Define los roles de seguridad del sistema (ej: Admin, Collector).");

            migrationBuilder.AlterTable(
                name: "rbac_permissions",
                comment: "Almacena los permisos atómicos o privilegios del sistema (ej: 'loans.create', 'collectors.credentials.generate').");

            migrationBuilder.AlterColumn<Guid>(
                name: "tenant_id",
                table: "users",
                type: "uuid",
                nullable: true,
                comment: "Identificador de la empresa (tenant) a la que pertenece el usuario. Nulo para administradores globales.",
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "password_hash",
                table: "users",
                type: "text",
                nullable: false,
                comment: "Hash encriptado de la contraseña del usuario (Bcrypt/Argon2).",
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<bool>(
                name: "is_active",
                table: "users",
                type: "boolean",
                nullable: false,
                comment: "Indica si el usuario está activo o suspendido.",
                oldClrType: typeof(bool),
                oldType: "boolean");

            migrationBuilder.AlterColumn<string>(
                name: "full_name",
                table: "users",
                type: "character varying(150)",
                maxLength: 150,
                nullable: false,
                comment: "Nombre completo del operador.",
                oldClrType: typeof(string),
                oldType: "character varying(150)",
                oldMaxLength: 150);

            migrationBuilder.AlterColumn<string>(
                name: "email",
                table: "users",
                type: "character varying(150)",
                maxLength: 150,
                nullable: false,
                comment: "Correo electrónico único (utilizado como identificador de login).",
                oldClrType: typeof(string),
                oldType: "character varying(150)",
                oldMaxLength: 150);

            migrationBuilder.AlterColumn<Guid>(
                name: "id",
                table: "users",
                type: "uuid",
                nullable: false,
                comment: "Identificador único de la cuenta de usuario.",
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AlterColumn<Guid>(
                name: "user_id",
                table: "user_sessions",
                type: "uuid",
                nullable: false,
                comment: "Identificador del usuario asociado a la sesión.",
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AlterColumn<string>(
                name: "user_agent",
                table: "user_sessions",
                type: "text",
                nullable: true,
                comment: "User Agent del navegador o cliente HTTP que realizó la conexión.",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "updated_at",
                table: "user_sessions",
                type: "timestamp with time zone",
                nullable: true,
                comment: "Fecha de última actualización del registro.",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "session_id",
                table: "user_sessions",
                type: "uuid",
                nullable: false,
                comment: "Identificador único UUID de la sesión (enviado como Refresh Token).",
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AlterColumn<DateTime>(
                name: "revoked_at",
                table: "user_sessions",
                type: "timestamp with time zone",
                nullable: true,
                comment: "Fecha y hora exacta en la que la sesión fue cerrada o revocada.",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "last_activity_at",
                table: "user_sessions",
                type: "timestamp with time zone",
                nullable: true,
                comment: "Fecha de última actividad/petición de esta sesión (para expiración por inactividad).",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "is_active",
                table: "user_sessions",
                type: "boolean",
                nullable: false,
                comment: "Indica si la sesión sigue activa y es válida para refrescar tokens.",
                oldClrType: typeof(bool),
                oldType: "boolean");

            migrationBuilder.AlterColumn<string>(
                name: "ip_address",
                table: "user_sessions",
                type: "character varying(45)",
                maxLength: 45,
                nullable: true,
                comment: "Dirección IP desde donde se inició sesión.",
                oldClrType: typeof(string),
                oldType: "character varying(45)",
                oldMaxLength: 45,
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "expires_at",
                table: "user_sessions",
                type: "timestamp with time zone",
                nullable: false,
                comment: "Fecha de expiración de la sesión.",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");

            migrationBuilder.AlterColumn<string>(
                name: "device_name",
                table: "user_sessions",
                type: "text",
                nullable: true,
                comment: "Nombre legible del dispositivo (ej: 'Samsung Galaxy S23' o 'Chrome/Windows').",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "device_id",
                table: "user_sessions",
                type: "text",
                nullable: true,
                comment: "Identificador lógico del dispositivo (UUID de instalación en móviles).",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "created_at",
                table: "user_sessions",
                type: "timestamp with time zone",
                nullable: false,
                comment: "Fecha de inicio de la sesión.",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");

            migrationBuilder.AlterColumn<Guid>(
                name: "id",
                table: "user_sessions",
                type: "uuid",
                nullable: false,
                comment: "Identificador único del registro de sesión.",
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AlterColumn<string>(
                name: "ruc",
                table: "tenants",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                comment: "Registro único de contribuyente (identificador tributario único).",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "name",
                table: "tenants",
                type: "character varying(150)",
                maxLength: 150,
                nullable: false,
                comment: "Nombre oficial o razón social de la empresa.",
                oldClrType: typeof(string),
                oldType: "character varying(150)",
                oldMaxLength: 150);

            migrationBuilder.AlterColumn<bool>(
                name: "is_active",
                table: "tenants",
                type: "boolean",
                nullable: false,
                comment: "Indica si la empresa está activa o suspendida en el sistema.",
                oldClrType: typeof(bool),
                oldType: "boolean");

            migrationBuilder.AlterColumn<string>(
                name: "business_name",
                table: "tenants",
                type: "character varying(150)",
                maxLength: 150,
                nullable: false,
                comment: "Nombre comercial descriptivo de la empresa.",
                oldClrType: typeof(string),
                oldType: "character varying(150)",
                oldMaxLength: 150);

            migrationBuilder.AlterColumn<Guid>(
                name: "id",
                table: "tenants",
                type: "uuid",
                nullable: false,
                comment: "Identificador único de la empresa.",
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AlterColumn<Guid>(
                name: "role_id",
                table: "rbac_user_roles",
                type: "uuid",
                nullable: false,
                comment: "Identificador único del rol asignado.",
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AlterColumn<Guid>(
                name: "user_id",
                table: "rbac_user_roles",
                type: "uuid",
                nullable: false,
                comment: "Identificador único del usuario asociado.",
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AlterColumn<string>(
                name: "name",
                table: "rbac_roles",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                comment: "Nombre único del rol de seguridad.",
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<bool>(
                name: "is_active",
                table: "rbac_roles",
                type: "boolean",
                nullable: false,
                comment: "Indica si el rol está habilitado en el sistema.",
                oldClrType: typeof(bool),
                oldType: "boolean");

            migrationBuilder.AlterColumn<string>(
                name: "description",
                table: "rbac_roles",
                type: "character varying(250)",
                maxLength: 250,
                nullable: false,
                comment: "Explicación corta de las capacidades y responsabilidades del rol.",
                oldClrType: typeof(string),
                oldType: "character varying(250)",
                oldMaxLength: 250);

            migrationBuilder.AlterColumn<Guid>(
                name: "id",
                table: "rbac_roles",
                type: "uuid",
                nullable: false,
                comment: "Identificador único del rol.",
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AlterColumn<bool>(
                name: "is_active",
                table: "rbac_permissions",
                type: "boolean",
                nullable: false,
                comment: "Indica si el permiso está activo y habilitado para control de accesos.",
                oldClrType: typeof(bool),
                oldType: "boolean");

            migrationBuilder.AlterColumn<string>(
                name: "description",
                table: "rbac_permissions",
                type: "character varying(250)",
                maxLength: 250,
                nullable: false,
                comment: "Descripción legible del propósito de este permiso en la aplicación.",
                oldClrType: typeof(string),
                oldType: "character varying(250)",
                oldMaxLength: 250);

            migrationBuilder.AlterColumn<string>(
                name: "code",
                table: "rbac_permissions",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                comment: "Código técnico granular único del permiso usado en validaciones (ej: 'collectors.credentials.generate').",
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<Guid>(
                name: "id",
                table: "rbac_permissions",
                type: "uuid",
                nullable: false,
                comment: "Identificador único del permiso.",
                oldClrType: typeof(Guid),
                oldType: "uuid");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterTable(
                name: "users",
                oldComment: "Almacena las cuentas de usuario globales del sistema (credenciales de acceso).");

            migrationBuilder.AlterTable(
                name: "user_sessions",
                oldComment: "Registra las sesiones de usuario activas, utilizadas para el control de Refresh Tokens y auditoría de accesos.");

            migrationBuilder.AlterTable(
                name: "tenants",
                oldComment: "Almacena las empresas o inquilinos de la plataforma para aislamiento multi-empresa.");

            migrationBuilder.AlterTable(
                name: "rbac_user_roles",
                oldComment: "Tabla intermedia relacional que asocia usuarios con sus respectivos roles de seguridad.");

            migrationBuilder.AlterTable(
                name: "rbac_roles",
                oldComment: "Define los roles de seguridad del sistema (ej: Admin, Collector).");

            migrationBuilder.AlterTable(
                name: "rbac_permissions",
                oldComment: "Almacena los permisos atómicos o privilegios del sistema (ej: 'loans.create', 'collectors.credentials.generate').");

            migrationBuilder.AlterColumn<Guid>(
                name: "tenant_id",
                table: "users",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true,
                oldComment: "Identificador de la empresa (tenant) a la que pertenece el usuario. Nulo para administradores globales.");

            migrationBuilder.AlterColumn<string>(
                name: "password_hash",
                table: "users",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text",
                oldComment: "Hash encriptado de la contraseña del usuario (Bcrypt/Argon2).");

            migrationBuilder.AlterColumn<bool>(
                name: "is_active",
                table: "users",
                type: "boolean",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "boolean",
                oldComment: "Indica si el usuario está activo o suspendido.");

            migrationBuilder.AlterColumn<string>(
                name: "full_name",
                table: "users",
                type: "character varying(150)",
                maxLength: 150,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(150)",
                oldMaxLength: 150,
                oldComment: "Nombre completo del operador.");

            migrationBuilder.AlterColumn<string>(
                name: "email",
                table: "users",
                type: "character varying(150)",
                maxLength: 150,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(150)",
                oldMaxLength: 150,
                oldComment: "Correo electrónico único (utilizado como identificador de login).");

            migrationBuilder.AlterColumn<Guid>(
                name: "id",
                table: "users",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldComment: "Identificador único de la cuenta de usuario.");

            migrationBuilder.AlterColumn<Guid>(
                name: "user_id",
                table: "user_sessions",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldComment: "Identificador del usuario asociado a la sesión.");

            migrationBuilder.AlterColumn<string>(
                name: "user_agent",
                table: "user_sessions",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true,
                oldComment: "User Agent del navegador o cliente HTTP que realizó la conexión.");

            migrationBuilder.AlterColumn<DateTime>(
                name: "updated_at",
                table: "user_sessions",
                type: "timestamp with time zone",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldNullable: true,
                oldComment: "Fecha de última actualización del registro.");

            migrationBuilder.AlterColumn<Guid>(
                name: "session_id",
                table: "user_sessions",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldComment: "Identificador único UUID de la sesión (enviado como Refresh Token).");

            migrationBuilder.AlterColumn<DateTime>(
                name: "revoked_at",
                table: "user_sessions",
                type: "timestamp with time zone",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldNullable: true,
                oldComment: "Fecha y hora exacta en la que la sesión fue cerrada o revocada.");

            migrationBuilder.AlterColumn<DateTime>(
                name: "last_activity_at",
                table: "user_sessions",
                type: "timestamp with time zone",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldNullable: true,
                oldComment: "Fecha de última actividad/petición de esta sesión (para expiración por inactividad).");

            migrationBuilder.AlterColumn<bool>(
                name: "is_active",
                table: "user_sessions",
                type: "boolean",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "boolean",
                oldComment: "Indica si la sesión sigue activa y es válida para refrescar tokens.");

            migrationBuilder.AlterColumn<string>(
                name: "ip_address",
                table: "user_sessions",
                type: "character varying(45)",
                maxLength: 45,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(45)",
                oldMaxLength: 45,
                oldNullable: true,
                oldComment: "Dirección IP desde donde se inició sesión.");

            migrationBuilder.AlterColumn<DateTime>(
                name: "expires_at",
                table: "user_sessions",
                type: "timestamp with time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldComment: "Fecha de expiración de la sesión.");

            migrationBuilder.AlterColumn<string>(
                name: "device_name",
                table: "user_sessions",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true,
                oldComment: "Nombre legible del dispositivo (ej: 'Samsung Galaxy S23' o 'Chrome/Windows').");

            migrationBuilder.AlterColumn<string>(
                name: "device_id",
                table: "user_sessions",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true,
                oldComment: "Identificador lógico del dispositivo (UUID de instalación en móviles).");

            migrationBuilder.AlterColumn<DateTime>(
                name: "created_at",
                table: "user_sessions",
                type: "timestamp with time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldComment: "Fecha de inicio de la sesión.");

            migrationBuilder.AlterColumn<Guid>(
                name: "id",
                table: "user_sessions",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldComment: "Identificador único del registro de sesión.");

            migrationBuilder.AlterColumn<string>(
                name: "ruc",
                table: "tenants",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldComment: "Registro único de contribuyente (identificador tributario único).");

            migrationBuilder.AlterColumn<string>(
                name: "name",
                table: "tenants",
                type: "character varying(150)",
                maxLength: 150,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(150)",
                oldMaxLength: 150,
                oldComment: "Nombre oficial o razón social de la empresa.");

            migrationBuilder.AlterColumn<bool>(
                name: "is_active",
                table: "tenants",
                type: "boolean",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "boolean",
                oldComment: "Indica si la empresa está activa o suspendida en el sistema.");

            migrationBuilder.AlterColumn<string>(
                name: "business_name",
                table: "tenants",
                type: "character varying(150)",
                maxLength: 150,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(150)",
                oldMaxLength: 150,
                oldComment: "Nombre comercial descriptivo de la empresa.");

            migrationBuilder.AlterColumn<Guid>(
                name: "id",
                table: "tenants",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldComment: "Identificador único de la empresa.");

            migrationBuilder.AlterColumn<Guid>(
                name: "role_id",
                table: "rbac_user_roles",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldComment: "Identificador único del rol asignado.");

            migrationBuilder.AlterColumn<Guid>(
                name: "user_id",
                table: "rbac_user_roles",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldComment: "Identificador único del usuario asociado.");

            migrationBuilder.AlterColumn<string>(
                name: "name",
                table: "rbac_roles",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldComment: "Nombre único del rol de seguridad.");

            migrationBuilder.AlterColumn<bool>(
                name: "is_active",
                table: "rbac_roles",
                type: "boolean",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "boolean",
                oldComment: "Indica si el rol está habilitado en el sistema.");

            migrationBuilder.AlterColumn<string>(
                name: "description",
                table: "rbac_roles",
                type: "character varying(250)",
                maxLength: 250,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(250)",
                oldMaxLength: 250,
                oldComment: "Explicación corta de las capacidades y responsabilidades del rol.");

            migrationBuilder.AlterColumn<Guid>(
                name: "id",
                table: "rbac_roles",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldComment: "Identificador único del rol.");

            migrationBuilder.AlterColumn<bool>(
                name: "is_active",
                table: "rbac_permissions",
                type: "boolean",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "boolean",
                oldComment: "Indica si el permiso está activo y habilitado para control de accesos.");

            migrationBuilder.AlterColumn<string>(
                name: "description",
                table: "rbac_permissions",
                type: "character varying(250)",
                maxLength: 250,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(250)",
                oldMaxLength: 250,
                oldComment: "Descripción legible del propósito de este permiso en la aplicación.");

            migrationBuilder.AlterColumn<string>(
                name: "code",
                table: "rbac_permissions",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldComment: "Código técnico granular único del permiso usado en validaciones (ej: 'collectors.credentials.generate').");

            migrationBuilder.AlterColumn<Guid>(
                name: "id",
                table: "rbac_permissions",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldComment: "Identificador único del permiso.");
        }
    }
}
