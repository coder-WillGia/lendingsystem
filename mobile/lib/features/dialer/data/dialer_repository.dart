// features/dialer/data/dialer_repository.dart
import 'dart:convert';
import 'package:http/http.dart' as http;
import 'package:flutter_riverpod/flutter_riverpod.dart';
import '../../../core/config/app_config.dart';

class DialerRepository {
  final http.Client _client;

  DialerRepository(this._client);

  /// Envía el código secreto del launcher y la credencial de la APK al backend para validación.
  /// Retorna true si el backend responde 200 (código correcto).
  /// Retorna false en caso de 400/401 o fallo de red.
  Future<bool> verifyLauncherCode(String launcherCode) async {
    final url = Uri.parse('${AppConfig.apiUrl}/api/v1/auth/verify-launcher-code');

    try {
      final response = await _client.post(
        url,
        headers: {
          'Content-Type': 'application/json',
        },
        body: jsonEncode({
          'credential': AppConfig.credential,
          'launcherCode': launcherCode,
        }),
      ).timeout(const Duration(seconds: 10));

      if (response.statusCode == 200) {
        final data = jsonDecode(response.body);
        return data['isValid'] == true;
      }
      return false;
    } catch (_) {
      return false;
    }
  }
}

final dialerRepositoryProvider = Provider<DialerRepository>((ref) {
  return DialerRepository(http.Client());
});
