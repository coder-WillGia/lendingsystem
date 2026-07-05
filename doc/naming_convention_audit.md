# Informe de Auditoría Técnica: Convenciones de Nomenclatura del Proyecto

**Fecha:** 5 de Julio de 2026  
**Proyecto:** LendingSystem (Sistema de Préstamos y Cobros)  
**Autor:** Antigravity Coding Assistant  

---

## 1. Análisis de Capas y Convenciones Utilizadas

### Capa 1: Base de Datos PostgreSQL
* **Nombres de Tablas:** **`snake_case`** (ej: `users`, `collectors`, `collector_app_credentials`, `user_sessions`). Es consistente en todo el esquema.
* **Nombres de Columnas:** **Mixta (Inconsistente)**. 
  * La gran mayoría utiliza `snake_case` (ej: `tenant_id`, `full_name`, `credential_hash`).
  * Sin embargo, debido a mapeos automáticos de EF Core, se introdujeron columnas en **`PascalCase`** en la tabla `collector_app_credentials` (ej: `AppBuildNumber`, `AppVersion`, `DeviceModel`, `LastVersionCheckAt`, `Platform`, `RevokedByUserId`).
* **Nombres de Índices y Constraints:** **Mixta (`PascalCase` + `snake_case`)**.
  * Claves Primarias: `PK_tableName` (ej: `PK_collector_app_credentials`).
  * Claves Foráneas: `FK_tablaOrigen_tablaDestino_columnaFK` (ej: `FK_collector_app_credentials_users_user_id`).
  * Índices únicos: `IX_tableName_columnName` (ej: `IX_collector_app_credentials_credential_hash`).

### Capa 2: Backend (.NET / C#)
* **Entidades, Propiedades, Clases, Enums, Value Objects, DTOs, Commands, Handlers, Repositories:** **`PascalCase`** de forma consistente.
  * Sigue fielmente la convención oficial de diseño de C# y .NET (ej: `CollectorAppCredential`, `AppPlatform`, `LoginApkCommand`).
* **Interfaces:** **`PascalCase` con prefijo "I"** (ej: `ICollectorAppCredentialRepository`, `IAppVersionRepository`).
* **Variables internas y parámetros:** **`camelCase`** (ej: `cancellationToken`, `credentialPlainText`).

### Capa 3: Entity Framework Core
* **EntityTypeConfiguration:** **Mixto (Explícito y Automático)**.
  * Para las tablas base, se definió un mapeo explícito con `.ToTable("nombre_tabla")` y `.HasColumnName("nombre_columna")` traduciendo el PascalCase de C# a snake_case de Postgres.
  * Para las nuevas columnas incorporadas en `CollectorAppCredential` (`AppBuildNumber`, `AppVersion`, `DeviceModel`, `Platform`, `LastVersionCheckAt`, `RevokedByUserId`), se omitieron los mapeos explícitos `.HasColumnName(...)` en el archivo de configuración. EF Core resolvió de forma automática estas columnas usando la convención C# (`PascalCase`) directamente en las tablas de Postgres.

### Capa 4: API REST
* **JSON Serializado (Payloads HTTP):** **`camelCase`**.
  * Por defecto, System.Text.Json en ASP.NET Core minimal APIs serializa las salidas y recibe los inputs en `camelCase` (ej: `credential`, `installationId`, `deviceName`).
* **DTOs de Entrada/Salida en C#:** Propiedades estructuradas en **`PascalCase`** que se mapean de forma automática a `camelCase` al serializarse.

### Capa 5: Frontend Blazor y Flutter
* **Blazor Frontend (C#):**
  * Clases, Modelos y Propiedades utilizan **`PascalCase`** de forma consistente con las directrices de C#. El deserializador de JSON está configurado para no distinguir entre mayúsculas y minúsculas (`PropertyNameCaseInsensitive = true`), lo que permite que el `camelCase` del backend mapee de forma limpia en los modelos.
* **Flutter Mobile (Dart):**
  * Clases en **`PascalCase`** (`MyHomePage`, `MyApp`).
  * Propiedades, métodos y variables en **`camelCase`** (ej: `installationId`, `appVersion`). Sigue las convenciones oficiales de la comunidad de Dart/Flutter.

---

## 2. Consistencia y Elementos que Rompen la Convención

Existe una buena consistencia vertical en el proyecto:
* C# (Backend + Frontend Blazor) = **PascalCase**
* Dart (Flutter Mobile) = **camelCase**
* REST API (JSON) = **camelCase**
* PostgreSQL (Base de datos) = **snake_case**

### Elementos que Rompen la Convención:
El único punto de ruptura está en la tabla **`collector_app_credentials`** de PostgreSQL, donde conviven columnas en `snake_case` (`credential_hash`, `installation_id`) con columnas en `PascalCase` (`AppBuildNumber`, `AppVersion`, `DeviceModel`, `LastVersionCheckAt`, `Platform`, `RevokedByUserId`).

---

## 3. Recomendaciones Arquitectónicas

### Qué Mantener:
1. **PascalCase** en el backend C# e interfaces Blazor.
2. **camelCase** en la serialización JSON de la API y en el código de Flutter.
3. **snake_case** en los nombres de tablas y columnas de PostgreSQL.

### Qué Cambiar:
* Normalizar las columnas PascalCase de la base de datos PostgreSQL en la tabla `collector_app_credentials`. Deberían renombrarse de la siguiente manera:
  * `AppBuildNumber` ➔ `app_build_number`
  * `AppVersion` ➔ `app_version`
  * `DeviceModel` ➔ `device_model`
  * `LastVersionCheckAt` ➔ `last_version_check_at`
  * `Platform` ➔ `platform`
  * `RevokedByUserId` ➔ `revoked_by_user_id`

Para lograr esto en el código C#, es necesario agregar explícitamente el `.HasColumnName("nombre_en_snake_case")` en `CollectorAppCredentialEntityConfiguration.cs` para estas propiedades.

---

## 4. Análisis de Riesgo y Decisión de Normalización

* **Riesgo del Cambio Actual:** **Muy Bajo / Despreciable**.
  * La funcionalidad de credenciales de la APK de cobrador y el control de versiones aún está en fase de desarrollo local y no ha sido desplegada a producción ni consumida por clientes reales en el móvil.
  * Corregir el mapeo de base de datos ahora previene inconsistencias futuras en las consultas y reportes directos en SQL (DBeaver/psql).
* **Conclusión:** **Conviene normalizar todo el proyecto**.
  * Es altamente recomendable realizar este ajuste ahora mismo. Mantener una base de datos con columnas mixtas (`snake_case` y `PascalCase` mezclados en la misma tabla) introduce deuda técnica, incomoda la redacción de scripts SQL puros y rompe la consistencia del esquema relacional.
