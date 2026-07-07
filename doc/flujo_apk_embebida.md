# Análisis Funcional y Técnico: Flujo de APK Embebida por Cobrador

> **Documento de solo lectura. Sin modificaciones de código.**

---

## 1. ¿Qué registros se crean al llamar POST /api/v1/tenant/collectors?

El endpoint llama a `CollectorProvisioningService.ProvisionCollectorAsync()`, que ejecuta **una sola transacción atómica** que toca exactamente **4 tablas**:

### Tabla 1: `users`
```
id              → Guid nuevo (generado en código)
tenant_id       → el tenant del admin que lo crea
full_name       → "Juan Cobrador"
email           → "juan.cobrador@empresa.com"
password_hash   → hash criptográfico aleatorio (nunca se usa para login)
is_active       → true
is_deleted      → false
created_at      → UTC now
```
> El cobrador NUNCA hace login con usuario/contraseña. El `password_hash` existe solo para cumplir el esquema pero es irrelevante.

### Tabla 2: `collectors`
```
id              → Guid nuevo (ulid v7)
tenant_id       → el tenant del admin
user_id         → FK al users.id del paso anterior
phone_number    → "987654321"
is_active       → true
is_deleted      → false
created_at      → UTC now
```

### Tabla 3: `rbac_user_roles`
```
user_id         → FK al users.id
role_id         → FK al rol "Collector" (precargado en BD)
```
> Aquí se asocia el rol `Collector` al usuario. Esto es lo que habilita los permisos en el JWT.

### Tabla 4: `collector_app_credentials`
```
id                  → Guid nuevo
collector_id        → FK al collectors.id
user_id             → FK al users.id
tenant_id           → el tenant del admin
credential_hash     → HMAC-SHA256 de la credencial en texto plano
credential_prefix   → primeros 16 caracteres del texto plano (ej: "LSC_live_8WZpq4F")
status              → "Active"
credential_version  → 1
created_by_user_id  → userId del admin que hizo la creación
expires_at          → null (sin expiración por defecto)
revoked_at          → null
last_used_at        → null
installation_id     → null (se llena cuando la APK se autentica por primera vez)
device_name         → null (ídem)
device_model        → null (ídem)
platform            → null (ídem)
app_version         → null (ídem)
app_build_number    → null (ídem)
created_at          → UTC now
```

### ❌ Tabla `user_sessions`
**NO se crea ninguna sesión** al crear el cobrador. Las sesiones solo se crean cuando el cobrador hace login con la APK.

### Resumen visual

```
POST /api/v1/tenant/collectors
          │
          ▼
   [Transacción atómica]
          │
          ├── INSERT users                 ← identidad del cobrador
          ├── INSERT collectors            ← perfil del cobrador
          ├── INSERT rbac_user_roles       ← rol "Collector" asignado
          └── INSERT collector_app_credentials ← credencial APK lista
```

---

## 2. ¿Cuándo se genera la credencial? ¿Ya se genera automáticamente?

### Respuesta: **SÍ. Ya se genera automáticamente al crear el cobrador.**

El `CollectorProvisioningService` llama internamente al `ICollectorCredentialGenerator.Generate()` **dentro de la misma transacción** de creación del cobrador.

```csharp
// Línea 128 de CollectorProvisioningService.cs
var generatedCred = _credentialGenerator.Generate();

var credential = new CollectorAppCredential(
    ...
    credentialHash: generatedCred.Hash,
    credentialPrefix: generatedCred.Prefix,
    ...
);
```

**El resultado de `POST /api/v1/tenant/collectors` ya incluye la credencial en texto plano:**

```json
{
    "collector": {
        "id": "019f3829-...",
        "fullName": "Juan Cobrador",
        "email": "juan.cobrador@empresa.com",
        "tenantId": "62e0d578-...",
        "role": "Collector"
    },
    "credential": {
        "value": "LSC_live_8WZpq4F1SsX_v4EG1LE6_TeoJ8g8kNBgW2BKWA4-NWg",  ← TEXTO PLANO
        "prefix": "LSC_live_8WZpq4F",
        "version": 1,
        "status": "Active",
        "hash": "hmac-sha256-hash-interno"
    }
}
```

> **Esta es la ÚNICA VEZ que el backend retorna la credencial en texto plano.**

Adicionalmente existe un endpoint separado para **regenerar** credenciales:

```
POST /api/v1/tenant/collectors/{collectorId}/app-credentials
```
Este endpoint revoca la credencial activa anterior y genera una nueva. También retorna el texto plano en su respuesta una sola vez.

---

## 3. ¿Qué información queda almacenada en `collector_app_credentials`?

### Columnas en la base de datos (migración definitiva)

| Columna | Tipo | Descripción | ¿Se llena al crear? |
|:---|:---|:---|:---|
| `id` | uuid | PK de la credencial | ✅ Siempre |
| `collector_id` | uuid | FK al perfil del cobrador | ✅ Siempre |
| `user_id` | uuid | FK al usuario del sistema | ✅ Siempre |
| `tenant_id` | uuid | FK al tenant/empresa | ✅ Siempre |
| `credential_hash` | varchar(256) | HMAC-SHA256 del texto plano | ✅ Siempre |
| `credential_prefix` | varchar(16) | Primeros 16 chars del texto plano | ✅ Siempre |
| `status` | varchar(20) | `Active` / `Revoked` / `Rotated` / `Expired` | ✅ `Active` |
| `credential_version` | int | Empieza en 1, incrementa con cada rotación | ✅ `1` |
| `created_by_user_id` | uuid | Admin que generó la credencial | ✅ Siempre |
| `expires_at` | timestamp | Fecha de expiración (opcional) | ❌ `null` |
| `revoked_at` | timestamp | Fecha de revocación | ❌ `null` |
| `last_used_at` | timestamp | Última autenticación exitosa | ❌ `null` |
| `installation_id` | uuid | UUID del dispositivo | ❌ `null` hasta primer login |
| `device_name` | text | Nombre del dispositivo | ❌ `null` hasta primer login |
| `device_model` | text | Modelo del dispositivo | ❌ `null` hasta primer login |
| `platform` | enum | `Android` / `iOS` | ❌ `null` hasta primer login |
| `app_version` | varchar | Versión de la APK | ❌ `null` hasta primer login |
| `app_build_number` | int | Build number de la APK | ❌ `null` hasta primer login |
| `created_at` | timestamp | Fecha de creación | ✅ Siempre |

> **El `credential_hash` es un hash HMAC-SHA256 unidireccional.** Una vez guardado, es imposible reconstruir el texto plano desde él.

---

## 4. ¿El backend tiene toda la información necesaria para construir una APK personalizada?

### Respuesta: **Casi todo. Falta solo el proceso de build.**

**Lo que YA existe:**
| Dato necesario para la APK | ¿Existe en el backend? |
|:---|:---|
| `credential` (texto plano) | ✅ Se genera y devuelve al crear el cobrador |
| `collectorId` | ✅ En la respuesta del endpoint |
| `tenantId` | ✅ En la respuesta del endpoint |
| `installationId` | ⚠️ **No existe todavía** (se genera en la APK, no en el backend) |
| `platform` | ⚠️ Conocido implícitamente (Android) pero no preconfigurado |
| `appVersion` / `buildNumber` | ✅ Puede tomarse de `app_versions` tabla o hardcodearse |
| Endpoint de autenticación | ✅ `POST /api/v1/auth/login-apk` funciona |
| Revocación de credencial | ✅ `DELETE /api/v1/tenant/collectors/{id}/app-credentials` |
| Control de versiones APK | ✅ Tabla `app_versions` existe |

**Lo que NO existe todavía:**
| Faltante | Descripción |
|:---|:---|
| Proceso de build de APK | No existe ningún servicio que genere el APK embebido |
| `installationId` pregenerado | El UUID se genera en el dispositivo, no en el backend |
| Entrega/distribución de APK | No hay endpoint para descargar APKs personalizadas |

---

## 5. Flujo ideal completo — APK Embebida por Cobrador

```
ADMINISTRADOR (Panel Web)
          │
          │  POST /api/v1/tenant/collectors
          │  { fullName, email, phoneNumber }
          ▼
    ┌─────────────────────────────────────┐
    │ Backend crea en una transacción:    │
    │  - users                            │
    │  - collectors                       │
    │  - rbac_user_roles (rol Collector)  │
    │  - collector_app_credentials        │
    └─────────────────────────────────────┘
          │
          │  Respuesta incluye:
          │  credential.value = "LSC_live_8WZ..."  ← CAPTURAR AQUÍ
          │  collector.id = "019f3829-..."
          ▼
    [Panel Web / Admin captura la credencial]
          │
          │  El admin hace clic en "Generar APK"
          ▼
    ┌─────────────────────────────────────────────────────┐
    │ Proceso de Build (fuera del backend actual)         │
    │                                                     │
    │  flutter build apk                                  │
    │    --dart-define=CREDENTIAL=LSC_live_8WZ...         │
    │    --dart-define=INSTALLATION_ID=<uuid-generado>    │
    │    --dart-define=API_URL=https://api.empresa.com    │
    │    --dart-define=APP_VERSION=1.0.0                  │
    │    --dart-define=APP_BUILD=45                       │
    └─────────────────────────────────────────────────────┘
          │
          │  APK personalizada lista
          ▼
    [Admin descarga y entrega APK al cobrador]
          │
          │  El cobrador instala en su dispositivo Android
          ▼
    ┌─────────────────────────────────────────────────────┐
    │ La APK abre el Dialer Señuelo (marcador falso)      │
    │ El cobrador ingresa el código secreto               │
    │ Código correcto → LauncherScreen                    │
    └─────────────────────────────────────────────────────┘
          │
          ▼
    LauncherController.decideDestination() {
          │
          ├── Lee CREDENTIAL embebida (--dart-define)
          ├── Lee INSTALLATION_ID embebido
          ├── Obtiene device_model y platform (device_info_plus)
          ├── Obtiene app_version y build_number (package_info_plus)
          │
          │  POST /api/v1/auth/login-apk {
          │    credential: "LSC_live_8WZ...",
          │    installationId: "uuid-generado",
          │    deviceName: "Samsung Galaxy S23",
          │    deviceModel: "SM-G998B",
          │    platform: "Android",
          │    appVersion: "1.0.0",
          │    appBuildNumber: 45
          │  }
          ▼
    Backend valida credencial:
          ├── Hash HMAC-SHA256 de la credencial recibida
          ├── Busca en collector_app_credentials por hash
          ├── Verifica status = Active
          ├── Verifica que no esté expirada
          ├── Primer uso: guarda installation_id (Device Binding)
          ├── Usos siguientes: verifica que installation_id coincida
          ├── Carga usuario + cobrador + permisos
          ├── Crea nueva user_session (revoca sesiones previas)
          └── Genera JWT firmado (8 horas de validez)
          │
          ▼
    Respuesta exitosa:
          ├── accessToken   (JWT con claims del cobrador)
          ├── refreshToken  (sessionId para renovar)
          ├── collector     { id, fullName, email, tenantId, role }
          └── permissions   [ "customers.read", "payments.create", ... ]
          │
          ▼
    LauncherController guarda JWT en SecureStorage
          │
          ▼
    context.go('/home')
          │
          ▼
    HomeScreen — Aplicación completamente autenticada
    (Pantalla muestra: "Sesión iniciada - Dispositivo validado - Cobrador autenticado")
```

---

## 6. ¿En qué momento el backend tiene la credencial en texto plano?

### Ventana de captura: **ÚNICA y durante milisegundos**

```
GenerateCollectorAppCredentialHandler.cs / CollectorProvisioningService.cs:

línea 1:  credentialPlainText = $"LSC_live_{secureRandom}"   ← SE GENERA
línea 2:  hash = _hasher.HashCredential(credentialPlainText) ← SE HASHEA
línea 3:  credential = new CollectorAppCredential(hash, ...)  ← SE GUARDA EL HASH
línea 4:  await _repository.AddAsync(credential)              ← SOLO EL HASH EN BD

línea 5:  return CredentialPlainText  ← SE RETORNA EN LA RESPUESTA HTTP (ÚNICA VEZ)
```

**La BD NUNCA almacena el texto plano. Solo guarda el hash.**

El `credentialPlainText` solo existe en:
1. La variable en memoria durante la ejecución del handler
2. La respuesta HTTP del endpoint (una sola vez)

**Si el admin pierde la respuesta del endpoint, la única opción es regenerar una nueva credencial** (endpoint `POST /app-credentials` que revoca la anterior y genera una nueva).

### Implicación crítica para el MVP

> El sistema que construya la APK **debe capturar el campo `credential.value`** de la respuesta del endpoint de creación o generación y pasarlo inmediatamente al proceso de build. Si se descarta, se pierde para siempre.

---

## 7. ¿Debería el backend devolver un objeto de "build payload"?

### Análisis

Actualmente el endpoint de creación ya devuelve:

```json
{
    "collector": {
        "id": "019f3829-...",
        "fullName": "Juan Cobrador",
        "tenantId": "62e0d578-..."
    },
    "credential": {
        "value": "LSC_live_8WZpq4F1SsX_...",
        "prefix": "LSC_live_8WZpq4F",
        "version": 1,
        "status": "Active"
    }
}
```

El objeto propuesto sería:

```json
{
    "collectorId": "019f3829-...",
    "credential": "LSC_live_8WZpq4F1SsX_...",
    "installationId": "<uuid-a-embeber>",
    "platform": "Android",
    "appVersion": "1.0.0",
    "buildNumber": 45
}
```

### Evaluación

| Aspecto | Situación actual | Con objeto "build payload" |
|:---|:---|:---|
| `credential` | ✅ Ya está en la respuesta | Sin cambio |
| `collectorId` | ✅ Ya está en la respuesta | Sin cambio |
| `installationId` | ⚠️ No existe (se genera en la APK) | Necesita pregenerarse en backend |
| `platform` | ❌ No está en la respuesta | Se puede agregar fácilmente |
| `appVersion` / `build` | ❌ No está en la respuesta | Se puede tomar de `app_versions` |

**Recomendación:** Sí vale la pena crear un endpoint dedicado `GET /api/v1/tenant/collectors/{id}/apk-build-config` que devuelva exactamente el payload necesario para construir la APK. Esto simplifica enormemente el proceso de build.

El tema del `installationId` es clave: se puede **preasignar en el backend** al generar la credencial, guardarlo en `collector_app_credentials`, y embeber ese mismo UUID en la APK. Cuando el cobrador instale y haga login, ese UUID ya estará vinculado.

---

## 8. ¿Ya existe toda la infraestructura necesaria para el MVP?

### Tu apreciación es **correcta**. El 90% está construido.

| Componente | ¿Existe? | Estado |
|:---|:---|:---|
| Autenticación APK | ✅ | Funcionando: `POST /api/v1/auth/login-apk` |
| Generación de credencial | ✅ | Se crea automáticamente al crear el cobrador |
| Rotación de credencial | ✅ | `POST /api/v1/tenant/collectors/{id}/app-credentials` |
| Revocación de credencial | ✅ | `DELETE` endpoint existe |
| Device Binding | ✅ | El backend vincula la APK al primer `installationId` |
| JWT con claims del cobrador | ✅ | Incluye `collector_id`, `tenant_id`, permisos |
| Control de versiones APK | ✅ | Tabla `app_versions` existe |
| Tabla `collector_app_credentials` | ✅ | Completamente funcional |
| Flutter APK con Dialer Señuelo | ✅ | Implementado |
| Flutter LauncherController | ✅ | Diseñado para recibir autenticación automática |
| `flutter_secure_storage` | ✅ | Instalado en la app |
| **Proceso de build de APK embebida** | ❌ | **FALTA** |
| **Servicio de distribución de APK** | ❌ | **FALTA** |
| **Conexión Flutter → backend** | ❌ | **FALTA** (no hay ninguna llamada HTTP en Flutter) |

### Lo que falta para completar el MVP

1. **Flutter → Backend:** Implementar la llamada HTTP en `LauncherController`
2. **Proceso de build:** Script que tome la credencial y genere la APK con `--dart-define`
3. **Distribución:** Cómo el admin entrega la APK al cobrador (descarga directa, QR, etc.)

---

## 9. Propuesta del Flujo MVP — Lo más limpio posible

### Fase A — Lo que ya funciona (NO tocar)
```
Backend:
- POST /api/v1/tenant/collectors → crea cobrador + credencial
- POST /api/v1/tenant/collectors/{id}/app-credentials → regenera credencial
- POST /api/v1/auth/login-apk → autentica la APK
- Device Binding automático en primer login
- JWT con permisos completos del cobrador
```

### Fase B — Lo que hay que conectar (implementar)

**Paso 1: En Flutter (`LauncherController`)**
```
Leer --dart-define CREDENTIAL (embebida en el build)
Leer --dart-define INSTALLATION_ID (embebida en el build)
Obtener device_info (model, platform)
Obtener package_info (version, build)
POST /api/v1/auth/login-apk con todos esos datos
Guardar JWT en SecureStorage
Navegar a /home
```

**Paso 2: Script de build (fuera del backend .NET)**
```
1. Admin llama a POST /api/v1/tenant/collectors
2. Captura credential.value y collector.id de la respuesta
3. Genera un UUID para installationId (o lo pide al backend)
4. Ejecuta:
   flutter build apk \
     --dart-define=CREDENTIAL=LSC_live_... \
     --dart-define=INSTALLATION_ID=<uuid> \
     --dart-define=API_URL=https://api.empresa.com
5. Entrega el .apk generado al cobrador
```

**Paso 3 (Opcional, pero recomendado): Endpoint de build config**
```
GET /api/v1/tenant/collectors/{id}/apk-build-config

Respuesta:
{
    "credential": "LSC_live_...",       ← solo si status=Active
    "installationId": "<uuid>",         ← UUID preasignado
    "collectorId": "...",
    "tenantId": "...",
    "appVersion": "1.0.0",
    "buildNumber": 45,
    "platform": "Android"
}
```

---

## Resumen Ejecutivo

| Pregunta | Respuesta |
|:---|:---|
| ¿Qué tablas toca `POST /api/v1/tenant/collectors`? | `users`, `collectors`, `rbac_user_roles`, `collector_app_credentials` |
| ¿La credencial se genera automáticamente? | **Sí**, en la misma transacción de creación del cobrador |
| ¿El backend guarda el texto plano? | **No**. Solo guarda el hash HMAC-SHA256 |
| ¿Cuándo capturar la credencial? | **En la respuesta del endpoint**. Es la única vez |
| ¿El backend tiene todo para el MVP? | **90% sí**. Solo falta el proceso de build y la conexión Flutter |
| ¿Device Binding funciona? | **Sí**. El backend lo aplica automáticamente en el primer login |
| ¿Esfuerzo estimado del 10% restante? | Bajo — conectar Flutter al endpoint y escribir el script de build |
