// features/dialer/application/dialer_state.dart
// Estado inmutable del Dialer Señuelo.
// Solo contiene datos. Cero lógica. La UI lo lee y lo pinta.

import 'package:flutter/foundation.dart';
import '../domain/dialer_result.dart';

/// Estado inmutable del DialerController.
/// Representa un snapshot de la UI del dialer en un instante de tiempo.
@immutable
class DialerState {
  /// Código que se muestra en el display del dialer.
  final String displayedCode;

  /// Si se debe mostrar el mensaje de error "Código inválido".
  final bool showError;

  /// Si está procesando la validación (para animaciones futuras).
  final bool isValidating;

  /// Último resultado de validación. Null si nunca se ha intentado.
  final DialerResult? lastResult;

  const DialerState({
    this.displayedCode = '',
    this.showError = false,
    this.isValidating = false,
    this.lastResult,
  });

  /// Estado inicial limpio.
  factory DialerState.initial() => const DialerState();

  /// Crea una copia del estado con campos modificados.
  DialerState copyWith({
    String? displayedCode,
    bool? showError,
    bool? isValidating,
    DialerResult? lastResult,
  }) {
    return DialerState(
      displayedCode: displayedCode ?? this.displayedCode,
      showError: showError ?? this.showError,
      isValidating: isValidating ?? this.isValidating,
      lastResult: lastResult ?? this.lastResult,
    );
  }
}
