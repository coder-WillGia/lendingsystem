// features/dialer/application/dialer_controller.dart
// Controlador del Dialer Señuelo usando Riverpod Notifier.
// Contiene TODA la lógica. La UI no toma decisiones.

import 'package:flutter_riverpod/flutter_riverpod.dart';
import '../../../core/security/dialer_settings_provider.dart';
import '../domain/dialer_result.dart';
import 'dialer_state.dart';

/// Notifier que gestiona la lógica completa del Dialer Señuelo.
///
/// Responsabilidades:
///   - Agregar dígitos al código
///   - Borrar dígitos
///   - Validar el código contra DialerSettings
///   - Emitir DialerResult (no navega, no conoce rutas)
class DialerController extends Notifier<DialerState> {
  @override
  DialerState build() => DialerState.initial();

  /// Agrega un dígito al código mostrado en el display.
  /// Respeta el límite de longitud definido en DialerSettings.
  void addDigit(String digit) {
    final settings = ref.read(dialerSettingsProvider);
    if (state.displayedCode.length >= settings.maxCodeLength) return;

    state = state.copyWith(
      displayedCode: state.displayedCode + digit,
      showError: false,
    );
  }

  /// Elimina el último dígito del display.
  void backspace() {
    if (state.displayedCode.isEmpty) return;
    state = state.copyWith(
      displayedCode: state.displayedCode.substring(
        0,
        state.displayedCode.length - 1,
      ),
      showError: false,
    );
  }

  /// Limpia completamente el display.
  void clearAll() {
    state = state.copyWith(displayedCode: '', showError: false);
  }

  /// Valida el código ingresado contra la lista de códigos autorizados.
  /// Emite [DialerSuccess] o [DialerFailure] a través del estado.
  /// NO navega. NO conoce rutas. Solo valida y emite resultado.
  DialerResult validate() {
    final settings = ref.read(dialerSettingsProvider);

    if (!settings.isEnabled) {
      // Si el dialer está desactivado, siempre pasa (Fase 2+ feature)
      final result = const DialerSuccess();
      state = state.copyWith(lastResult: result, showError: false);
      return result;
    }

    if (settings.isAuthorized(state.displayedCode)) {
      final result = const DialerSuccess();
      state = state.copyWith(
        lastResult: result,
        showError: false,
        isValidating: false,
      );
      return result;
    } else {
      final result = const DialerFailure();
      state = state.copyWith(
        lastResult: result,
        showError: true,
        displayedCode: '',
        isValidating: false,
      );
      return result;
    }
  }
}

/// Provider global del DialerController.
final dialerControllerProvider =
    NotifierProvider<DialerController, DialerState>(DialerController.new);
