// core/security/dialer_settings_provider.dart
// Provider Riverpod que expone DialerSettings al resto de la app.
// En fases futuras este provider puede leer desde .env o backend.

import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'dialer_settings.dart';

/// Provider global de la configuración del Dialer Señuelo.
/// Fase 1: retorna configuración hardcoded.
/// Fase 2+: puede evolucionar a FutureProvider que lee desde backend o .env.
final dialerSettingsProvider = Provider<DialerSettings>((ref) {
  return DialerSettings.phase1();
});
