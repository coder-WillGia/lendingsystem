# Arquitectura de Autenticación de APK (LoginApk)

Este documento técnico describe detalladamente el flujo de autenticación, las medidas de seguridad de vinculación de dispositivos, y la arquitectura técnica del módulo **LoginApk** en el sistema de préstamos. Está diseñado para guiar a los desarrolladores en la comprensión del control de accesos móviles.

---

## 1. Introducción y Flujo Funcional

El proceso de autenticación de la APK móvil está diseñado para operar de manera transparente para el cobrador. **La APK no dispone de una pantalla de login tradicional con usuario y contraseña.**

Al aprovisionar un nuevo cobrador, el Administrador genera una credencial de APK preautorizada. Esta credencial se embebe de forma única y automatizada dentro del código compilado de la APK destinada a ese cobrador específico. Cuando la aplicación se inicia por primera vez en el dispositivo, se autentica automáticamente contra el backend mediante el endpoint `POST /api/v1/auth/login-apk`.

### Diagrama del Flujo de Onboarding y Activación:
```text
  Administrador
       │
       ▼ (Crear Cobrador)
  CreateCollector ────────► Genera CollectorAppCredential
       │
       ▼ (Compilar y Embeber Credencial)
  APK Personalizada para el Cobrador
       │
       ▼ (Instalar en Celular)
  Primer Inicio de la APK ────────► Genera automáticamente 'installationId' (UUID)
                                   Obtiene especificaciones de hardware y versión
                                   Llama a POST /api/v1/auth/login-apk
                                   Establece el Device Binding (Bloqueo lógico)
```

---

## 2. Especificación del Endpoint

* **Ruta:** `POST /api/v1/auth/login-apk`
* **Acceso:** Público / Anónimo (Validado mediante firma HMAC de la credencial en el body)

### Cuerpo de la Petición (Request JSON):
```json
{
  "credential": "LSC_live_iJUbX3_QkXp4v1K75StCvl26Ia7FZ5CYWW3A_JjSTM",
  "installationId": "d744b82d-88b9-4a9f-a0bb-d6023ea9a1b6",
  "deviceName": "Samsung Galaxy S23",
  "deviceModel": "SM-G998B",
  "platform": "Android",
  "appVersion": "1.0.0",
  "appBuildNumber": 45
}
```

### Respuesta del Servidor (Response JSON - 200 OK):
```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIi...",
  "refreshToken": "df5e8c18-971a-4ab2-8e7c-48c5a27891bf",
  "expiresAt": "2026-07-06T03:53:16Z",
  "collector": {
    "id": "019f34b3-584a-7151-ae94-5e09422db7c2",
    "fullName": "Juan Cobrador",
    "email": "juan.cobrador@empresa.com",
    "tenantId": "94c597f4-882f-4f43-80e0-4514afb0c665",
    "role": "Collector"
  },
  "permissions": [
    "loans.read",
    "payments.create",
    "cashmovements.create"
  ],
  "app": {
    "updateRequired": false,
    "latestVersion": "1.0.0",
    "downloadUrl": null
  }
}
```

---

## 3. Lógica de Seguridad y Validaciones

Cuando el backend recibe la petición a través de `LoginApkService`, ejecuta las siguientes validaciones y controles dentro de una **única transacción SQL atómica**:

### 1. Hash Criptográfico HMAC-SHA256
La credencial plana enviada (`LSC_live_...`) nunca se compara directamente. El sistema calcula su firma HMAC-SHA256 utilizando la clave secreta del servidor `APK_CREDENTIAL_SECRET` y busca en base de datos únicamente comparando contra el `credential_hash`. Esto evita ataques de temporización e inyección.

### 2. Validación de Estado y Expiración
El sistema valida que la credencial esté activa (`status == 'Active'`). Si su estado es `Revoked`, `Expired` o `Rotated`, responde `401 Unauthorized`. Si el registro tiene una fecha `ExpiresAt` configurada y ya pasó, la lógica de dominio la actualiza inmediatamente a `Expired` en la base de datos, confirma los cambios y devuelve `401 Unauthorized`.

### 3. Mecanismo de Device Binding (Bloqueo de Dispositivo)
Esta medida previene que una misma credencial se use en múltiples dispositivos:
* **Primer Inicio (Vinculación):** Si la columna `installation_id` de la credencial en la base de datos es `NULL`, se asocia y guarda el `installationId` provisto por el celular. A partir de este momento, la credencial queda bloqueada lógicamente a este identificador.
* **Siguientes Inicios:** Si la credencial ya tiene un `installation_id` enlazado, se verifica que coincida exactamente con el de la petición. Si no coincide, se rechaza inmediatamente con un código HTTP **`401 Unauthorized`**, el código técnico **`DEVICE_ALREADY_BOUND`** y el mensaje: *"Esta APK ya se encuentra vinculada a otro dispositivo."*

### 4. Validación de Identidad y Roles (RBAC)
Se verifica que la cuenta del usuario vinculada al cobrador exista, no esté dada de baja (`IsDeleted`) y que se encuentre activa (`IsActive`). Además, se valida en caliente que posea asignado el rol inmutable **`Collector`**.

### 5. Control de Sesión Única
Antes de emitir nuevos tokens, el sistema revoca automáticamente todas las sesiones abiertas previas del cobrador en la tabla `user_sessions` (estableciendo `is_active = false` y registrando el `revoked_at`). Esto asegura que el cobrador solo pueda tener **una sesión activa a la vez**.

---

## 4. Estructura de Tokens

### JWT (Token de Acceso)
Se genera un token JWT firmado mediante algoritmos de clave simétrica de alta seguridad, que expira por defecto en 8 horas. Contiene los siguientes claims:
* `sub`: ID único del usuario asociado.
* `email` y `name`: Metadatos del operador.
* `tenant_id`: ID de la empresa para garantizar aislamiento multi-tenant en peticiones subsecuentes.
* `role`: Rol del usuario (`Collector`).
* `permissions`: Listado granular de permisos asignados del rol de la base de datos.
* `jti`: Identificador único de sesión (`sessionId`).
* `collector_id`: Identificador de perfil operativo del cobrador (inyectado como claim adicional).

### Refresh Token (SessionId)
El token de refresco de sesión móvil corresponde directamente al UUID `SessionId` generado y guardado en la tabla `user_sessions`. Esto permite renovar el token JWT de manera rápida consultando directamente el estado activo de la fila en la tabla de sesiones.

---

## 5. Auditoría y Control de Versiones

### Actualización de Auditoría
En cada inicio de sesión exitoso, el sistema actualiza de forma automática los metadatos de auditoría de la credencial en `collector_app_credentials`:
* `last_used_at` y `updated_at`: Registra la última actividad.
* `last_version_check_at`: Fecha y hora del control de versiones.
* Metadatos de hardware: Sobrescribe el nombre del dispositivo, modelo, sistema operativo, versión y compilación de la APK instalada.

### Comprobación de Versiones de la APK
El endpoint incorpora en el nodo `app` la estructura inicial de comprobación de actualizaciones móviles:
* `updateRequired`: Si es `true`, la APK forzará la actualización bloqueando operaciones locales.
* `latestVersion` y `downloadUrl`: Provee el número de versión disponible y la URL de descarga directa de la APK en la nube.

---

## 6. Diagramas Técnicos

### 1. Diagrama de Secuencia

```mermaid
sequenceDiagram
    autonumber
    actor APK as Aplicación Móvil (APK)
    participant API as WebApi (Endpoint)
    participant Hand as LoginApkHandler (MediatR)
    participant Serv as LoginApkService
    participant Hasher as CredentialHasher (HMAC)
    participant DB as Base de Datos (Postgres)
    participant Gen as TokenGenerator (JWT)

    APK->>API: POST /api/v1/auth/login-apk (request body)
    API->>Hand: Send(LoginApkCommand)
    Hand->>Serv: LoginApkAsync()
    activate Serv
    Serv->>Hasher: HashCredential(plainText)
    Hasher-->>Serv: credential_hash
    Serv->>DB: Obtener credencial activa por hash
    DB-->>Serv: Credencial (CollectorAppCredential)
    
    Note over Serv,DB: Iniciar Transacción SQL
    
    alt Credencial Expirada
        Serv->>DB: Expire() + Guardar
        Serv-->>APK: 401 Unauthorized (Expirado)
    end

    alt Device Binding Falla
        Serv-->>APK: 401 Unauthorized { Code: DEVICE_ALREADY_BOUND }
    end

    Serv->>DB: Actualizar metadatos de dispositivo e inicio en la credencial
    Serv->>DB: Obtener User con Roles y Perfil Collector
    DB-->>Serv: User & Collector entities
    Serv->>DB: Revocar sesiones móviles activas previas en 'user_sessions'
    Serv->>DB: Guardar nueva sesión (user_sessions)
    
    Serv->>DB: Confirmar Transacción (Commit)
    deactivate Serv
    
    Serv->>Gen: Generate(User, Roles, Permissions, SessionId, CollectorId)
    Gen-->>Serv: accessToken, expiresAt
    Serv-->>API: Result.Success(LoginApkResult)
    API-->>APK: 200 OK { accessToken, refreshToken, collector, permissions, app }
```

### 2. Diagrama de Flujo

```mermaid
flowchart TD
    Start([Inicio Login APK]) --> ValInputs[Validar campos obligatorios]
    ValInputs --> Hasher[Calcular HMAC-SHA256 del token plano]
    Hasher --> FindHash{¿Existe credencial activa con ese hash?}
    FindHash -- No --> ErrCred[Retornar 401 Credenciales Inválidas]
    FindHash -- Sí --> CheckExp{¿Ha expirado?}
    
    CheckExp -- Sí --> ExpireDb[Actualizar estado a Expired en DB]
    ExpireDb --> ErrExp[Retornar 401 Credencial Expirada]
    CheckExp -- No --> Binding{¿Tiene installation_id registrado?}
    
    Binding -- No --> SaveBind[Vincular y Guardar installation_id]
    Binding -- Sí --> MatchBind{¿Coincide con el enviado?}
    
    MatchBind -- No --> ErrBind[Retornar 401 { Code: DEVICE_ALREADY_BOUND }]
    MatchBind -- Sí --> SaveBind
    
    SaveBind --> LoadUser[Cargar User con Roles y Perfil de Cobrador]
    LoadUser --> ValUser{¿Usuario y Perfil activos con Rol 'Collector'?}
    
    ValUser -- No --> ErrUser[Retornar 401 Cuenta Inválida]
    ValUser -- Sí --> TxBegin[Iniciar Transacción SQL]
    
    TxBegin --> RevokeOld[Revocar sesiones antiguas del usuario]
    RevokeOld --> InsSession[Insertar nueva sesión en 'user_sessions']
    InsSession --> TxCommit[Confirmar Transacción - Commit]
    
    TxCommit --> GenJwt[Generar JWT con claim 'collector_id']
    GenJwt --> Resp[Retornar JSON con AccessToken, RefreshToken, Collector y App Status]
```

### 3. Diagrama de Arquitectura de Capas (LoginApk)

```mermaid
flowchart TD
    subgraph WebApi Layer
        Endpoint[LoginApkEndpoint]
    end

    subgraph Application Layer
        Command[LoginApkCommand]
        Handler[LoginApkHandler]
        Service[LoginApkService]
    end

    subgraph Domain Layer
        IService[ILoginApkService]
        IGen[ITokenGenerator]
        IHasher[ICredentialHasher]
        Entities[User / CollectorAppCredential / UserSession Entities]
    end

    subgraph Infrastructure Layer
        TokenGen[JwtTokenGenerator]
        HashService[HmacSha256CredentialHasher]
        Repos[Repositories & DbContext]
    end

    Endpoint -->|Envía Command| Handler
    Handler -->|Invoca| IService
    Service -.->|Implementa| IService
    Service -->|Genera JWT| IGen
    Service -->|Calcula Hash| IHasher
    TokenGen -.->|Implementa| IGen
    HashService -.->|Implementa| IHasher
    Service -->|Persistencia y Sesiones| Repos
```
