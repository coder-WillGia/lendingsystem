// features/dialer/domain/dialer_result.dart
// Resultado de la validación del código secreto.
// Es un tipo de dominio puro (solo Dart, sin dependencias de Flutter).
// El Dialer emite este resultado. El Launcher lo consume.

/// Resultado sellado de la validación del código del Dialer Señuelo.
/// El Dialer no sabe qué hacer con este resultado.
/// El Launcher decide qué pantalla mostrar basándose en él.
sealed class DialerResult {
  const DialerResult();
}

/// El código ingresado coincide con uno de los códigos autorizados.
final class DialerSuccess extends DialerResult {
  const DialerSuccess();
}

/// El código ingresado no es válido.
final class DialerFailure extends DialerResult {
  const DialerFailure();
}
