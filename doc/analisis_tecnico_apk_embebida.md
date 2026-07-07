# Análisis Técnico: APK Flutter — Arquitectura Actual y Estrategia de APK Embebida

> **Documento de solo lectura. Sin modificaciones de código.**

---

## 1. Arquitectura Flutter — Estado Actual

### 1.1 Estructura de carpetas

```
mobile/
├── .env                          ← API_URL configurado (no cargado aún)
├── pubspec.yaml                  ← Dependencias declaradas
└── lib/
    ├── main.dart                 ← Entry point
    ├── core/
    │   ├── auth/                 ← VACÍO
    │   ├── config/               ← VACÍO
    │   ├── network/              ← VACÍO
    │   ├── storage/              ← VACÍO
    │   ├── routing/
    │   │   ├── app_router.dart   ← GoRouter centralizado
    │   │   └── route_names.dart  ← Constantes de rutas
    │   └── security/
    │       ├── dialer_settings.dart
    │       └── dialer_settings_provider.dart
    └── features/
        ├── dialer/               ← IMPLEMENTADO (señuelo)
        ├── launcher/             ← IMPLEMENTADO (árbitro de navegación)
        ├── home/                 ← STUB (placeholder)
        ├── auth/                 ← VACÍO
        ├── customers/            ← VACÍO
        ├── loans/                ← VACÍO
        ├── payments/             ← VACÍO
        ├── expenses/             ← VACÍO
        └── gps/                  ← VACÍO
```

### 1.2 Patrón arquitectónico

**Feature-First + Clean Architecture ligera** con capas por feature:

| Capa | Responsabilidad |
|:---|:---|
| `domain/` | Tipos puros de Dart. Sin dependencias Flutter |
| `application/` | Lógica de negocio con Riverpod Notifiers |
| `presentation/` | Widgets/screens. Solo lee estado |
| `core/` | Infraestructura transversal |

**Estado de gestión:** Riverpod `flutter_riverpod: ^3.3.2`
- `NotifierProvider` para controllers con estado
- `Provider` para servicios y configuración

---

## 2. Dependencias — Inventario Completo

### Instaladas

| Paquete | Versión | Estado en código |
|:---|:---|:---|
| `flutter_riverpod` | ^3.3.2 | ✅ En uso activo |
| `go_router` | ^17.0.0 | ✅ En uso activo |
| `flutter_secure_storage` | ^10.3.1 | ⚠️ Instalado, **NO usado** |
| `http` | ^1.6.0 | ⚠️ Instalado, **NO usado** |
| `geolocator` | ^14.0.2 | ⚠️ Instalado, **NO usado** |
| `flutter_dotenv` | ^6.0.1 | ⚠️ Instalado, **NO usado** |
| `intl` | ^0.20.2 | ⚠️ Instalado, **NO usado** |

### No instaladas (necesarias para APK embebida)

| Paquete | Propósito |
|:---|:---|
| `device_info_plus` | `device_name`, `device_model`, `platform` |
| `package_info_plus` | `app_version`, `app_build_number` |
| `jwt_decoder` | Verificar expiración del JWT |
| `dio` | HTTP con interceptores (refresh token) |
| `connectivity_plus` | Verificar red antes de llamar al backend |

---

## 3. Flujo de Autenticación Actual

```
App inicia
    ↓
main.dart → ProviderScope → LendingSystemApp
    ↓
GoRouter → initialLocation = '/dialer'
    ↓
DialerScreen (marcador señuelo)
    ↓
Usuario ingresa código + presiona Call
    ↓
DialerController.validate()
    ↓
Lee DialerSettings.phase1() → authorizedCodes = ['134#']
    ↓
¿código == '134#'?
    ├── SÍ → DialerSuccess → context.go('/launcher')
    └── NO → DialerFailure → error, limpia display
    ↓
LauncherScreen (splash ~400ms)
    ↓
LauncherController.decideDestination()
    ↓
Siempre retorna navigateToHome
    ↓
context.go('/home')
    ↓
HomeScreen (placeholder)
```

### Lo que NO existe aún

- ❌ Login por usuario/contraseña
- ❌ JWT (ninguna llamada HTTP existe en el código)
- ❌ Almacenamiento de sesión (SecureStorage instalado pero vacío)
- ❌ Validación de token al abrir la app
- ❌ Refresh de token
- ❌ Interceptores HTTP
- ❌ Conexión con el backend .NET

> El único "login" existente es el Dialer Señuelo: valida el código hardcoded `'134#'` localmente. No autentica contra el backend.

---

## 4. Almacenamiento — Estado Actual

| Mecanismo | Instalado | En uso | Datos guardados |
|:---|:---|:---|:---|
| `flutter_secure_storage` | ✅ | ❌ | Nada |
| `shared_preferences` | ❌ | ❌ | N/A |
| `.env` (flutter_dotenv) | ✅ | ❌ | `API_URL=http://10.0.2.2:5000` |

> **Crítico:** El `.env` existe con `API_URL` pero `flutter_dotenv` **nunca se inicializa** en `main.dart`. La app no lo lee.

---

## 5. Flujo de Arranque

```
main() {
    runApp(
        ProviderScope(           ← Raíz de Riverpod
            child: LendingSystemApp()
        )
    )
}

LendingSystemApp.build() {
    router = ref.watch(appRouterProvider)
    return MaterialApp.router(
        theme: ThemeData.dark()
        routerConfig: router
    )
}

GoRouter {
    initialLocation: '/dialer'
    routes: [
        '/dialer'   → DialerScreen
        '/launcher' → LauncherScreen
        '/home'     → HomeScreen
    ]
    // SIN redirect guard
    // SIN bootstrap asíncrono
    // SIN verificación de sesión previa
}
```

---

## 6. Router — Potencial para Guards

El router actual es un `Provider<GoRouter>` **sin redirect**. Es la base perfecta para agregar autenticación sin cambiar la arquitectura:

```dart
// Hoy existe:
GoRouter(
    initialLocation: RouteNames.dialer,
    routes: [...],
    // ← SIN redirect
);

// En Fase 2 se agregaría:
GoRouter(
    redirect: (context, state) {
        final hasValidJwt = ref.read(tokenStorageProvider).hasValidToken();
        if (hasValidJwt) return RouteNames.home;
        return null; // sigue al dialer
    },
    refreshListenable: ref.watch(authStateProvider),
    ...
);
```

---

## 7. Análisis: Credencial Embebida

### Infraestructura del backend disponible

```
collector_app_credentials {
    installation_id        ← ID único de la instalación
    credential_hash        ← Hash para autenticación
    credential_prefix      ← Prefijo legible (COB-2025-ABC)
    credential_version     ← Versión del esquema
    device_name            ← Nombre del dispositivo
    device_model           ← Modelo del dispositivo
    platform               ← android / ios
    app_version            ← Versión de la app
    app_build_number       ← Build number
    last_version_check_at  ← Última verificación de versión
}
```

### Opciones para embeber la credencial

**Opción A: `--dart-define` (RECOMENDADA para MVP)**
```bash
flutter build apk \
    --dart-define=CREDENTIAL_HASH=abc123 \
    --dart-define=INSTALLATION_ID=uuid-cobrador
```
Se lee con `const String.fromEnvironment('CREDENTIAL_HASH')`. Queda compilado en el binario.

**Opción B: `assets/credentials.json` por build**
Se genera JSON antes del build y se incluye como asset.

**Opción C: Servidor CI/CD (más compleja)**
Backend genera APK firmada con credenciales. Requiere GitHub Actions u otro CI/CD.

### Punto ideal de lectura

`LauncherController.decideDestination()` — ya fue diseñado para esto:
```dart
// Comentarios existentes en el código:
// "En Fase 2+: aquí se verificaría la credencial APK embebida"
// "En Fase 3+: aquí se verificaría la versión y login automático"
```

---

## 8. Flujo Ideal de Autenticación Automática

```
App inicia
    ↓
main.dart
    → flutter_dotenv.load()
    → inicializar SecureStorage
    ↓
GoRouter redirect guard:
    ¿JWT válido en SecureStorage?
    ├── SÍ → go('/home')          ← Directo, sin pasar por Dialer
    └── NO → go('/dialer')
    ↓
[Si no hay JWT — primera vez]
DialerScreen → código correcto → '/launcher'
    ↓
LauncherController.decideDestination() {
    1. Leer CREDENTIAL_HASH   (--dart-define)
    2. Leer INSTALLATION_ID   (--dart-define)
    3. Obtener device_info    (device_model, platform)
    4. Obtener package_info   (app_version, build_number)
    5. POST /api/collector-credentials/authenticate {
           credential_hash, installation_id,
           device_model, platform,
           app_version, build_number
       }
    6. Backend retorna JWT
    7. Guardar JWT en SecureStorage
    8. go('/home')
}
    ↓
HomeScreen (dashboard real del cobrador)
    ↓
Todas las llamadas API usan JWT del SecureStorage
    ↓
[Si JWT expira]
Interceptor HTTP detecta 401
    → Intenta refresh
    → Si falla → go('/dialer')
```

---

## 9. Archivos a Intervenir

### Modificaciones a archivos existentes

| Archivo | Cambio necesario | Impacto |
|:---|:---|:---|
| `main.dart` | Inicializar dotenv + SecureStorage | Bajo |
| `core/routing/app_router.dart` | Agregar redirect guard JWT | Medio |
| `core/routing/route_names.dart` | Rutas: `/activate`, `/update` | Bajo |
| `features/launcher/application/launcher_controller.dart` | Autenticación real vs. backend | Alto |
| `features/launcher/presentation/screens/launcher_screen.dart` | Estados de progreso reales | Bajo |
| `features/home/presentation/screens/home_screen.dart` | Pantalla real del cobrador | Alto |

### Archivos nuevos a crear

| Archivo | Propósito |
|:---|:---|
| `core/network/api_client.dart` | HTTP client con interceptores JWT |
| `core/network/auth_interceptor.dart` | Inyecta Bearer token en requests |
| `core/storage/token_storage.dart` | CRUD de JWT en SecureStorage |
| `core/auth/embedded_credential.dart` | Lectura de `--dart-define` |
| `core/auth/auth_service.dart` | POST de autenticación al backend |
| `core/auth/auth_provider.dart` | Estado global de autenticación |
| `features/launcher/domain/launcher_result.dart` | Tipos de resultado del launcher |

### Providers nuevos

| Provider | Tipo | Propósito |
|:---|:---|:---|
| `tokenStorageProvider` | `Provider` | Acceso al SecureStorage |
| `authServiceProvider` | `Provider` | Servicio HTTP de autenticación |
| `authStateProvider` | `AsyncNotifierProvider` | Estado global de sesión |
| `embeddedCredentialProvider` | `Provider` | Credencial compilada en APK |

---

## 10. Evaluación de Riesgos

### Seguridad

| Riesgo | Nivel | Mitigación |
|:---|:---|:---|
| Credencial extraída del APK | Medio | Hash inútil sin `installation_id` + `device_model` combinados |
| JWT robado del SecureStorage | Bajo-Medio | Android KeyStore hardware-backed |
| APK redistribuida a otro dispositivo | Medio | Device binding en backend rechaza IDs no registrados |
| Decompilación del código | Bajo | Hash solo no sirve sin las demás variables |

### Técnicos

| Riesgo | Nivel | Mitigación |
|:---|:---|:---|
| Sin red al primer inicio | Medio | Pantalla offline + reintento |
| JWT expirado sin red | Medio | Política de modo offline |
| Versión obsoleta de la app | Bajo | `last_version_check_at` fuerza update |

---

## 11. Ventajas de la Arquitectura Actual

1. **`LauncherController` fue diseñado explícitamente para esto.** Sus comentarios ya anticipan las fases.
2. **GoRouter soporta `redirect` nativo.** El guard JWT se agrega con ~10 líneas.
3. **`flutter_secure_storage` ya instalado.** Sin dependencias nuevas para JWT storage.
4. **`http` ya instalado.** Suficiente para el MVP.
5. **`flutter_dotenv` ya instalado.** Solo hay que activarlo en `main.dart`.
6. **Dialer completamente desacoplado del backend.** Se puede implementar autenticación sin tocar el Dialer.
7. **Features restantes son carpetas vacías.** Cero deuda técnica.

---

## 12. Recomendación Técnica — MVP APK Embebida

**Estrategia: `--dart-define` + `SecureStorage` + `LauncherController`**

```
Prioridad 1 — Infraestructura de red y storage
    Crear: api_client.dart, token_storage.dart, auth_service.dart
    Activar: flutter_dotenv en main.dart
    Instalar: device_info_plus, package_info_plus

Prioridad 2 — Credencial embebida
    Crear: embedded_credential.dart (lee --dart-define)
    Flujo de build: admin genera hash → flutter build apk --dart-define=...

Prioridad 3 — Router guard
    Modificar: app_router.dart con redirect que verifica JWT
    Rutas nuevas: /activate (primer inicio), /offline (sin red)

Prioridad 4 — LauncherController real
    Implementar: autenticación automática real
    Conectar: endpoint collector_app_credentials del backend

Prioridad 5 — HomeScreen real
    Implementar: dashboard del cobrador con datos del backend
```

**Impacto sobre código existente:**
- Archivos MODIFICADOS: 4
- Archivos NUEVOS: ~8
- **Módulo Dialer: NO se toca** (desacoplado correctamente)

---

## Resumen Ejecutivo

| Aspecto | Estado |
|:---|:---|
| **Arquitectura** | Feature-First + Clean Architecture. Sólida para escalar |
| **Estado de gestión** | Riverpod `NotifierProvider`. Correcto y moderno |
| **Navegación** | GoRouter declarativo. Preparado para guards |
| **Login actual** | NO existe. Solo código local `'134#'` en el Dialer |
| **JWT** | NO existe. `flutter_secure_storage` instalado pero vacío |
| **HTTP** | NO existe ninguna llamada. `http` instalado pero sin usar |
| **Backend conectado** | NO. Todo es local/hardcoded |
| **APK embebida soportada** | ✅ Sí. `LauncherController` ya la anticipa en sus comentarios |
| **Riesgo de implementación** | BAJO |
| **Esfuerzo estimado MVP** | 1 sesión (~8 archivos nuevos, 4 modificados) |
