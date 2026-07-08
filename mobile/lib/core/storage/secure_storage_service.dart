// core/storage/secure_storage_service.dart
import 'dart:math';
import 'package:flutter_secure_storage/flutter_secure_storage.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

class SecureStorageService {
  final FlutterSecureStorage _storage;

  SecureStorageService(this._storage);

  static const String _accessTokenKey = 'access_token';
  static const String _refreshTokenKey = 'refresh_token';
  static const String _expiresAtKey = 'expires_at';
  static const String _installationIdKey = 'device_installation_id';

  Future<void> saveTokens({
    required String accessToken,
    required String refreshToken,
    required String expiresAt,
  }) async {
    await _storage.write(key: _accessTokenKey, value: accessToken);
    await _storage.write(key: _refreshTokenKey, value: refreshToken);
    await _storage.write(key: _expiresAtKey, value: expiresAt);
  }

  Future<String?> getAccessToken() async {
    return await _storage.read(key: _accessTokenKey);
  }

  Future<String?> getRefreshToken() async {
    return await _storage.read(key: _refreshTokenKey);
  }

  Future<String?> getExpiresAt() async {
    return await _storage.read(key: _expiresAtKey);
  }

  /// Obtiene o genera un identificador de instalación único y persistente.
  Future<String> getOrCreateInstallationId() async {
    String? id = await _storage.read(key: _installationIdKey);
    if (id == null) {
      id = _generateUuidV4();
      await _storage.write(key: _installationIdKey, value: id);
    }
    return id;
  }

  Future<void> clearAll() async {
    await _storage.delete(key: _accessTokenKey);
    await _storage.delete(key: _refreshTokenKey);
    await _storage.delete(key: _expiresAtKey);
  }

  /// Generador nativo de UUID v4 para evitar dependencias externas.
  String _generateUuidV4() {
    final random = Random.secure();
    final chars = List.generate(36, (i) {
      if (i == 8 || i == 13 || i == 18 || i == 23) return '-';
      if (i == 14) return '4'; // versión 4
      final hex = random.nextInt(16).toRadixString(16);
      if (i == 19) {
        // Variante 8, 9, a o b
        return ((random.nextInt(4) + 8).toRadixString(16));
      }
      return hex;
    });
    return chars.join();
  }
}

final secureStorageProvider = Provider<SecureStorageService>((ref) {
  return SecureStorageService(const FlutterSecureStorage());
});
