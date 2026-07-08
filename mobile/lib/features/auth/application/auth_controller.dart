// features/auth/application/auth_controller.dart
import 'package:flutter_riverpod/flutter_riverpod.dart';
import '../../../core/config/app_config.dart';
import '../../../core/storage/secure_storage_service.dart';
import '../data/auth_repository.dart';
import 'auth_state.dart';

class AuthController extends Notifier<AuthState> {
  @override
  AuthState build() => const AuthInitial();

  Future<void> loginWithEmbeddedCredential() async {
    state = const AuthLoading();

    try {
      final repository = ref.read(authRepositoryProvider);
      final storageService = ref.read(secureStorageProvider);

      final installationId = await storageService.getOrCreateInstallationId();

      final response = await repository.loginApk(
        credential: AppConfig.credential,
        installationId: installationId,
        deviceName: AppConfig.deviceName,
        deviceModel: AppConfig.deviceModel,
        platform: AppConfig.platform,
        appVersion: AppConfig.appVersion,
        appBuildNumber: AppConfig.appBuildNumber,
      );

      // Guardar tokens en almacenamiento seguro
      await storageService.saveTokens(
        accessToken: response.accessToken,
        refreshToken: response.refreshToken,
        expiresAt: response.expiresAt,
      );

      state = AuthAuthenticated(
        response: response,
        appVersion: '${AppConfig.appVersion}+${AppConfig.appBuildNumber}',
      );
    } on AuthException catch (e) {
      final storageService = ref.read(secureStorageProvider);
      await storageService.clearAll();
      state = AuthBlocked(errorMessage: e.message);
    } catch (e) {
      state = AuthBlocked(
        errorMessage: 'Error de conexión con el backend.\n${e.toString()}',
      );
    }
  }
}

final authControllerProvider = NotifierProvider<AuthController, AuthState>(AuthController.new);
