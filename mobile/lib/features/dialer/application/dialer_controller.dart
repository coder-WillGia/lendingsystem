// features/dialer/application/dialer_controller.dart
import 'package:flutter_riverpod/flutter_riverpod.dart';
import '../../../core/security/dialer_settings_provider.dart';
import '../data/dialer_repository.dart';
import '../domain/dialer_result.dart';
import 'dialer_state.dart';

/// Notifier que gestiona la lógica completa del Dialer Señuelo.
class DialerController extends Notifier<DialerState> {
  @override
  DialerState build() => DialerState.initial();

  /// Agrega un dígito al código mostrado en el display.
  void addDigit(String digit) {
    if (state.isValidating) return;
    
    final settings = ref.read(dialerSettingsProvider);
    if (state.displayedCode.length >= settings.maxCodeLength) return;

    state = state.copyWith(
      displayedCode: state.displayedCode + digit,
      showError: false,
    );
  }

  /// Elimina el último dígito del display.
  void backspace() {
    if (state.isValidating) return;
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
    if (state.isValidating) return;
    state = state.copyWith(displayedCode: '', showError: false);
  }

  /// Valida el código ingresado contra el backend de manera asíncrona.
  /// Emite [DialerSuccess] o [DialerFailure] a través del estado.
  Future<DialerResult> validate() async {
    if (state.isValidating) return const DialerFailure();

    final inputCode = state.displayedCode;
    if (inputCode.isEmpty) return const DialerFailure();

    state = state.copyWith(isValidating: true, showError: false);

    final repository = ref.read(dialerRepositoryProvider);
    final isValid = await repository.verifyLauncherCode(inputCode);

    if (isValid) {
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
