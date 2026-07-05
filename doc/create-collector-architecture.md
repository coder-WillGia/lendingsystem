# Arquitectura del Proceso: Crear Cobrador (Create Collector)

Este documento técnico describe a detalle la arquitectura, el flujo de datos y las consideraciones de seguridad del proceso de **Creación de Cobradores** en el sistema de préstamos. Está diseñado como guía de inducción para nuevos desarrolladores del backend.

---

## CAPÍTULO 1: Objetivo del Módulo

El propósito de este módulo es permitir al Administrador de un Tenant dar de alta a un **Cobrador** en su equipo de trabajo. Este proceso debe habilitar de forma segura su posterior inicio de sesión y operación exclusiva desde la aplicación móvil (APK).

### Entidades y Responsabilidades

1. **User (Usuario):** Representa la cuenta de identidad global en el sistema. Almacena las credenciales de acceso (email y password_hash) y el Tenant al que pertenece. Todo cobrador requiere un `User` para poder ser autenticado en el sistema.
2. **Collector (Cobrador):** Representa el perfil operativo de trabajo en campo. Almacena metadatos específicos del cobrador (ej. número telefónico) y está vinculado mediante una relación 1:1 con un `User`.
3. **Role (Rol) y UserRole:** Define las capacidades de seguridad del usuario en base a RBAC (Role-Based Access Control). A un cobrador se le asigna el rol inmutable `"Collector"`.
4. **CollectorAppCredential (Credencial APK):** Es una llave criptográfica preautorizada asociada de forma única al cobrador. Permite que el dispositivo móvil del cobrador se autentique de forma segura sin requerir contraseña web tradicional.

---

## CAPÍTULO 2: Arquitectura del Módulo

El sistema implementa **Clean Architecture** estructurado con **Hexagonal Architecture** (Puertos y Adaptadores) y organizado mediante **Vertical Slicing** (rebanadas verticales por características/módulos).

```text
LendingSystem.Core (Domain & Application)
 └── Modules
      └── Collectors
           ├── Domain
           │    ├── Entities
           │    └── Services (ICollectorProvisioningService)
           └── Application
                └── UseCases
                     └── CreateCollector (Command, Handler, Result)

LendingSystem.Infrastructure (Puertos y Adaptadores)
 └── Modules
      ├── Collectors (Repositorios e inyección de dependencias)
      └── CollectorAppCredentials (Criptografía y hashing)

LendingSystem.WebApi (Controladores y Endpoints)
 └── Modules
      └── Collectors
           └── Api (CreateCollectorEndpoint)
```

### Responsabilidades por Capa

* **WebApi:** Recibe el request HTTP, extrae las claims de identidad y tenencia del JWT del administrador, valida la autorización (`collectors.manage`) y despacha el comando a través de MediatR. No contiene lógica de negocio.
* **Core (Application - Handler y Command):** Actúa como orquestador del caso de uso. Valida los datos de entrada mínimos y delega la lógica transaccional de aprovisionamiento en el servicio de aplicación.
* **Core (Domain / Application Services):** El `CollectorProvisioningService` implementa las reglas de negocio, valida restricciones (correos únicos, estados activos), genera la contraseña segura, invoca al creador de credenciales y asegura la persistencia atómica.
* **Infrastructure (Persistence & Security):** Implementa el acceso físico a base de datos (puertos de repositorios), la generación de hashes de contraseñas (Argon2) y la generación criptográfica de credenciales APK.

---

## CAPÍTULO 3: Flujo Completo del Proceso

Cuando un Administrador del sistema da de alta a un cobrador, se realiza el siguiente flujo de comunicación paso a paso:

1. **Dashboard:** El Administrador completa el formulario con `fullName`, `email`, y `phoneNumber` y presiona "Crear".
2. **Petición HTTP:** El frontend envía un `POST /api/v1/tenant/collectors` con el payload JSON. El token JWT del administrador viaja en las cabeceras.
3. **Endpoint:** El controlador valida el permiso `collectors.manage`, extrae el `tenantId` e `userId` del administrador desde los claims del token JWT, y envía el `CreateCollectorCommand`.
4. **Handler:** MediatR transfiere el comando a `CreateCollectorHandler`, quien invoca a `ICollectorProvisioningService`.
5. **ProvisioningService:** 
   * Valida la existencia y estado activo del Tenant.
   * Valida que el email no esté duplicado globalmente y que el teléfono no esté duplicado en el Tenant.
   * Abre una transacción de base de datos.
   * Solicita el hash de contraseña seguro a `IPasswordGenerator`.
   * Solicita la clave de acceso a `ICollectorCredentialGenerator`.
   * Inserta en base de datos el `User`, el `UserRole`, el `Collector` y la `CollectorAppCredential`.
   * Realiza el Commit de la transacción.
6. **Respuesta:** Retorna la información del cobrador creado y su credencial de activación estructurada en el siguiente formato JSON:

```json
{
  "collector": {
    "id": "019f3497-186b-7c84-8724-83ee04419534",
    "userId": "70aefc75-4470-427d-a19c-c4ab97537b4b",
    "tenantId": "94c597f4-882f-4f43-80e0-4514afb0c665",
    "fullName": "Juan Cobrador",
    "email": "juan.cobrador@empresa.com",
    "phoneNumber": "987654321",
    "role": "Collector",
    "status": "Active",
    "createdAt": "2026-07-05T18:25:56Z",
    "passwordHash": "$argon2id$v=19$m=65536,t=3,p=2$P0NUVVFC...",
    "sessionId": null
  },
  "credential": {
    "value": "LSC_live_BX9h9UFnYfzPZUGYam_g-6IHLG8brOIP7snHbf1PqKA",
    "prefix": "LSC_live_BX9h9UF",
    "version": 1,
    "status": "Active",
    "hash": "c1e08ed0fcf3ccd4d594906a51da1eb6d9d4c465182b786d2122d777f235f9f7"
  }
}
```

> [!IMPORTANT]
> **Aclaración sobre el Aprovisionamiento:** El proceso `CreateCollector` únicamente da de alta los registros en `users`, `rbac_user_roles`, `collectors` y `collector_app_credentials`. **NO** genera ninguna sesión (`user_sessions`), ni tokens JWT, ni Refresh Tokens (por eso el campo `sessionId` se retorna como `null`). La autenticación del cobrador se implementará posteriormente en el flujo de `LoginApk`.

---

## CAPÍTULO 4: Gestión de Transacciones (Atomicidad)

La creación de un cobrador involucra insertar registros en múltiples tablas relacionadas. Por tanto, es crítico que la operación sea **atómica** (se guarda todo o nada).

* **BeginTransaction:** Se abre un bloque transaccional antes de iniciar las escrituras.
* **Commit:** Si todas las entidades se crean y guardan con éxito en PostgreSQL, se confirma la transacción. En este punto, los datos se graban físicamente en el disco.
* **Rollback:** Si ocurre cualquier error o excepción (ej. error de red, violación de restricción en base de datos), se deshacen inmediatamente todas las inserciones del bloque. Esto evita estados inconsistentes, como tener un usuario creado sin su perfil de cobrador o credenciales móvil huérfanas.

---

## CAPÍTULO 5: Tablas Involucradas

### 1. `users`
* **Propósito:** Almacena la identidad global del usuario.
* **Claves:** `id` (PK), `tenant_id` (FK a `tenants`).
* **Campos clave:** `email` (único para login), `password_hash` (generada aleatoriamente), `is_active` (indica si la cuenta puede autenticarse).

### 2. `rbac_user_roles`
* **Propósito:** Asocia al usuario creado con el rol de seguridad correspondiente.
* **Campos clave:** `user_id` (FK a `users`), `role_id` (FK a `rbac_roles` con el ID del código de rol `"Collector"`).

### 3. `collectors`
* **Propósito:** Perfil del cobrador con información operativa.
* **Claves:** `id` (PK), `user_id` (FK 1:1 a `users`), `tenant_id` (FK a `tenants`).
* **Campos clave:** `phone_number` (número telefónico único por inquilino).

### 4. `collector_app_credentials`
* **Propósito:** Almacena las llaves preautorizadas de activación para la APK móvil.
* **Claves:** `id` (PK), `collector_id` (FK a `collectors`), `user_id` (FK a `users`), `tenant_id` (FK a `tenants`).
* **Campos clave:** 
  * `credential_hash`: HMAC-SHA256 de la credencial en texto plano.
  * `credential_prefix`: Prefijo legible de auditoría (primeros 16 caracteres).
  * `status`: Estado actual de la credencial (activo, revocado, etc.).
* **¿Qué NUNCA almacena?** La clave plana de la credencial (`LSC_live_...`). Solo el hash.

### 5. `user_sessions`
* **¿Por qué NO participa?** Esta tabla almacena sesiones de usuario y refresh tokens de accesos web y móviles activos. En este punto, el cobrador solo ha sido creado, pero **nunca ha iniciado sesión desde su dispositivo móvil**. Su primera sesión se creará en el caso de uso `LoginApk`.

---

## CAPÍTULO 6: Flujo de Inserción Obligatorio

El orden de inserción de las entidades está estrictamente definido por las restricciones de claves foráneas (`Foreign Keys`) de PostgreSQL:

```text
  1. users (Genera ID principal)
       │
       ├────────────────────────┐
       ▼                        ▼
  2. rbac_user_roles       3. collectors
  (Requiere user_id)       (Requiere user_id)
                                │
                                ▼
                           4. collector_app_credentials
                           (Requiere collector_id)
```

1. **`users`:** Debe crearse primero, ya que provee el `user_id` requerido por el rol y el perfil de cobrador.
2. **`rbac_user_roles` & `collectors`:** Se insertan en paralelo. Ambas dependen directamente de la existencia del ID de usuario.
3. **`collector_app_credentials`:** Debe insertarse al final de la cadena, ya que requiere de manera obligatoria de la existencia previa del `collector_id` y del `user_id`.

---

## CAPÍTULO 7: Generación de Credenciales de APK

El proceso de creación genera una credencial plana robusta con el formato:  
`LSC_live_[SecureEntropy]`

1. **Generación:** Se utiliza `System.Security.Cryptography.RandomNumberGenerator` para extraer 32 bytes aleatorios criptográficamente seguros. Esto se codifica en Base64Url (remplazando caracteres conflictivos y eliminando rellenos `=`).
2. **HMAC:** El backend calcula el HMAC-SHA256 del token utilizando la variable de entorno del servidor `APK_CREDENTIAL_SECRET`. Este hash es el que se guarda en la columna `credential_hash`.
3. **Flujo de Entrega:** La credencial se genera únicamente durante la creación del cobrador y se devuelve una sola vez como parte de la respuesta del endpoint. Esta credencial será utilizada posteriormente por el proceso de aprovisionamiento de la APK personalizada del cobrador. El cobrador nunca escribe ni ingresa manualmente esta credencial. La APK será la encargada de utilizarla automáticamente durante el primer proceso de activación.

---

## CAPÍTULO 8: Mecanismo de Permisos (RBAC)

El cobrador no tiene permisos inyectados en su credencial. La credencial sirve únicamente para verificar su identidad. Una vez que se valida la identidad del cobrador, el sistema resuelve sus permisos a través del modelo relacional de RBAC:

```text
[User] ──► [UserRole] ──► [Role] ──► [RolePermission] ──► [Permission]
```

La tabla `collector_app_credentials` solo valida la autenticidad del dispositivo. Los permisos reales se consultan en caliente cruzando el rol `"Collector"` del usuario con sus permisos asociados en base de datos.

---

## CAPÍTULO 9: Flujo de Vida del Cobrador (¿Qué sucede después?)

```text
 FASE 1: Creación                   FASE 2: Primer Login en la APK
┌────────────────────────┐         ┌────────────────────────┐
│                        │         │                        │
│ CreateCollector        │         │ LoginApk (con Token)   │
│  - Crea identidades    │         │  - Valida HMAC         │
│  - Crea credencial    │────────►│  - Vincula DeviceId    │
│  - NO crea sesiones    │         │  - Genera JWT y        │
│                        │         │    UserSession         │
└────────────────────────┘         └────────────────────────┘
```

1. **Creación:** Se ejecuta `CreateCollector`, registrando al usuario y la credencial inactiva en el dispositivo. No hay tokens de acceso ni sesiones en este punto.
2. **Login Móvil (`LoginApk`):** El cobrador abre la aplicación por primera vez e ingresa la credencial plana. El teléfono envía la credencial y un identificador único de hardware (`installation_id`).
3. **Vinculación de Dispositivo:** El servidor valida la credencial, asocia el `installation_id` a la credencial del dispositivo (Device Binding) para bloquear accesos desde otros celulares, abre una fila en `user_sessions`, y retorna los tokens JWT y Refresh Token.

---

## CAPÍTULO 10: Diagramas Técnicos

### 1. Diagrama de Secuencia

```mermaid
sequenceDiagram
    autonumber
    actor Admin as Administrador (Web)
    participant API as WebApi (Endpoint)
    participant Hand as Handler (MediatR)
    participant Prov as CollectorProvisioningService
    participant Gen as Credential/Password Generators
    participant DB as Base de Datos (Postgres)

    Admin->>API: POST /api/v1/tenant/collectors (Token JWT Admin)
    API->>API: Validar permiso 'collectors.manage'
    API->>Hand: Send(CreateCollectorCommand)
    Hand->>Prov: ProvisionCollectorAsync()
    activate Prov
    Prov->>DB: Validar duplicados de Email y Teléfono
    Prov->>DB: Validar existencia de Tenant Activo
    Prov->>Prov: Iniciar Transacción SQL
    Prov->>Gen: Generar contraseña y credencial aleatoria
    Gen-->>Prov: PlainText, Prefix & Hash
    Prov->>DB: Insertar User
    Prov->>DB: Insertar UserRole (Collector)
    Prov->>DB: Insertar Collector
    Prov->>DB: Insertar CollectorAppCredential
    Prov->>Prov: Confirmar Transacción (Commit)
    Prov-->>Hand: Result (CreateCollectorResult)
    deactivate Prov
    Hand-->>API: Result.Value
    API-->>Admin: 201 Created { collector, credential }
```

### 2. Diagrama de Flujo del Servicio

```mermaid
flowchart TD
    Start([Inicio Petición]) --> ValInputs[Validar campos obligatorios]
    ValInputs --> ValTenant{¿Tenant existe y está activo?}
    ValTenant -- No --> ErrTenant[Retornar NotFound / ValidationError]
    ValTenant -- Sí --> CheckEmail{¿Email ya existe?}
    CheckEmail -- Sí --> ErrEmail[Retornar 409 Conflict]
    CheckEmail -- No --> CheckPhone{¿Teléfono ya existe en Tenant?}
    CheckPhone -- Sí --> ErrPhone[Retornar 409 Conflict]
    CheckPhone -- No --> GetRole{¿Rol 'Collector' existe?}
    GetRole -- No --> ErrRole[Retornar NotFound]
    GetRole -- Sí --> TxBegin[Iniciar Transacción SQL]
    
    TxBegin --> GenSec[Generar Contraseña Segura y Hash]
    GenSec --> GenCred[Generar Credencial Criptográfica y HMAC]
    GenCred --> InsUser[Insertar Registro en 'users']
    InsUser --> InsRole[Insertar Registro en 'rbac_user_roles']
    InsRole --> InsColl[Insertar Registro en 'collectors']
    InsColl --> InsCred[Insertar Registro en 'collector_app_credentials']
    
    InsCred --> TxCommit[Confirmar Transacción - Commit]
    TxCommit -- Éxito --> Resp[Retornar JSON con Credencial Plana]
    TxCommit -- Error / Excepción --> TxRollback[Revertir Cambios - Rollback]
    TxRollback --> ErrCatch[Retornar Error de Aprovisionamiento]
```

### 3. Diagrama Entidad-Relación Simplificado

```mermaid
erDiagram
    tenants {
        uuid id PK
        varchar name
        varchar ruc
        boolean is_active
    }
    users {
        uuid id PK
        uuid tenant_id FK
        varchar full_name
        varchar email
        varchar password_hash
        boolean is_active
    }
    rbac_roles {
        uuid id PK
        varchar name
        varchar description
    }
    rbac_user_roles {
        uuid user_id PK, FK
        uuid role_id PK, FK
    }
    collectors {
        uuid id PK
        uuid tenant_id FK
        uuid user_id FK
        varchar phone_number
    }
    collector_app_credentials {
        uuid id PK
        uuid collector_id FK
        uuid user_id FK
        uuid tenant_id FK
        varchar credential_hash
        varchar credential_prefix
        varchar status
        int credential_version
    }

    tenants ||--o{ users : "contiene"
    tenants ||--o{ collectors : "posee"
    users ||--|| collectors : "perfil operativo"
    users ||--o{ rbac_user_roles : "tiene asignado"
    rbac_roles ||--o{ rbac_user_roles : "se asocia a"
    collectors ||--o{ collector_app_credentials : "tiene llaves"
```

### 4. Diagrama de Arquitectura de Capas

```mermaid
flowchart TD
    subgraph WebApi Layer
        Endpoint[CreateCollectorEndpoint]
    end

    subgraph Application Layer
        Command[CreateCollectorCommand]
        Handler[CreateCollectorHandler]
        ProvServ[CollectorProvisioningService]
    end

    subgraph Domain Layer
        IProvServ[ICollectorProvisioningService]
        ICredGen[ICollectorCredentialGenerator]
        IPassGen[IPasswordGenerator]
        Entities[User / Collector / Role Entities]
    end

    subgraph Infrastructure Layer
        CredGen[CollectorCredentialGenerator]
        PassGen[PasswordGenerator]
        Repos[Repositories & DbContext]
    end

    Endpoint -->|Envía Command| Handler
    Handler -->|Invoca| IProvServ
    ProvServ -.->|Implementa| IProvServ
    ProvServ -->|Genera llaves| ICredGen
    ProvServ -->|Genera clave| IPassGen
    CredGen -.->|Implementa| ICredGen
    PassGen -.->|Implementa| IPassGen
    ProvServ -->|Guarda datos| Repos
```

---

## CAPÍTULO 11: Buenas Prácticas y Decisiones de Diseño

* **Password Aleatorio Impredecible:** Evita el uso de contraseñas por defecto (como `123456`). Cada usuario móvil recibe un hash de contraseña generado criptográficamente que es imposible de predecir.
* **Criptografía con `RandomNumberGenerator`:** Se prohíbe el uso de generadores pseudoaleatorios como `Random()` o `Guid.NewGuid()` para la generación de secretos, ya que son predecibles. Se usa `RandomNumberGenerator` que extrae entropía directa del sistema operativo.
* **Corte HMAC Unidireccional:** Solo el hash de la credencial se guarda en base de datos. Si un atacante compromete la base de datos, no podrá obtener las credenciales planas para suplantar a los cobradores.
* **Credencial de un Solo Uso (One-time view):** Al no guardarse la clave plana, el canal de visualización en la creación es el único momento en el que el administrador ve la credencial. Esto reduce la superficie de exposición del token.
* **Control Transaccional Centralizado:** El uso de transacciones SQL atómicas previene la inserción parcial de datos huérfanos e inconsistentes en la base de datos de Neon.
* **Seguridad Multi-Tenant Nativa:** El `tenantId` nunca se recibe del cuerpo de la petición. Se lee estrictamente del token de acceso verificado del Administrador, impidiendo ataques de escalamiento o inyección cruzada de inquilinos.
