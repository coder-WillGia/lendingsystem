# Documento Maestro: Autenticación de APK Embebida en el Backend

> **Único documento técnico oficial de referencia para el backend.**  
> Este documento representa de manera exacta el estado real de la arquitectura del backend .NET y define lo que está implementado y lo que está pendiente de implementación.

---

## 1. Arquitectura del Backend

El backend está estructurado bajo los principios de la **Arquitectura Hexagonal (Puertos y Adaptadores)** combinada con **Vertical Slices (Modularización por Características)**. Cada módulo funcional está aislado y expone puertos (interfaces) para interactuar con otros módulos y la infraestructura.

### 1.1 Módulos Relacionados con la APK Móvil
- **Collectors**: Administra la información básica, provisión y perfil de los cobradores.
- **CollectorAppCredentials**: Administra las claves de seguridad criptográficas para las APKs, la vinculación a hardware (Device Binding), y las revocaciones.
- **Auth**: Gestiona el control de acceso general, el sistema RBAC (roles y permisos), la emisión de tokens JWT y la administración de sesiones activas.
- **AppVersions**: Almacena las versiones y compilaciones oficiales de la APK móvil para controlar las actualizaciones del cliente.

---

## 2. Estructura de Datos (Tablas y Entidades)

Las siguientes tablas en PostgreSQL soportan directamente la funcionalidad de autenticación móvil:

```
                  ┌──────────────────────────────┐
                  │            users             │
                  └──────────────┬───────────────┘
                                 │ 1
                                 │
                                 │ 1
                  ┌──────────────▼───────────────┐
                  │          collectors          │
                  └──────────────┬───────────────┘
                                 │ 1
                                 │
                                 │ 0..*
                  ┌──────────────▼───────────────┐
                  │  collector_app_credentials   │
                  └──────────────────────────────┘
```

### 2.1 Tabla `users`
Almacena las cuentas de usuario generales del sistema.
- `id` (uuid, PK)
- `tenant_id` (uuid, FK, nullable para superadmins)
- `full_name` (varchar(150))
- `email` (varchar(150), Unique)
- `password_hash` (text)
- `is_active` (boolean)
- `is_deleted` (boolean)

### 2.2 Tabla `collectors`
Almacena el perfil del cobrador vinculado a su usuario.
- `id` (uuid, PK)
- `tenant_id` (uuid, FK)
- `user_id` (uuid, FK, Unique)
- `phone_number` (varchar(20))
- `is_active` (boolean)
- `is_deleted` (boolean)

### 2.3 Tabla `collector_app_credentials`
Gestiona la llave secreta hash de la APK de cada cobrador y el dispositivo en el que se activó.
- `id` (uuid, PK)
- `collector_id` (uuid, FK)
- `user_id` (uuid, FK)
- `tenant_id` (uuid, FK)
- `credential_hash` (varchar(256), Unique): Hash HMAC-SHA256 de la credencial en texto plano.
- `credential_prefix` (varchar(16)): Primeros 16 caracteres de la credencial en texto plano (para auditoría visual).
- `status` (varchar(20)): Estado actual (`Active`, `Revoked`, `Expired`, `Rotated`).
- `credential_version` (integer): Versión de la credencial (inicia en 1 y se incrementa en cada rotación).
- `rotation_reason` (varchar(100), nullable)
- `installation_id` (uuid, nullable): Identificador único de instalación en el dispositivo (Device Binding).
- `device_name` (text, nullable): Nombre del dispositivo reportado por la app (ej. "Samsung Galaxy S23").
- `device_model` (varchar(80), nullable): Modelo del dispositivo (ej. "SM-G998B").
- `platform` (varchar(20), nullable): Sistema operativo del dispositivo móvil (`Android`, `iOS`).
- `app_version` (varchar(30), nullable): Versión semántica de la APK ejecutada (ej. "1.0.0").
- `app_build_number` (integer, nullable): Número de build interno de la APK compilada.
- `expires_at` (timestamptz, nullable)
- `revoked_at` (timestamptz, nullable)
- `last_used_at` (timestamptz, nullable)
- `last_version_check_at` (timestamptz, nullable)
- `created_by_user_id` (uuid, FK, nullable)
- `revoked_by_user_id` (uuid, FK, nullable)

### 2.4 Tabla `rbac_user_roles`
Asocia los usuarios con sus roles para la inyección de permisos.
- `user_id` (uuid, PK, FK)
- `role_id` (uuid, PK, FK)

### 2.5 Tabla `user_sessions`
Registra las sesiones de usuario para la validación de tokens y el cierre forzado de sesión.
- `id` (uuid, PK)
- `user_id` (uuid, FK)
- `session_id` (uuid, Unique): Identificador de sesión mapeado como el Refresh Token.
- `expires_at` (timestamptz)
- `revoked_at` (timestamptz, nullable)
- `is_active` (boolean)
- `device_id` (text, nullable)
- `device_name` (text, nullable)

### 2.6 Tabla `app_versions`
Almacena el registro de compilaciones oficiales de la APK.
- `id` (uuid, PK)
- `platform` (varchar(20)): Sistema operativo.
- `version` (varchar(30)): Versión semántica.
- `build_number` (integer): Número de build.
- `download_url` (text): Enlace de descarga del binario genérico.
- `file_hash` (varchar(256)): Firma hash del APK publicado.
- `changelog` (text)
- `is_required` (boolean): Indica si la actualización es obligatoria.
- `is_active` (boolean)
- `created_by_user_id` (uuid, FK, nullable)
- `published_at` (timestamptz, nullable)

---

## 3. Flujos Técnicos

### 3.1 Creación de Cobrador
El flujo nace en el panel de administración cuando se registra un nuevo cobrador. En esta etapa, el cobrador es creado sin credencial móvil alguna.

```mermaid
sequenceDiagram
    autonumber
    participant Admin as Panel Administrador (Web)
    participant API as WebAPI (POST /api/v1/tenant/collectors)
    participant Service as CollectorProvisioningService
    participant DB as Base de Datos (PostgreSQL)

    Admin->>API: POST /api/v1/tenant/collectors { fullName, email, phoneNumber }
    API->>Service: ProvisionCollectorAsync()
    Note over Service: Abre transacción SQL atómica
    Service->>DB: Insert user (PasswordHash aleatorio)
    Service->>DB: Insert rbac_user_roles (Role "Collector")
    Service->>DB: Insert collector (Profile)
    Note over Service: Confirma transacción SQL (Commit)
    Service-->>API: Retorna CreateCollectorResult
    API-->>Admin: HTTP 201 Created { collector: {...} }
```

### 3.2 Generación de Credencial Móvil y Rotación
La credencial móvil es generada de manera explícita cuando el administrador activa el acceso para el cobrador o cuando requiere rotar/regenerar una credencial existente.

```mermaid
sequenceDiagram
    autonumber
    participant Admin as Panel Administrador (Web)
    participant API as WebAPI (POST /api/v1/tenant/collectors/{collectorId}/app-credentials)
    participant Service as GenerateCollectorAppCredentialHandler
    participant Gen as CollectorCredentialGenerator
    participant DB as Base de Datos (PostgreSQL)

    Admin->>API: POST /api/v1/tenant/collectors/{collectorId}/app-credentials
    API->>Service: Handle()
    Note over Service: Abre transacción SQL
    Service->>DB: Buscar credenciales anteriores y marcar como Revoked (si existen)
    Service->>Gen: Generate()
    Note over Gen: Crea 32 bytes criptográficos seguros<br/>Token: LSC_live_[randomBytes]
    Gen-->>Service: (PlainText, Prefix, HMAC-SHA256 Hash)
    Service->>DB: Insert collector_app_credentials (Hash, Prefix, Status=Active, Version=next)
    Note over Service: Confirma cambios (Commit)
    Service-->>API: Retorna GenerateCollectorAppCredentialResult
    API-->>Admin: HTTP 200 OK { collectorId, userId, credentialPlainText, credentialPrefix, credentialVersion, status }
    Note over Admin: Muestra la credencial en texto plano una sola vez.
```

**Nota de Seguridad:** La credencial en texto plano (`LSC_live_...`) solo vive en memoria durante el procesamiento de la petición y en la respuesta HTTP inmediata. El backend únicamente persiste su hash HMAC-SHA256.

### 3.3 Autenticación de APK (`login-apk`) y Lazy Device Binding
La APK móvil realiza un inicio de sesión sin intervención del usuario (sin usuario ni contraseña).

```mermaid
sequenceDiagram
    autonumber
    participant APK as Dispositivo Móvil (APK)
    participant API as WebAPI (POST /api/v1/auth/login-apk)
    participant Service as LoginApkService
    participant Hasher as HmacSha256CredentialHasher
    participant DB as Base de Datos (PostgreSQL)
    participant JWT as TokenGenerator

    APK->>API: POST /api/v1/auth/login-apk { credential, installationId, deviceModel... }
    API->>Service: LoginApkAsync()
    Service->>Hasher: HashCredential(credential)
    Hasher-->>Service: credential_hash (HMAC-SHA256)
    Service->>DB: GetActiveByCredentialHashAsync(hash)
    DB-->>Service: Credential Entity

    alt Credencial no encontrada, inactiva o expirada
        Service-->>API: Result.Failure(Unauthorized)
        API-->>APK: HTTP 401 Unauthorized
    else Credencial activa
        alt Device Binding: installation_id ya registrado en BD
            Note over Service: DB.installation_id != Request.installationId
            Service-->>API: Result.Failure("DEVICE_ALREADY_BOUND")
            API-->>APK: HTTP 401 Unauthorized
        else Primer uso: installation_id es null en BD
            Note over Service: Vinculación perezosa (Lazy Device Binding)
            Service->>DB: Update (Guardar installationId y metadatos)
        end

        Service->>DB: RevokeAllUserSessionsAsync(userId)
        Service->>DB: Insert new UserSession (expiresAt = 8h)
        Service->>JWT: Generate(user, roles, permissions, sessionId, collectorId)
        JWT-->>Service: JWT Token
        Service->>DB: SaveChangesAsync()
        Service-->>API: LoginApkResult
        API-->>APK: HTTP 200 OK { accessToken, refreshToken, collector, permissions, app }
    end
```

### 3.4 Inyección de Claims en el JWT
El token JWT generado para la APK contiene los siguientes claims:
- `sub`: Identificador único de usuario (`users.id`).
- `email`: Correo del cobrador.
- `name`: Nombre completo del cobrador.
- `tenant_id`: Identificador del tenant.
- `collector_id`: Identificador único de cobrador (`collectors.id`).
- `role`: `"Collector"`.
- `permissions`: Listado de códigos de permisos asignados al rol `"Collector"`.

### 3.5 Revocación Administrativa de Acceso
El administrador puede revocar una credencial inmediatamente para bloquear la aplicación (por ejemplo, en caso de despido o suspensión).
1. Se llama al endpoint: `POST /api/v1/tenant/collectors/{collectorId}/app-credentials/revoke`.
2. El caso de uso `RevokeCollectorAppCredentialHandler` marca el estado de la credencial activa como `Revoked` y escribe `revoked_at` en base de datos.
3. Se invoca a `RevokeAllUserSessionsAsync(userId)`. Esto elimina todas las sesiones activas en la tabla `user_sessions`.
4. En la próxima petición de la APK, el middleware de autorización del backend rechazará el JWT debido a que la sesión (`session_id`/`jti`) asociada en la base de datos ya no está activa, bloqueando la app inmediatamente sin esperar a la expiración natural del JWT.

### 3.6 Control de Versiones de la Aplicación
El control de versiones es parcial en esta fase del backend:
- La tabla `app_versions` existe y está mapeada.
- En la respuesta de `login-apk`, el objeto `app` que retorna el backend está temporalmente hardcodeado:
  ```json
  "app": {
      "updateRequired": false,
      "latestVersion": "1.0.0",
      "downloadUrl": null
  }
  ```
- La infraestructura para validar versiones contra la base de datos está lista en `IAppVersionRepository`, pero la lógica para forzar la actualización está pendiente de ser integrada al servicio de login en una fase posterior.

---

## 4. Endpoints del Backend Existentes

### 4.1 Crear Cobrador
- **Ruta**: `POST /api/v1/tenant/collectors`
- **Permiso RBAC requerido**: `collectors.manage`
- **Request Body**:
  ```json
  {
    "fullName": "Juan Cobrador",
    "email": "juan.cobrador@empresa.com",
    "phoneNumber": "987654321"
  }
  ```
- **Response Body (201 Created)**:
  ```json
  {
    "collector": {
      "id": "019f3829-3799-7b12-84a3-3b8a0ab18a8a",
      "userId": "ebf6481c-0805-489f-b0eb-4f58c5b39ccf",
      "tenantId": "62e0d578-ad90-4334-a1f5-cbdb9ab725c9",
      "fullName": "Juan Cobrador",
      "email": "juan.cobrador@empresa.com",
      "phoneNumber": "987654321",
      "role": "Collector",
      "status": "Active",
      "createdAt": "2026-07-07T02:02:07Z"
    }
  }
  ```

### 4.2 Generar / Rotar Credencial Móvil
- **Ruta**: `POST /api/v1/tenant/collectors/{collectorId}/app-credentials`
- **Permiso RBAC requerido**: `collectors.credentials.generate`
- **Request Body**:
  ```json
  {
    "rotationReason": "ManualRotation"
  }
  ```
- **Response Body (200 OK)**:
  ```json
  {
    "collectorId": "019f3829-3799-7b12-84a3-3b8a0ab18a8a",
    "userId": "ebf6481c-0805-489f-b0eb-4f58c5b39ccf",
    "credentialPlainText": "LSC_live_9X...Y",
    "credentialPrefix": "LSC_live_9X",
    "credentialVersion": 1,
    "status": "Active"
  }
  ```

### 4.3 Revocar Credencial
- **Ruta**: `POST /api/v1/tenant/collectors/{collectorId}/app-credentials/revoke`
- **Permiso RBAC requerido**: `collectors.credentials.revoke`
- **Request Body**:
  ```json
  {
    "rotationReason": "AdministrativeReset"
  }
  ```
- **Response Body (200 OK)**:
  ```json
  {
    "message": "La credencial de la APK para el cobrador ha sido revocada exitosamente. El acceso al sistema ha sido bloqueado de inmediato.",
    "collectorId": "019f3829-3799-7b12-84a3-3b8a0ab18a8a",
    "userId": "ebf6481c-0805-489f-b0eb-4f58c5b39ccf",
    "status": "Revoked",
    "revokedAt": "2026-07-07T12:00:00Z"
  }
  ```

### 4.4 Restaurar Credencial (Rehabilitación)
- **Ruta**: `POST /api/v1/tenant/collectors/{collectorId}/app-credentials/restore`
- **Permiso RBAC requerido**: `collectors.credentials.restore`
- **Request Body**:
  ```json
  {}
  ```
- **Response Body (200 OK)**:
  ```json
  {
    "message": "La credencial de la APK para el cobrador ha sido restaurada exitosamente. El acceso al sistema ha sido restablecido.",
    "collectorId": "019f3829-3799-7b12-84a3-3b8a0ab18a8a",
    "userId": "ebf6481c-0805-489f-b0eb-4f58c5b39ccf",
    "status": "Active",
    "restoredAt": "2026-07-07T12:00:00Z"
  }
  ```

### 4.5 Autenticación de APK (Login APK)
- **Ruta**: `POST /api/v1/auth/login-apk`
- **Permiso RBAC requerido**: Ninguno (Público)
- **Request Body**:
  ```json
  {
    "credential": "LSC_live_8WZpq4F1SsX_v4EG1LE6_TeoJ8g8kNBgW2BKWA4-NWg",
    "installationId": "d744b82d-88b9-4a9f-a0bb-d6023ea9a1b6",
    "deviceName": "Samsung Galaxy S23",
    "deviceModel": "SM-G998B",
    "platform": "Android",
    "appVersion": "1.0.0",
    "appBuildNumber": 45
  }
  ```
- **Response Body (200 OK)**: Retorna el JWT token y metadatos detallados del cobrador y permisos asociados.

---

## 5. PENDIENTE DE IMPLEMENTACIÓN

Las siguientes características y componentes **NO** están presentes en el backend actual y su desarrollo está proyectado para etapas posteriores del proyecto:

### 5.1 En el Backend (.NET)
- **Validación Activa de Versiones**: Modificación de `LoginApkService` para verificar la versión del request contra la tabla `app_versions` y retornar `updateRequired: true` si es obligatoria.
- **Preparación de Abstracciones de Compilación**: Interfaces y DTOs en la capa Core de la aplicación para desacoplar el futuro build system.

### 5.2 En la Aplicación Móvil (Flutter)
- **Conectividad HTTP**: Implementación de clientes y repositorios que consuman `/api/v1/auth/login-apk`.
- **Integración con LauncherController**: Control de flujo real en el splash de la aplicación que procese el login automático y maneje la navegación directa a la pantalla principal.
- **Persistencia Segura**: Escritura y lectura del JWT y Refresh Token en `flutter_secure_storage`.
- **Pantalla de Error / Bloqueo**: UI para mostrar mensaje cuando las credenciales no son válidas o están deshabilitadas.
- **Lógica de Actualización de APK**: Integración del flujo de descarga automática e instalación silenciosa del APK al detectar actualizaciones obligatorias.

### 5.3 En la Infraestructura de Generación (Build System)
- **GitHub Actions Build Pipeline**: Automatización que ejecute `flutter build apk --release` inyectando los parámetros `--dart-define` de credencial, versión, API y vinculaciones.
- **Firma Automática**: Scripts e infraestructura para firmar el binario mediante Keystores del administrador.
- **Descarga Temporal**: Mecanismo en el backend para almacenar en memoria (con TTL de 15 minutos) el APK generado y descargarlo bajo demanda antes de destruirlo.
