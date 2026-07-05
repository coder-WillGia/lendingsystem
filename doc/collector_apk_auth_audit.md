# Auditoría Arquitectónica del Modelo de Autenticación de APK para Cobradores

Este documento presenta una auditoría técnica completa del modelo de datos actual y de la propuesta de integración para el inicio de sesión automático y seguro de la APK móvil de Cobradores en **LendingSystem**.

---

## 1. Análisis del Modelo de Relaciones Existente

Actualmente, las entidades involucradas se relacionan de la siguiente manera:

```text
tenants (Empresas)
   │
   ├── {1:N} ──> users (Usuarios globales de la plataforma)
   │               │
   │               ├── {1:1} ──> collectors (Perfil específico de Cobrador)
   │               │
   │               └── {1:N} ──> user_sessions (Sesiones y tokens emitidos)
   │
   └── {1:N} ──> collector_app_credentials (Credenciales de la APK)
```

### Evaluación de Relaciones:
* **Relación `collectors` 1:1 `users`:** Es correcta y necesaria. Garantiza que toda acción de negocio (crear un préstamo, registrar un pago) pueda asociarse directamente a un `user_id` para auditoría global y validación RBAC estándar, sin importar si el usuario opera desde la web o desde la APK.
* **Aislamiento Multitenant:** La presencia de `tenant_id` en todas las tablas clave asegura el cumplimiento del aislamiento de datos por empresa.

---

## 2. Evaluación de la Nueva Entidad Propuesta: `collector_app_credentials`

La tabla propuesta cuenta con los campos necesarios para gestionar el ciclo de vida de la APK de forma segura.

### Campos Propuestos y su Evaluación:

| Campo | Tipo | ¿Es necesario? | Razón / Ajuste |
| :--- | :--- | :---: | :--- |
| `id` | `UUID` | **Sí** | Clave primaria. |
| `collector_id` | `UUID` | **Sí** | FK a `collectors`. Identifica el perfil de cobro asociado. |
| `user_id` | `UUID` | **Sí** | FK a `users`. Evita joins redundantes en el login rápido de la APK. |
| `tenant_id` | `UUID` | **Sí** | FK a `tenants`. Garantiza el aislamiento multitenant a nivel físico. |
| `credential_hash` | `VARCHAR(256)` | **Sí** | Almacena el hash HMAC-SHA256. Debe ser **UNIQUE**. |
| `credential_prefix` | `VARCHAR(16)` | **Sí** | Guarda el prefijo visible (ej: `LSC_live_abcd`). Permite al administrador identificar la clave en el panel web. |
| `status` | `VARCHAR(20)` | **Sí** | Enum (`active`, `revoked`, `expired`). |
| `created_by_user_id` | `UUID` | **Sí** | Auditoría: indica qué administrador generó la credencial. |
| `created_at` | `TIMESTAMP` | **Sí** | Fecha de creación con zona horaria. |
| `expires_at` | `TIMESTAMP` | **Sí** | Permite establecer caducidad a las APKs preautorizadas (opcional). |
| `revoked_at` | `TIMESTAMP` | **Sí** | Timestamp exacto de cuándo se dio de baja la APK. |
| `last_used_at` | `TIMESTAMP` | **Sí** | Registra el último inicio de sesión desde el dispositivo. |
| `device_id` | `TEXT` | **Sí** | **Crítico**. Identificador único del hardware (ej: IMEI/UUID del teléfono). |
| `device_name` | `TEXT` | **Sí** | Información legible para el administrador (ej: "Xiaomi Redmi Note 13"). |
| `updated_at` | `TIMESTAMP` | **Sí** | Fecha de última modificación. |

---

## 3. Seguridad: Riesgos y Mitigaciones Críticas

### Riesgo 1: Extracción del Token (Ingeniería Inversa de la APK)
> [!WARNING]
> Si la credencial plana (`LSC_live_...`) se compila directamente en el código fuente de la APK, cualquier persona que descargue la APK podría descompilar el binario (usando herramientas como JADX), extraer la credencial y suplantar al cobrador.
* **Mitigación:** 
  La APK **nunca debe contener la credencial en su código duro**. En su lugar:
  1. La APK se compila genérica y limpia.
  2. El Administrador descarga la APK e inicia el flujo en el teléfono del cobrador.
  3. El panel web del Administrador muestra un **Código QR** con la credencial plana.
  4. La APK escanea el QR en su primer inicio y guarda la clave de forma encriptada en el almacenamiento seguro del dispositivo móvil (`Secure Storage` en Android/iOS).

### Riesgo 2: Compartir o Clonar la Credencial en Múltiples Teléfonos
> [!CAUTION]
> Si un cobrador copia la credencial, podría instalar la APK en el celular de un tercero no autorizado para realizar cobros indebidos.
* **Mitigación: Vinculación Física de Dispositivo (Device Binding)**
  El backend debe implementar la siguiente regla en el caso de uso `LoginApk`:
  * En el primer login exitoso: El backend guarda el `device_id` enviado por la APK en `collector_app_credentials`. La credencial queda **"enlazada"** a ese celular.
  * En inicios de sesión posteriores: Si el `device_id` recibido no coincide con el guardado en la base de datos, el backend rechaza la petición con un error `401 Unauthorized` (dispositivo no coincide), bloqueando cualquier suplantación.

---

## 4. Soporte para el Ciclo de Vida del Dispositivo

La estructura propuesta soporta de forma nativa los requerimientos del negocio:

1. **Una Sola Sesión Activa por Cobrador:**
   * Para evitar que un cobrador mantenga múltiples teléfonos conectados simultáneamente, se implementará un **Índice Único Parcial** en la base de datos de PostgreSQL:
     ```sql
     CREATE UNIQUE INDEX uq_active_collector_credential 
     ON collector_app_credentials (collector_id) 
     WHERE status = 'active';
     ```
     Esto impide registrar físicamente más de una credencial activa a la vez para el mismo cobrador.
2. **Revocación Inmediata de Acceso:**
   * Al revocar la credencial (`status = 'revoked'`), el caso de uso debe realizar un borrado/invalidación en cascada de todos los registros del cobrador en la tabla `user_sessions`.
   * Esto desloguea la APK inmediatamente en su siguiente llamada a la API, invalidando el JWT y el refresh token vigentes.
3. **Regeneración de Credenciales:**
   * El administrador puede generar una nueva credencial. El backend marcará la anterior como `revoked` (o `expired`), invalidará sus sesiones móviles activas y creará un nuevo registro en `collector_app_credentials` listo para ser escaneado.

---

## 5. Recomendación de Arquitectura de Código (Clean Architecture)

El diseño propuesto respeta al 100% la estructura de **Slices Verticales** del proyecto. La lógica de negocio estará encapsulada y aislada de los detalles técnicos de la base de datos o HTTP:

```text
LendingSystem.Core/                  <-- Reglas de negocio puras
└── Modules/
    └── CollectorAppCredentials/
        ├── Domain/                  <-- Entidades y lógica del hash
        └── Application/             <-- Casos de uso (Generate, Login, Revoke)

LendingSystem.Infrastructure/        <-- Detalles técnicos (Persistencia, HMAC)
└── Modules/
    └── CollectorAppCredentials/     <-- Repositorio y Configuración EF Core

LendingSystem.WebApi/                <-- Interfaces de comunicación HTTP
└── Modules/
    └── CollectorAppCredentials/     <-- Controladores de endpoints Minimal API
```

---

## 6. Conclusión de la Auditoría

> [!IMPORTANT]
> **El modelo propuesto es viable, altamente seguro y escalable.** Soporta correctamente todos los requerimientos del negocio. 
> 
> Se recomienda proceder con la implementación aplicando las mitigaciones sugeridas de **Device Binding (bloqueo de dispositivo)** y el **Índice Único Parcial** en base de datos.
