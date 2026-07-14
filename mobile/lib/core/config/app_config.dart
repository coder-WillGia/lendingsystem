// core/config/app_config.dart
// Configuración dinámica por inyección de variables en tiempo de compilación.

class AppConfig {
  AppConfig._();

  static const String apiUrl = String.fromEnvironment(
    'API_URL',
    defaultValue: 'https://lendingsystem-production.up.railway.app',
  );

  // /// Credencial de acceso móvil embebida, leída con --dart-define=CREDENTIAL
  // static const String credential = String.fromEnvironment('CREDENTIAL');

  /// Credencial de acceso móvil embebida, leída con --dart-define=CREDENTIAL
  static const String credential = String.fromEnvironment(
    'CREDENTIAL',
    defaultValue: 'LSC_live_wWuGWTOcsL5FqBhk5QvqYo9BnzKEdz9uNndAAEUy4vg',
  );

  /// Metadatos del dispositivo móvil
  static const String deviceName = String.fromEnvironment(
    'DEVICE_NAME',
    defaultValue: 'Android Device',
  );
  static const String deviceModel = String.fromEnvironment(
    'DEVICE_MODEL',
    defaultValue: 'Generic Model',
  );
  static const String platform = 'Android';
  static const String appVersion = String.fromEnvironment(
    'APP_VERSION',
    defaultValue: '1.0.0',
  );
  static const int appBuildNumber = int.fromEnvironment(
    'BUILD_NUMBER',
    defaultValue: 45,
  );
}
