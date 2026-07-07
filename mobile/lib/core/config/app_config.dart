// core/config/app_config.dart
// Configuración temporal hardcodeada para la Fase 2.2 de validación de comunicación.

class AppConfig {
  AppConfig._();

  /// URL base del backend. 
  /// Para emulador Android usa 'http://10.0.2.2:5079' (o el puerto configurado de WebApi).
  /// Para dispositivo físico usa la IP de tu PC o el dominio HTTPS de pruebas.
  static const String apiUrl = 'http://10.0.2.2:5000'; 

  /// Credencial de acceso móvil (token en texto plano).
  static const String credential = 'LSC_live_ESX-VBP6_f6lF1RASOQP8vikOKnw1JpO3db6W60dN6U';

  /// Identificador único del dispositivo (installationId).
  static const String installationId = 'd744b82d-88b9-4a9f-a0bb-d6023ea9a1b6';

  /// Metadatos del dispositivo móvil.
  static const String deviceName = 'Samsung Galaxy S23';
  static const String deviceModel = 'SM-G998B';
  static const String platform = 'Android';
  static const String appVersion = '1.0.0';
  static const int appBuildNumber = 45;
}
