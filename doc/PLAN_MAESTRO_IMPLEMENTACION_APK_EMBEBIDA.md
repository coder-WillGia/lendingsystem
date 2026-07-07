# Plan Maestro de Implementación: APK Embebida y Distribución Dinámica

> **Fase 2: Diseño de Arquitectura y Planificación del Build System**  
> **Estado:** Documento de diseño arquitectónico y planificación técnica (Siguiente Fase).  
> **Autor:** Antigravity AI  

---

## 1. Decisiones Arquitectónicas

Para garantizar un desarrollo ordenado y delimitar el estado técnico del sistema, las decisiones arquitectónicas se clasifican en tres categorías según su nivel de aprobación y ejecución actual:

### 1.1 Decisiones Ya Aprobadas (Implementadas en Backend)
Estas características corresponden a lo que ya está desarrollado y verificado en el backend .NET:
* **Creación Desacoplada del Cobrador**: Registro independiente de la cuenta (`users`), perfil (`collectors`) y roles (`rbac_user_roles`).
* **Generación Independiente de Credenciales**: Generación de tokens de acceso móvil planos `LSC_live_...` y persistencia segura de su hash HMAC-SHA256 en PostgreSQL bajo demanda.
* **Control de Acceso Completo**: Endpoints funcionales para validación automática (`login-apk`), vinculación única de dispositivo (*Device Binding*), revocación administrativa de accesos con deslogueo inmediato y restauración/rehabilitación de credenciales previas sin nuevo build.
* **Sesiones y JWT**: Control de tokens con claims de auditoría (`collector_id`, `tenant_id`) y gestión de sesiones mediante tablas físicas (`user_sessions`).

### 1.2 Decisiones Aprobadas para la Siguiente Fase (Objetivos de Negocio)
Estas decisiones definen el comportamiento final acordado para la solución cliente-servidor:
* **APK Personalizada por Cobrador**: El binario final distribuido será único y específico para cada cobrador en campo.
* **Credencial Embebida**: El binario llevará la credencial móvil plana pre-inyectada en su código compilado.
* **Autenticación sin Contraseña**: El cobrador no ingresará usuario ni clave en la app móvil. El inicio de sesión se realizará en segundo plano de manera transparente usando la credencial embebida contra el endpoint `/login-apk` del backend.

### 1.3 Decisiones Aprobadas para la Siguiente Fase (Infraestructura de Compilación y Distribución)
Estas opciones tecnológicas se consideran **aprobadas de forma definitiva** para la implementación del empaquetado:
* **GitHub Actions como Motor de Build**: Se utilizará GitHub Actions como motor de compilación remota e inyección asíncrona de variables mediante webhooks, liberando de carga al host de Railway.
* **Almacenamiento Temporal en Cloudinary**: Toda APK generada se almacenará temporalmente en **Cloudinary** (almacenamiento de tipo raw) para evitar saturar el disco de Railway.
* **Ciclo de Vida y Expiración (TTL 40m)**: Las descargas de la APK expiran estrictamente a los 40 minutos. El backend expondrá un endpoint intermedio que valide el tiempo y redirija a Cloudinary. Cumplidos los 40 minutos, un background job en .NET invocará el API de Cloudinary para eliminar físicamente el archivo del servidor en la nube.
* **Infraestructura de Firma (Keystores)**: La firma digital (`.jks`) del APK se resguardará de forma segura en las variables secretas de GitHub Actions (GitHub Secrets) y se aplicará automáticamente en el runner de compilación de release.

---

## 2. Flujo Completo del Sistema

El siguiente diagrama representa la secuencia lógica propuesta para todo el ecosistema de la aplicación, desde la creación del perfil del cobrador en administración hasta la obtención del token de acceso JWT por parte del dispositivo móvil:

```mermaid
sequenceDiagram
    autonumber
    actor Admin as Administrador Web
    participant API as Backend .NET (Railway)
    participant DB as Base de Datos (PostgreSQL)
    participant CI as Build System (GHA / Runner)
    actor Col as Cobrador (Móvil)
    participant APK as Aplicación Flutter (Launcher)

    %% Paso 1: Creación del perfil
    Admin->>API: 1. Crear Cobrador (POST /tenant/collectors)
    API->>DB: Insertar User, Collector y Rol
    API-->>Admin: Retorna datos del perfil de Cobrador

    %% Paso 2: Generación de la credencial
    Admin->>API: 2. Generar Acceso Móvil (POST /app-credentials)
    Note over API: Genera clave criptográfica LSC_live_...
    API->>DB: Insertar hash de credencial (Active)
    API-->>Admin: Retorna credencial en texto plano (una sola vez)

    %% Paso 3: Disparo de Compilación
    Admin->>API: 3. Solicitar generación de APK
    API->>DB: Registrar solicitud de compilación (Pending)
    API->>CI: 4. Disparar Pipeline (Webhook con credencial y API_URL)
    
    %% Paso 4: Proceso de Build
    Note over CI: Configurar SDKs, inyectar variables y compilar
    CI->>CI: Compilar (flutter build apk --dart-define)
    CI->>CI: Firmar APK (apksigner + Keystore)
    CI->>CI: Subir APK a Cloudinary (Retorna URL + public_id)
    CI->>API: 5. Callback Webhook (Notifica URL y public_id)
    API->>DB: Guardar URL y public_id de Cloudinary con TTL 40m
    API-->>Admin: Notificar APK Lista
 
    %% Paso 5: Distribución e Instalación
    Admin->>API: 6. Descargar APK (GET /download-apk/{buildId})
    API-->>Admin: Redirigir (302) a Cloudinary
    Admin->>Col: 7. Enviar o instalar APK en el dispositivo
    Col->>APK: Instalar y Abrir Aplicación

    %% Paso 6: Ejecución y Autenticación
    APK->>APK: 8. LauncherController lee credencial embebida
    APK->>API: 9. Auto-login (POST /login-apk)
    API->>DB: Validar Hash de Credencial y Lazy Device Binding
    DB-->>API: Confirmación de acceso
    API-->>APK: Retorna JWT Token y Permisos
    Note over APK: Aplicación Autenticada (Menú Principal)
```

---

## 3. Separación de Responsabilidades por Componente

Para garantizar la modularidad y escalabilidad del proyecto, se proponen las siguientes fronteras de responsabilidad entre los componentes:

### 3.1 Backend (.NET)
* **Gestión de Negocio**: Validar la existencia de cobradores, pertenencia a Tenants y vigencia de claves.
* **Control de Sesiones**: Validar la validez de los tokens JWT y administrar los cierres forzados de sesión en la tabla `user_sessions`.
* **Orquestación de Builds**: Actuar como disparador del sistema de compilación y receptor de los binarios finales, controlando los estados y el ciclo de vida del archivo temporal expuesto al administrador.

### 3.2 Aplicación Móvil (Flutter)
* **Consumo de Servicios**: Realizar las solicitudes de red utilizando las variables inyectadas en tiempo de compilación.
* **Control del Launcher**: Procesar la lógica del SplashScreen para decidir el auto-login e interceptar errores de autorización (como credenciales revocadas) para bloquear la interfaz.
* **Persistencia Segura**: Guardar los tokens JWT del cobrador localmente en el almacenamiento seguro del hardware.

### 3.3 Infraestructura de Base de Datos (PostgreSQL)
* **Persistencia y Auditoría**: Registrar el historial de hashes de credenciales de los cobradores, sus versiones asociadas, y los metadatos de vinculación de dispositivos.
* **Control de Compilaciones**: Almacenar el registro de compilaciones e información de control de versiones de las APKs.

### 3.4 Proceso de Build (CI/CD)
* **Compilación de Código**: Descargar el código fuente de Flutter, configurar las herramientas de compilación y generar el archivo ejecutable.
* **Inyección de Parámetros**: Mapear y escribir de forma interna en el código binario los valores constantes mediante variables de compilación.
* **Seguridad de Llaves**: Firmar el archivo utilizando la clave privada del Keystore sin exponerla en el repositorio ni al servidor web.

---

## 4. Casos de Uso del Acceso Móvil (Planificación de Diseño)

### 4.1 Datos a Embeber en la APK (Propuesta de Compilación)
Para que el cliente móvil funcione de manera autónoma, se propone inyectar las siguientes variables a través de directivas de compilación de Flutter:
* **`CREDENTIAL`**: El token plano `LSC_live_...`. *Justificación:* Reemplaza el ingreso de usuario/contraseña para el auto-login.
* **`API_URL`**: La dirección web del servidor backend. *Justificación:* Permite conectar la app a diferentes servidores de producción o pruebas sin modificar el código fuente.
* **`ENVIRONMENT`**: Ambiente de ejecución (`production`, `development`). *Justificación:* Habilita o deshabilita logs detallados e interfaces visuales de depuración.
* **`APP_VERSION` / `BUILD_NUMBER`**: Versión visible y número correlativo de compilación. *Justificación:* Parámetros requeridos por el backend para auditar el software y determinar actualizaciones obligatorias.

### 4.2 Datos a Excluir del Binario
Se recomienda **no incluir** información efímera o confidencial dinámica dentro de la compilación de la APK:
* **Token JWT / Refresh Token**: Tienen un ciclo de vida corto y su persistencia fija inhabilitaría la aplicación permanentemente tras expirar, forzando una reinstalación.
* **Información del Cobrador**: Detalles de saldos, cobros pendientes o datos personales. *Justificación:* Esta información debe ser consultada al servidor en tiempo real en cada consulta por seguridad e integridad de datos.

### 4.3 Alternativas de Compilación Bajo Demanda Evaluadas
1. **Compilación en Servidor Web (Railway)**:
   * *Descripción:* Realizar el `flutter build` en el mismo servidor del backend.
   * *Recomendación:* **Se desaconseja** debido a que los procesos de compilación móvil consumen altos recursos de CPU y RAM, lo que causaría errores por falta de memoria (OOM) en Railway y elevaría drásticamente los costos.
2. **Runner Físico Propio**:
   * *Descripción:* Mantener una máquina física conectada como servidor de build.
   * *Recomendación:* **Se desaconseja** en esta fase inicial por la complejidad de mantenimiento, red pública y disponibilidad.
3. **GitHub Actions con Webhooks (Recomendado)**:
   * *Descripción:* Disparar pipelines de compilación asíncronos mediante triggers de API de GitHub.
   * *Recomendación:* **Se propone** como la alternativa más óptima, permitiendo compilar en la nube de forma segura y aislando los secretos de la firma en los repositorios de GitHub.

### 4.4 Firma del Binario y Distribución Temporal vía Cloudinary
* **Firma de la APK**: Se realiza automáticamente en el runner de GitHub Actions utilizando las variables secretas de Keystore configuradas en los secretos del repositorio.
* **Almacenamiento en la Nube (Cloudinary)**: Al concluir la compilación, el runner de GitHub Actions sube el archivo APK firmado a Cloudinary en formato *raw* y notifica al backend mediante un webhook enviando la URL del archivo y el `public_id` de Cloudinary.
* **Link de Descarga Temporal (TTL 40 Minutos)**:
  * El backend guarda en base de datos la URL de Cloudinary, el `public_id` y la marca de tiempo de expiración (`created_at + 40 minutos`).
  * El administrador descarga la APK a través de un link local de la API: `GET /api/v1/tenant/collectors/download-apk/{buildId}`.
  * Al ingresar a este link, el backend valida si han transcurrido menos de 40 minutos.
    * **Si es válido:** Redirige temporalmente (`302 Redirect`) a la URL segura de Cloudinary para iniciar la descarga.
    * **Si expiró:** Devuelve un error `410 Gone` ("El enlace de descarga ha expirado").
* **Eliminación Física Automática**:
  * Un proceso en segundo plano de .NET (ej. `IHostedService` o Hangfire Job) se ejecuta cada minuto verificando las compilaciones cuya marca de tiempo haya expirado.
  * Si detecta una compilación expirada que aún no ha sido eliminada, consume la API de destrucción de Cloudinary (`cloudinary.Api.Destroy(publicId)`) para eliminar físicamente el binario en la nube y marca el registro como `Deleted` en la base de datos local.
  * Esto asegura que el archivo solo exista durante la ventana de instalación de 40 minutos y sea borrado de inmediato de forma definitiva de Cloudinary.

---

## 5. Alcance y Estado de la Fase 2
 
 ### 5.1 En el Backend (.NET)
 * **Soporte de Conexiones [COMPLETADO]**: El endpoint `/api/v1/auth/login-apk` procesa y autentica las peticiones de cobradores.
 * **Verificación de Sesión [COMPLETADO]**: Retorna JWT tokens y claims de auditoría en la sesión.
 * **Endpoint de Dialer [COMPLETADO]**: Creado `/api/v1/auth/verify-launcher-code` para validar el Dialer del celular contra la base de datos de Neon de forma segura.
 
 ### 5.2 En la Aplicación Móvil (Flutter)
 * **Conexión de Red [COMPLETADO]**: Implementados `DialerRepository` y `AuthRepository`.
 * **Validación del Dialer [COMPLETADO]**: El Dialer telefónico falso valida el código ingresado de forma asíncrona contra la API del backend.
 * **Auto-Login Reactivo [COMPLETADO]**: `LauncherScreen` y `AuthController` manejan la carga, persistencia en `flutter_secure_storage` y redirección en segundo plano.
 * **Pantallas del MVP [COMPLETADO]**: Pantalla principal (`HomeScreen`) con datos dinámicos y pantalla de bloqueo roja (`BlockScreen`) en caso de error 401.
 
 ---
 
 ## 6. Plan de Implementación por Fases Restantes (Fase 2+)
 
 ### Fase 2.3: Inyección Dinámica de Credenciales (`--dart-define`)
 * **Objetivo**: Evitar variables hardcodeadas (quemadas) y configurar Flutter para leer la credencial y la API_URL desde los argumentos del compilador en tiempo de build.
 * **Estrategia técnica**:
   * Reemplazar las asignaciones fijas en `AppConfig` usando `String.fromEnvironment('CREDENTIAL')` y `String.fromEnvironment('API_URL')`.
   * Para desarrollo local, la app podrá compilarse pasando parámetros desde la consola de comandos de Flutter.
 * **Criterios de Aceptación**:
   * La app compila correctamente sin tener la credencial escrita físicamente en el archivo `app_config.dart`.
 
 ### Fase 2.4: Automatización de Compilación en la Nube (GitHub Actions)
 * **Objetivo**: Configurar un workflow de GitHub Actions que reciba `CREDENTIAL` y `API_URL` vía webhooks y genere el APK firmado automáticamente usando secretos de repositorio para la Keystore.
 * **Componentes Afectados**:
   * CI/CD (GitHub Actions) y Scripts de compilación.
 * **Criterios de Aceptación**:
   * El pipeline finaliza con éxito entregando un binario firmado único para cada cobrador.
 
 ### Fase 2.5: Endpoint de Recepción y Control en Backend
 * **Objetivo**: Programar las rutas en el backend de .NET para despachar el webhook al build system, recibir los metadatos de Cloudinary (`Url` y `public_id`) a través del callback, y disponibilizar el link de descarga temporal con un TTL de 40 minutos que redirija al storage en la nube.
 * **Componentes Afectados**:
   * Backend (.NET) - Controladores de compilación y servicio de background para eliminación en Cloudinary.
 * **Criterios de Aceptación**:
   * El administrador de la empresa puede disparar la creación de una APK, ver el progreso de compilación y descargar el archivo final de forma segura mediante un link que expira a los 40 minutos y gatilla la destrucción en Cloudinary.
