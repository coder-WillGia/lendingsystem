// features/launcher/application/launcher_controller.dart
// Único árbitro de navegación post-dialer.
// Hoy siempre navega a '/home'.
// En fases futuras evaluará: credencial APK, versión, conectividad, login.

import 'package:flutter_riverpod/flutter_riverpod.dart';

/// Enum de decisiones posibles del Launcher.
/// Crece con cada fase del roadmap sin modificar DialerController.
enum LauncherDecision {
  /// Fase 1: ir directo a la pantalla principal.
  navigateToHome,

  // Fase 2+: activar credencial APK
  // navigateToActivation,

  // Fase 3+: actualización obligatoria
  // navigateToUpdate,

  // Fase 3+: login automático
  // navigateToLogin,

  // Fase 4+: sincronización offline
  // navigateToSync,
}

/// Notifier que decide el destino de navegación post-autenticación.
/// Es el único punto de la app con poder de decisión sobre qué sigue después
/// de que el Dialer valida correctamente el código secreto.
class LauncherController extends Notifier<LauncherDecision?> {
  @override
  LauncherDecision? build() => null;

  /// Evalúa el estado actual de la app y decide el siguiente destino.
  /// Fase 1: siempre retorna [LauncherDecision.navigateToHome].
  /// Fases futuras: puede verificar credencial, versión, conectividad.
  Future<LauncherDecision> decideDestination() async {
    state = null; // Limpiar decisión anterior mientras evalúa

    // ── Fase 1: Decisión directa ──
    // En Fase 2+: aquí se verificaría la credencial APK embebida
    // En Fase 3+: aquí se verificaría la versión y login automático
    // En Fase 4+: aquí se verificaría el estado de sincronización offline
    await Future.delayed(
      const Duration(milliseconds: 400),
    ); // Simula evaluación

    const decision = LauncherDecision.navigateToHome;
    state = decision;
    return decision;
  }
}

/// Provider global del LauncherController.
final launcherControllerProvider =
    NotifierProvider<LauncherController, LauncherDecision?>(
      LauncherController.new,
    );
