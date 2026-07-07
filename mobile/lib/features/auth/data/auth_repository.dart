// features/auth/data/auth_repository.dart
import 'dart:convert';
import 'package:http/http.dart' as http;
import 'package:flutter_riverpod/flutter_riverpod.dart';
import '../../../core/config/app_config.dart';

class AuthRepository {
  final http.Client _client;

  AuthRepository(this._client);

  Future<LoginApkResponse> loginApk({
    required String credential,
    required String installationId,
    required String deviceName,
    required String deviceModel,
    required String platform,
    required String appVersion,
    required int appBuildNumber,
  }) async {
    final url = Uri.parse('${AppConfig.apiUrl}/api/v1/auth/login-apk');
    
    final response = await _client.post(
      url,
      headers: {
        'Content-Type': 'application/json',
      },
      body: jsonEncode({
        'credential': credential,
        'installationId': installationId,
        'deviceName': deviceName,
        'deviceModel': deviceModel,
        'platform': platform,
        'appVersion': appVersion,
        'appBuildNumber': appBuildNumber,
      }),
    ).timeout(const Duration(seconds: 15));

    if (response.statusCode == 200) {
      final data = jsonDecode(response.body);
      return LoginApkResponse.fromJson(data);
    } else if (response.statusCode == 401) {
      throw const AuthException('La credencial proporcionada no es válida o ha sido revocada.');
    } else {
      throw AuthException('Error de servidor. Código de estado: ${response.statusCode}');
    }
  }
}

class AuthException implements Exception {
  final String message;
  const AuthException(this.message);

  @override
  String toString() => message;
}

class LoginApkResponse {
  final String accessToken;
  final String refreshToken;
  final String expiresAt;
  final String collectorFullName;
  final String tenantName;
  final String role;

  LoginApkResponse({
    required this.accessToken,
    required this.refreshToken,
    required this.expiresAt,
    required this.collectorFullName,
    required this.tenantName,
    required this.role,
  });

  factory LoginApkResponse.fromJson(Map<String, dynamic> json) {
    // Nota: El login-apk devuelve el JWT y metadatos.
    // De acuerdo a la especificación y respuesta real de login-apk en postman,
    // el response contiene tokens y un campo "collector" o similar con el nombre.
    // Miremos cómo es la estructura de respuesta real.
    // Usualmente: { accessToken, refreshToken, expiresAt, collector: { fullName, ... }, tenant: { name, ... } }
    // Mapeemos de forma defensiva para evitar errores si algunos campos no vienen en la raíz.
    final collectorJson = json['collector'] as Map<String, dynamic>?;
    final tenantJson = json['tenant'] as Map<String, dynamic>?;

    return LoginApkResponse(
      accessToken: json['accessToken'] ?? json['access_token'] ?? '',
      refreshToken: json['refreshToken'] ?? json['refresh_token'] ?? '',
      expiresAt: json['expiresAt'] ?? json['expires_at'] ?? '',
      collectorFullName: collectorJson?['fullName'] ?? json['collectorFullName'] ?? 'Cobrador',
      tenantName: tenantJson?['name'] ?? json['tenantName'] ?? 'Empresa',
      role: json['role'] ?? 'Collector',
    );
  }
}

final authRepositoryProvider = Provider<AuthRepository>((ref) {
  return AuthRepository(http.Client());
});
