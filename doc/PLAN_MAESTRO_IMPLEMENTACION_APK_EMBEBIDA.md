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

### 1.3 Decisiones Pendientes de Validación (Alternativas a Evaluar en Implementación)
Estas opciones tecnológicas se consideran **propuestas de diseño** y su implementación final dependerá de las pruebas de concepto realizadas durante la fase de build system:
* **GitHub Actions vs. Runner Dedicado**: Se propone el uso de GitHub Actions como motor de build remoto gratuito para liberar de carga al servidor de Railway, pero la viabilidad final y los tiempos de compilación deben ser validados.
* **Estrategia de Transferencia del APK**: Se evalúa codificar el APK en Base64 en el callback o utilizar un almacenamiento temporal intermedio (ej. AWS S3 con URLs firmadas temporalmente).
* **Almacenamiento Temporal y TTL**: Se recomienda un almacenamiento de corto plazo en el backend con una expiración (TTL) de 15 minutos para evitar acumular gigabytes de binarios, decisión que será validada según la concurrencia de compilaciones.
* **Estructura del Callback y Webhooks**: La especificación exacta del callback de finalización y el uso de la tabla `apk_builds` quedan sujetos a confirmación.
* **Infraestructura de Firma (Keystores)**: Se propone resguardar la llave de firma en los secretos de GitHub Secrets, lo cual se probará durante la integración de CI/CD.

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
    CI->>API: 5. Callback HTTP (Entrega APK firmada)
    API->>DB: Actualizar estado de compilación (Completed)
    API->>API: Guardar APK temporalmente en memoria (TTL 15m)
    API-->>Admin: Notificar APK Lista

    %% Paso 5: Distribución e Instalación
    Admin->>API: 6. Descargar APK
    API-->>Admin: Retorna binario de APK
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

### 4.4 Firma del Binario y Distribución Temporal (Propuesta)
* **Firma de la APK**: Se recomienda que la firma digital se realice de forma automatizada dentro del pipeline de build utilizando secretos resguardados en GitHub Repository Secrets para evitar la filtración de la llave privada.
* **Almacenamiento de APK con TTL**: Se evalúa que al recibir la APK compilada de vuelta en el backend, esta sea almacenada en un directorio temporal con un tiempo de expiración (TTL) de 15 minutos. Esto evitará almacenar cientos de archivos pesados y optimizará el espacio en disco de los servidores.

---

## 5. Alcance de la Siguiente Fase

Para evitar desarrollos complejos tempranos e improvisaciones, se define estrictamente el alcance de la siguiente fase del proyecto:

### 5.1 En el Backend (.NET)
* **Soporte de Conexiones**: Asegurar que el endpoint `/api/v1/auth/login-apk` procese correctamente las peticiones provenientes del cliente Flutter.
* **Verificación de Sesión**: Confirmar que los tokens generados tengan la estructura correcta y los permisos asociados para el rol `Collector`.

### 5.2 En la Aplicación Móvil (Flutter)
* **Prueba de Red**: Implementar la integración de peticiones HTTP para enviar la credencial y el ID de dispositivo al servidor.
* **Consumo de Login**: Realizar la llamada a `login-apk` y validar la recepción exitosa de la sesión.
* **Persistencia del Token**: Guardar el JWT recibido en el almacenamiento local seguro (`flutter_secure_storage`).
* **Pantalla de Éxito**: Diseñar e implementar únicamente una pantalla inicial que muestre el mensaje: *"Aplicación autenticada correctamente como Cobrador"*.

### 5.3 Exclusiones de la Siguiente Fase
**NO** se implementará nada de lo siguiente en la próxima etapa:
* Creación de clientes, préstamos o cobros en Flutter.
* Módulo de gastos o navegación por rutas en Flutter.
* El pipeline automático de compilación o la integración de webhooks con GitHub Actions.
* El almacenamiento y la distribución de la APK desde el backend de producción.
* La firma del binario o la actualización automática desde el dispositivo móvil.

---

## 6. Plan de Implementación por Fases (Fase 2)

### Fase 2.1: Preparación de Clientes de Red en Flutter
* **Objetivo**: Desarrollar la capa de datos en Flutter para realizar peticiones HTTP hacia el backend.
* **Componentes Afectados**: 
  * Flutter (Capa de datos y servicios HTTP).
* **Riesgos**: Fallos de red o errores de parseo JSON.
* **Dependencias**: Backend de desarrollo activo.
* **Criterios de Aceptación**:
  * La aplicación Flutter debe poder enviar un payload a `/api/v1/auth/login-apk` y parsear el token JWT de retorno.

### Fase 2.2: Lógica de Auto-Login (LauncherController)
* **Objetivo**: Escribir la lógica en Flutter que verifique de forma automática si existe una sesión válida o intente el inicio de sesión automático usando variables inyectadas.
* **Componentes Afectados**:
  * Flutter (LauncherController y Splash Screen).
* **Riesgos**: Bucles de auto-login infinitos en caso de errores 500 del servidor.
* **Dependencias**: Fase 2.1 completada.
* **Criterios de Aceptación**:
  * El cobrador debe ser redirigido de forma transparente a la pantalla de éxito si la credencial es correcta. Si la credencial está revocada, debe bloquearse la UI de forma permanente.

### Fase 2.3: Validación y Pruebas del Build System Remoto (GitHub Actions)
* **Objetivo**: Escribir los scripts YAML iniciales para validar la compilación inyectando variables en el binario final de Flutter de forma automatizada.
* **Componentes Afectados**:
  * Configuración de CI/CD (GitHub Actions workflow).
* **Riesgos**: Configuraciones erróneas en runners de Ubuntu que ralenticen los tiempos de compilación.
* **Dependencias**: Repositorio configurado.
* **Criterios de Aceptación**:
  * El workflow debe poder compilar la APK de release de Flutter y exponerla como artefacto en GitHub.

### Fase 2.5: Endpoint de Recepción y Control en Backend
* **Objetivo**: Programar las rutas internas de control en el backend de .NET para registrar solicitudes y recibir el binario final del build system.
* **Componentes Afectados**:
  * Backend (.NET) - Controladores e infraestructura de almacenamiento temporal.
* **Riesgos**: Sobrecarga de espacio en disco del servidor o filtración del callback sin autenticar.
* **Dependencias**: Fase 2.3 finalizada.
* **Criterios de Aceptación**:
  * El backend debe recibir de forma exitosa la APK, actualizar el estado de compilación y habilitar la descarga por un periodo de tiempo limitado (TTL).
