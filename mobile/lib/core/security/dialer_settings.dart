// core/security/dialer_settings.dart
// Módulo exclusivo de seguridad del Dialer Señuelo.
// NO usar AppConstants para esto. El código secreto tiene su propio módulo
// para soportar múltiples códigos, fuentes dinámicas y activación remota.

/// Fuente desde donde proviene la configuración del código secreto.
enum DialerCodeSource {
  /// Código fijo en el código fuente. Usado en Fase 1.
  hardcoded,

  /// Leído desde archivo .env embebido durante el build. Fase 2.
  dotenv,

  /// Leído desde backend o Remote Config. Fase 3.
  remote,
}

/// Configuración completa del Dialer Señuelo.
/// Preparada para soportar múltiples códigos, activación dinámica
/// y lectura desde fuentes externas en fases futuras.
class DialerSettings {
  /// Lista de códigos autorizados. Hoy contiene solo uno.
  /// En el futuro puede haber un código por cobrador, por zona o por turno.
  final List<String> authorizedCodes;

  /// Si el dialer está activo. Si es false, la app puede saltar directo al launcher.
  final bool isEnabled;

  /// Longitud máxima permitida en el display.
  final int maxCodeLength;

  /// Fuente de los códigos autorizados.
  final DialerCodeSource source;

  const DialerSettings({
    required this.authorizedCodes,
    this.isEnabled = true,
    this.maxCodeLength = 10,
    this.source = DialerCodeSource.hardcoded,
  });

  /// Configuración por defecto para Fase 1.
  /// El único código autorizado es '134#'.
  factory DialerSettings.phase1() {
    return const DialerSettings(
      authorizedCodes: ['134#'],
      isEnabled: true,
      maxCodeLength: 10,
      source: DialerCodeSource.hardcoded,
    );
  }

  /// Valida si el código ingresado está en la lista de autorizados.
  /// Comparación estricta: sin trim, sin toLowerCase.
  bool isAuthorized(String code) {
    return authorizedCodes.contains(code);
  }
}
