# Arquitectura Técnica: Dialer Señuelo + Launcher
### Lending System Mobile — Documento de Diseño v2.0
**Clasificación:** Confidencial | **Estado:** Pendiente de Aprobación

---

## Índice

1. [Resumen Ejecutivo](#1-resumen-ejecutivo)
2. [Decisiones de Diseño](#2-decisiones-de-diseño)
3. [Estructura de Directorios](#3-estructura-de-directorios)
4. [Diagrama de Capas](#4-diagrama-de-capas)
5. [Catálogo de Componentes y Responsabilidades](#5-catálogo-de-componentes-y-responsabilidades)
6. [Diagrama de Flujo de Navegación](#6-diagrama-de-flujo-de-navegación)
7. [Diagrama de Arquitectura de Capas](#7-diagrama-de-arquitectura-de-capas)
8. [Gestión del Código Secreto](#8-gestión-del-código-secreto)
9. [Separación UI / Lógica con Riverpod](#9-separación-ui--lógica-con-riverpod)
10. [Experiencia de Usuario](#10-experiencia-de-usuario)
11. [Roadmap de Evolución](#11-roadmap-de-evolución)
12. [Contrato de Interfaces](#12-contrato-de-interfaces)
13. [Dependencias del Proyecto](#13-dependencias-del-proyecto)
14. [Checklist de Aprobación](#14-checklist-de-aprobación)

---

## 1. Resumen Ejecutivo

### Problema

La implementación inicial del Dialer Señuelo presenta acoplamiento directo entre la capa de presentación del dialer y las rutas de la aplicación. El widget conoce `'/home'`, lo que viola el principio de responsabilidad única (SRP) y hace la arquitectura frágil ante cambios.

### Solución Propuesta

Introducir una **capa de Launcher** entre el Dialer y el resto de la aplicación. El Dialer se convierte en un componente completamente aislado que solo valida un código y emite un resultado. El Launcher es el único componente con poder de decisión sobre qué pantalla mostrar.

### Principios Rectores

| Principio | Aplicación |
|:---|:---|
| **SRP** (Single Responsibility) | Cada clase hace una sola cosa |
| **Dependency Inversion** | El Dialer depende de abstracciones, no de rutas concretas |
| **Open/Closed** | Nuevas rutas en Launcher sin tocar el Dialer |
| **Isolation** | El Dialer puede eliminarse o reemplazarse sin afectar el resto |
| **Feature-first** | Cada feature es una carpeta independiente y autónoma |

---

## 2. Decisiones de Diseño

### 2.1 ¿Por qué el Dialer NO navega directamente?

**Problema actual:**
```
DialerScreen → context.go('/home')  ← Acoplamiento directo a ruta
```

**Problema proyectado a futuro:**
```
DialerScreen → context.go('/home')
            → context.go('/login')   ← ¿Qué pasa cuando hay más destinos?
            → context.go('/update')
```
El dialer se convierte en un árbol de decisiones que no le corresponde.

**Solución adoptada:**
El Dialer emite únicamente un evento `DialerResult`. El Launcher suscribe ese evento y decide el destino. El Dialer nunca importa rutas, pantallas ni lógica de negocio.

---

### 2.2 ¿Por qué Riverpod y no setState/BLoC?

| Criterio | `setState` | BLoC | **Riverpod** |
|:---|:---:|:---:|:---:|
| Separación UI/Lógica | ❌ | ✅ | ✅ |
| Testabilidad | ❌ | ✅ | ✅ |
| Overhead de boilerplate | N/A | 🔴 Alto | 🟢 Bajo |
| Compatibilidad con Dart 3 | ✅ | ✅ | ✅ |
| Ya en `pubspec.yaml` | N/A | ❌ | ✅ |
| Integración con go_router | N/A | Manual | ✅ Nativa |

El proyecto ya incluye `flutter_riverpod: ^3.3.2`. Es la elección natural.

---

### 2.3 ¿Por qué un módulo `core/security/` para el código secreto?

`AppConstants` es un contenedor genérico. Mezcla constantes de UI, constantes de red y constantes de seguridad. Eso viola SRP.

El código secreto tiene propiedades únicas que justifican su propio módulo:
- **Confidencialidad**: No debe vivir junto a textos de UI
- **Evolución**: Debe poder leerse desde backend, archivo `.env` o configuración remota en el futuro
- **Múltiples códigos**: En fases posteriores puede haber un código por cobrador, por zona o por turno
- **Activación/Desactivación**: En producción puede desactivarse remotamente sin recompilar

---

## 3. Estructura de Directorios

```
lib/
│
├── core/                               ← Infraestructura compartida (sin UI)
│   ├── config/
│   │   └── app_config.dart             ← Entorno: base URL, timeouts, debug flags
│   ├── security/
│   │   ├── dialer_settings.dart        ← Configuración del código secreto
│   │   └── dialer_settings_provider.dart  ← Provider Riverpod de configuración
│   ├── routing/
│   │   ├── app_router.dart             ← GoRouter raíz con todas las rutas
│   │   └── route_names.dart            ← Constantes de rutas: '/dialer', '/launcher', etc.
│   └── theme/
│       └── app_theme.dart              ← Tema oscuro global compartido
│
├── features/                           ← Módulos independientes por dominio
│   │
│   ├── dialer/                         ← Feature: Señuelo (completamente aislado)
│   │   ├── domain/
│   │   │   └── dialer_result.dart      ← Enum/Sealed class: Success | Failure
│   │   ├── application/
│   │   │   ├── dialer_controller.dart  ← Notifier (Riverpod): estado y lógica
│   │   │   └── dialer_state.dart       ← Estado inmutable del dialer
│   │   └── presentation/
│   │       ├── screens/
│   │       │   └── dialer_screen.dart  ← Solo pinta el estado, cero lógica
│   │       └── widgets/
│   │           ├── dial_pad.dart       ← Grid de teclas
│   │           ├── dial_key.dart       ← Tecla individual reutilizable
│   │           ├── dial_display.dart   ← Display del número marcado
│   │           └── call_button.dart    ← Botón verde de llamada
│   │
│   ├── launcher/                       ← Feature: Árbitro de navegación
│   │   ├── application/
│   │   │   └── launcher_controller.dart  ← Decide destino post-dialer
│   │   └── presentation/
│   │       └── screens/
│   │           └── launcher_screen.dart  ← Pantalla puente (puede ser invisible)
│   │
│   ├── home/                           ← Feature: Pantalla principal del cobrador
│   │   └── presentation/
│   │       ├── screens/
│   │       │   └── home_screen.dart
│   │       └── widgets/
│   │           └── status_card.dart
│   │
│   ├── auth/                           ← [FUTURO] Login, credencial, sesión
│   │   └── (...)
│   │
│   ├── payments/                       ← [FUTURO] Cobros y pagos
│   │   └── (...)
│   │
│   ├── customers/                      ← [FUTURO] Clientes / deudores
│   │   └── (...)
│   │
│   └── collections/                    ← [FUTURO] Rondas de cobranza
│       └── (...)
│
└── main.dart                           ← Entry point: ProviderScope + MaterialApp.router
```

---

## 4. Diagrama de Capas

```mermaid
graph TB
    subgraph PRESENTATION["🎨 Presentation Layer"]
        DS[DialerScreen]
        LS[LauncherScreen]
        HS[HomeScreen]
    end

    subgraph APPLICATION["⚙️ Application Layer"]
        DC[DialerController<br/><i>Riverpod Notifier</i>]
        LC[LauncherController<br/><i>Riverpod Notifier</i>]
    end

    subgraph DOMAIN["📐 Domain Layer"]
        DR[DialerResult<br/><i>Success | Failure</i>]
        DST[DialerState<br/><i>Immutable</i>]
    end

    subgraph CORE["🔩 Core"]
        SEC[Dialer Settings<br/><i>core/security/</i>]
        RT[AppRouter<br/><i>go_router</i>]
        TH[AppTheme]
    end

    DS -->|"reads state"| DC
    DS -->|"calls methods"| DC
    DC -->|"validates against"| SEC
    DC -->|"emits"| DR
    LS -->|"listens to"| DR
    LS -->|"delegates to"| LC
    LC -->|"navigates"| RT
    RT -->|"renders"| HS

    style PRESENTATION fill:#1e3a5f,color:#fff
    style APPLICATION fill:#1a4731,color:#fff
    style DOMAIN fill:#3d2b1f,color:#fff
    style CORE fill:#2d1b4e,color:#fff
```

---

## 5. Catálogo de Componentes y Responsabilidades

### 5.1 Capa de Dominio

#### `dialer_result.dart`
```
Tipo: sealed class / enum
Responsabilidad única: Representar el resultado de una validación de código.

Valores:
  - DialerResult.success   → El código ingresado es válido
  - DialerResult.failure   → El código ingresado es inválido

NO conoce:
  - Rutas
  - Pantallas
  - Backend
  - UI

Dependencias: ninguna (puro Dart)
```

#### `dialer_state.dart`
```
Tipo: clase inmutable (@immutable)
Responsabilidad única: Representar el estado visual del dialer en un instante.

Campos:
  - String displayedCode     → Lo que se muestra en el display
  - bool showError           → Si se debe mostrar el mensaje de error
  - bool isValidating        → Si está en proceso de validación (para animación)

NO contiene lógica.
NO navega.
Es solo datos.
```

---

### 5.2 Capa de Aplicación

#### `DialerController` (Riverpod Notifier)
```
Tipo: Notifier<DialerState>
Responsabilidad única: Gestionar la lógica del dialer.

Métodos públicos:
  + addDigit(String digit)    → Agrega dígito al código (máx. N caracteres)
  + backspace()               → Borra último dígito
  + clearAll()                → Limpia el display completo
  + validate()                → Valida el código y emite DialerResult

Lógica interna:
  - Consulta Dialer Settings para obtener el código autorizado
  - Compara estrictamente (sin trim, sin toLowerCase)
  - Emite DialerResult.success o DialerResult.failure

NO conoce:
  - Rutas ('/home', '/launcher')
  - Pantallas (LauncherScreen, HomeScreen)
  - context de Flutter
  - go_router
```

#### `LauncherController`
```
Tipo: Notifier o clase de servicio
Responsabilidad única: Decidir el destino de navegación post-dialer.

Recibe: DialerResult.success (evento)

Decisiones actuales:
  Fase 1: siempre navega a '/home'

Decisiones futuras:
  Fase 2: → verifica credencial APK → navega a '/validate'
  Fase 3: → verifica versión → navega a '/update' o '/home'
  Fase 4: → sincroniza datos offline → navega a '/home'

NO está en el dialer.
ES el único punto de decisión de navegación post-autenticación.
```

---

### 5.3 Capa de Presentación

#### `DialerScreen`
```
Tipo: ConsumerWidget (Riverpod)
Responsabilidad única: Pintar el estado del DialerController.

Lee:
  - dialerState.displayedCode     → para el display
  - dialerState.showError         → para mostrar error
  - dialerState.isValidating      → para animación de carga

Llama:
  - controller.addDigit(digit)    → al presionar tecla
  - controller.backspace()        → al presionar borrar
  - controller.validate()         → al presionar botón verde

Escucha:
  - dialerResultProvider          → para detectar DialerResult.success
  - Al detectar success → navega a '/launcher' (único destino que conoce)

NO contiene:
  - Condicionales de negocio
  - Validaciones
  - Comparaciones de strings
  - Cualquier referencia a '/home'
```

#### `DialPad`
```
Tipo: StatelessWidget
Responsabilidad única: Renderizar el grid de 12 teclas.
Recibe: callback onDigitPressed
NO conoce: DialerController, estado, rutas
```

#### `DialKey`
```
Tipo: StatelessWidget
Responsabilidad única: Renderizar una tecla individual con dígito y sublabel.
Recibe: digit, subLabel, onPressed
Completamente reutilizable y testeable en aislamiento.
```

#### `DialDisplay`
```
Tipo: StatelessWidget
Responsabilidad única: Mostrar el código digitado y mensajes de error.
Recibe: displayedCode, showError
NO tiene estado propio.
```

#### `CallButton`
```
Tipo: StatelessWidget
Responsabilidad única: Botón circular verde con ícono de teléfono.
Recibe: onPressed, isLoading (para spinner futuro)
Agnóstico de la validación.
```

#### `LauncherScreen`
```
Tipo: ConsumerWidget (Riverpod) o ConsumerStatefulWidget
Responsabilidad única: Actuar como árbitro post-autenticación.

Al montarse:
  1. Ejecuta LauncherController.decideDestination()
  2. Muestra splash/loading mientras decide
  3. Navega al destino decidido

NO valida códigos.
NO conoce el dialer.
NO muestra UI propia en estado final (siempre redirige).
```

#### `HomeScreen`
```
Tipo: ConsumerWidget
Responsabilidad única: Pantalla operativa del cobrador.
NO conoce el dialer.
NO conoce el launcher.
ES el destino final de Fase 1.
```

---

## 6. Diagrama de Flujo de Navegación

```mermaid
sequenceDiagram
    actor U as Usuario
    participant DS as DialerScreen
    participant DC as DialerController
    participant SEC as DialarSettings
    participant LS as LauncherScreen
    participant LC as LauncherController
    participant HS as HomeScreen

    U->>DS: Abre APK
    DS->>DC: watch(dialerStateProvider)
    U->>DS: Marca dígitos (1, 3, 4, #)
    DS->>DC: addDigit(digit) x4
    DC-->>DS: state.displayedCode = '134#'
    U->>DS: Presiona botón verde
    DS->>DC: validate()
    DC->>SEC: getAuthorizedCode()
    SEC-->>DC: '134#'
    DC->>DC: compare('134#' == '134#') ✓
    DC-->>DS: DialerResult.success
    DS->>LS: context.go('/launcher')
    LS->>LC: decideDestination()
    LC->>LC: [Fase 1] → '/home'
    LC-->>LS: navigateTo('/home')
    LS->>HS: context.go('/home')
    HS-->>U: Pantalla principal del cobrador
```

---

## 7. Diagrama de Arquitectura de Capas

```mermaid
flowchart LR
    subgraph DIALER["Feature: Dialer (Aislado)"]
        direction TB
        DScreen["DialerScreen\n(pinta estado)"]
        DController["DialerController\n(lógica)"]
        DState["DialerState\n(datos)"]
        DResult["DialerResult\n(evento)"]
        DScreen -->|"calls"| DController
        DController -->|"emits"| DState
        DController -->|"emits"| DResult
        DScreen -->|"reads"| DState
    end

    subgraph SECURITY["Core: Security"]
        DSett["DialerSettings\n(código autorizado)"]
    end

    subgraph LAUNCHER["Feature: Launcher (Árbitro)"]
        LScreen["LauncherScreen"]
        LController["LauncherController\n(decide destino)"]
        LScreen -->|"delegates"| LController
    end

    subgraph HOME["Feature: Home"]
        HScreen["HomeScreen"]
    end

    DController -->|"reads"| DSett
    DResult -->|"triggers"| LScreen
    LController -->|"go_router"| HScreen

    style DIALER fill:#1e3a5f,color:#fff,stroke:#3b82f6
    style SECURITY fill:#2d1b4e,color:#fff,stroke:#8b5cf6
    style LAUNCHER fill:#1a4731,color:#fff,stroke:#22c55e
    style HOME fill:#3d2b1f,color:#fff,stroke:#f59e0b
```

---

## 8. Gestión del Código Secreto

### 8.1 Módulo: `core/security/dialer_settings.dart`

**¿Por qué no `AppConstants`?**

`AppConstants` es un contenedor genérico sin semántica de seguridad. Mezclar el código secreto con constantes de colores, URLs o textos viola el principio de responsabilidad única y expone el código a búsquedas accidentales en el repositorio.

**El módulo `dialer_settings.dart` es el único lugar donde vive la configuración del acceso.**

### 8.2 Diseño del Módulo

```
core/security/
├── dialer_settings.dart              ← Modelo de configuración
└── dialer_settings_provider.dart     ← Provider Riverpod (inyectable)
```

### 8.3 Campos del Modelo `DialerSettings`

| Campo | Tipo | Descripción |
|:---|:---|:---|
| `authorizedCodes` | `List<String>` | Lista de códigos válidos (hoy solo uno) |
| `isEnabled` | `bool` | Si el dialer está activo o redirige directo |
| `maxAttempts` | `int?` | Límite de intentos antes de bloquear (futuro) |
| `source` | `DialerCodeSource` | De dónde viene el código: `.hardcoded`, `.env`, `.remote` |

### 8.4 Enum `DialerCodeSource`

| Valor | Descripción | Fase |
|:---|:---|:---|
| `hardcoded` | Código fijo en el código fuente | Fase 1 |
| `dotenv` | Leído desde archivo `.env` embebido en build | Fase 2 |
| `remoteConfig` | Leído desde Firebase Remote Config o backend | Fase 3 |
| `encryptedBundle` | Embebido encriptado con clave del dispositivo | Fase 4 |

### 8.5 Preparado para Múltiples Códigos

La estructura `List<String> authorizedCodes` permite en el futuro:
- Un código por cobrador
- Un código maestro de administración
- Un código de emergencia de soporte
- Sin tocar la lógica del `DialerController`

---

## 9. Separación UI / Lógica con Riverpod

### 9.1 Árbol de Providers

```mermaid
graph TD
    A[dialerSettingsProvider\nProviderFamily] --> B[dialerControllerProvider\nNotifierProvider]
    B --> C[dialerStateProvider\nlee estado]
    B --> D[dialerResultProvider\nStreamProvider]
    D --> E[LauncherScreen\nescucha result]
    C --> F[DialerScreen\nlee estado]

    style A fill:#2d1b4e,color:#fff
    style B fill:#1a4731,color:#fff
    style C fill:#1e3a5f,color:#fff
    style D fill:#3d2b1f,color:#fff
    style E fill:#1a4731,color:#fff
    style F fill:#1e3a5f,color:#fff
```

### 9.2 Regla estricta de la UI

> **La UI nunca toma decisiones. Solo llama métodos del controller y pinta el estado.**

| Acción | ¿Quién la hace? |
|:---|:---|
| ¿Es válido el código? | `DialerController` |
| ¿Cuál es el código autorizado? | `DialerSettings` |
| ¿Adónde navegar? | `LauncherController` |
| ¿Qué mostrar en el display? | `DialerScreen` (lee `DialerState`) |
| ¿Cuántos caracteres máximo? | `DialerController` |
| ¿Mostrar error? | `DialerScreen` (lee `state.showError`) |

---

## 10. Experiencia de Usuario

### 10.1 Recorrido del Usuario (User Journey)

```mermaid
journey
    title Acceso a Lending System mediante Dialer Señuelo
    section Apertura
      Abrir APK: 5: Usuario
      Ver pantalla negra tipo dialer: 5: Usuario
    section Marcado
      Presionar tecla 1: 5: Usuario
      Ver "1" en display: 5: Sistema
      Presionar tecla 3: 5: Usuario
      Ver "13" en display: 5: Sistema
      Presionar tecla 4: 5: Usuario
      Ver "134" en display: 5: Sistema
      Presionar tecla #: 5: Usuario
      Ver "134#" en display: 5: Sistema
    section Validación
      Presionar botón verde: 5: Usuario
      Haptic feedback (medio): 5: Sistema
      Animación de carga breve: 5: Sistema
      Transición fade al Launcher: 5: Sistema
    section Acceso
      Ver pantalla principal: 5: Usuario
```

### 10.2 Especificaciones de Animaciones

| Elemento | Tipo | Duración | Curva |
|:---|:---|:---|:---|
| Feedback de tecla (presionar) | Scale down + up | 80ms | `easeInOut` |
| Aparición de dígito en display | `AnimatedSwitcher` fade | 150ms | `easeIn` |
| Mensaje de error "Código inválido" | `AnimatedOpacity` | 250ms | `easeIn` |
| Desaparición del error | `AnimatedOpacity` | 200ms | `easeOut` |
| Limpieza del display tras error | Limpiar + shake ligero | 300ms | `elasticOut` |
| Transición a Launcher | `FadeTransition` | 400ms | `easeInOut` |
| Transición Launcher → Home | `SlideTransition` (bottom-up) | 500ms | `fastOutSlowIn` |

### 10.3 Comportamiento del Botón de Llamada

| Estado | Comportamiento |
|:---|:---|
| Display vacío | Botón activo, pero validación inmediata falla silenciosamente |
| Display con código incorrecto | Muestra error, limpia display, botón vuelve a estado normal |
| Display con código correcto | Haptic + leve animación de escala + transición a launcher |
| (Futuro) Validando en backend | Spinner en el botón, teclas deshabilitadas |

### 10.4 Recomendaciones UX

> [!TIP]
> **No mostrar indicadores de carga** durante la validación local (Fase 1). La validación es instantánea. Un spinner innecesario genera ansiedad y puede delatar que algo está pasando.

> [!NOTE]
> **El dialer debe verse absolutamente legítimo.** El diseño debe ser indistinguible del marcador nativo de Android. Tipografía sans-serif, tonos de gris en los sub-labels, botón verde en posición estándar.

> [!IMPORTANT]
> **Nunca mostrar el código en texto plano en logs o mensajes de error.** El mensaje de error siempre debe ser genérico: `"Código inválido"`, nunca `"El código correcto es 134#"`.

---

## 11. Roadmap de Evolución

```mermaid
flowchart TD
    subgraph FASE1["🟢 Fase 1 — Actual"]
        F1A[Dialer] -->|DialerResult.success| F1B[Launcher]
        F1B -->|siempre| F1C[Home]
    end

    subgraph FASE2["🔵 Fase 2 — Validación de Credencial"]
        F2A[Dialer] -->|success| F2B[Launcher]
        F2B --> F2C{¿Credencial APK\nválida?}
        F2C -->|Sí| F2D[Home]
        F2C -->|No| F2E[ActivarAPK Screen]
    end

    subgraph FASE3["🟠 Fase 3 — Login Automático"]
        F3A[Dialer] -->|success| F3B[Launcher]
        F3B --> F3C{¿Versión\nactual?}
        F3C -->|Desactualizada| F3D[UpdateScreen]
        F3C -->|Vigente| F3E{¿Credencial\nválida?}
        F3E -->|Sí| F3F[Login Auto → Dashboard]
        F3E -->|No| F3G[ActivarAPK]
    end

    subgraph FASE4["🔴 Fase 4 — Offline First"]
        F4A[Dialer] -->|success| F4B[Launcher]
        F4B --> F4C{¿Hay\nconexión?}
        F4C -->|Sí| F4D[Sync → Home]
        F4C -->|No| F4E[Home Offline\n modo lectura]
    end

    FASE1 -.->|"Implementar\nLauncherController"| FASE2
    FASE2 -.->|"Agregar\nVersion Check"| FASE3
    FASE3 -.->|"Agregar\nOffline Support"| FASE4

    style FASE1 fill:#1a4731,color:#fff
    style FASE2 fill:#1e3a5f,color:#fff
    style FASE3 fill:#3d2b1f,color:#fff
    style FASE4 fill:#2d1b4e,color:#fff
```

### Detalle del Roadmap

| Fase | Trigger | LauncherController decide | Nuevas pantallas |
|:---|:---|:---|:---|
| **1** | DialerResult.success | Siempre → `/home` | — |
| **2** | + verificación de credencial APK embebida | `/home` o `/activate` | `ActivateScreen` |
| **3** | + verificación de versión + login automático | `/home`, `/update` o `/login` | `UpdateScreen`, `LoginScreen` |
| **4** | + estado de conectividad y sincronización | `/home` (online/offline) | `SyncScreen` |

> [!IMPORTANT]
> En ninguna de las fases 2, 3 y 4 se modifica el `DialerController` ni el `DialerScreen`. Solo evoluciona el `LauncherController`. Esto es el valor de la separación de responsabilidades.

---

## 12. Contrato de Interfaces

### 12.1 Interfaz del DialerController (métodos públicos)

| Método | Parámetros | Retorno | Descripción |
|:---|:---|:---|:---|
| `addDigit` | `String digit` | `void` | Agrega dígito al código (con límite) |
| `backspace` | — | `void` | Elimina último dígito |
| `clearAll` | — | `void` | Limpia todo el display |
| `validate` | — | `void` | Valida y emite `DialerResult` |

### 12.2 Contrato del Estado `DialerState`

| Campo | Tipo | Valor inicial |
|:---|:---|:---|
| `displayedCode` | `String` | `''` |
| `showError` | `bool` | `false` |
| `isValidating` | `bool` | `false` |

### 12.3 Contrato de `DialerSettings`

| Campo | Tipo | Valor Fase 1 |
|:---|:---|:---|
| `authorizedCodes` | `List<String>` | `['134#']` |
| `isEnabled` | `bool` | `true` |
| `source` | `DialerCodeSource` | `.hardcoded` |
| `maxCodeLength` | `int` | `10` |

---

## 13. Dependencias del Proyecto

### Estado actual `pubspec.yaml` (relevante para esta feature)

| Paquete | Versión | Uso en esta feature |
|:---|:---|:---|
| `flutter_riverpod` | `^3.3.2` | DialerController, LauncherController |
| `go_router` | `^17.0.0` | Rutas `/dialer`, `/launcher`, `/home` |
| `flutter_dotenv` | `^6.0.1` | Futura lectura del código desde `.env` |

### No se requiere agregar ningún paquete para Fase 1.

---

## 14. Checklist de Aprobación

### Arquitectura

- [ ] El Dialer no conoce ninguna ruta más allá de `/launcher`
- [ ] El Dialer no importa `HomeScreen` ni ninguna otra pantalla
- [ ] `DialerResult` es una clase de dominio puro (solo Dart)
- [ ] `LauncherController` es el único punto de decisión post-autenticación
- [ ] El código secreto vive en `core/security/dialer_settings.dart`
- [ ] La UI no contiene ninguna lógica de validación

### Riverpod

- [ ] `DialerController` extiende `Notifier<DialerState>`
- [ ] `DialerScreen` es un `ConsumerWidget`
- [ ] El estado es inmutable (`@immutable`)
- [ ] No se usa `setState` en ningún widget del dialer

### UX

- [ ] Animación de feedback en teclas especificada
- [ ] Transición Dialer → Launcher especificada
- [ ] Comportamiento del botón verde ante código incorrecto especificado
- [ ] Mensaje de error genérico (no revela el código correcto)

### Extensibilidad

- [ ] `DialerSettings.authorizedCodes` es una lista (no un String)
- [ ] `LauncherController` tiene estructura para agregar más decisiones
- [ ] La estructura de carpetas tiene espacio para `auth/`, `payments/`, `customers/`
