// features/dialer/presentation/widgets/dial_display.dart
// Display del número marcado en el Dialer Señuelo.
// Usa FittedBox para adaptarse a cualquier tamaño de pantalla sin overflow.

import 'package:flutter/material.dart';

/// Display que muestra el código digitado y el mensaje de error.
/// Solo pinta. No valida, no interactúa.
class DialDisplay extends StatelessWidget {
  final String displayedCode;
  final bool showError;
  final double fontSize;

  const DialDisplay({
    super.key,
    required this.displayedCode,
    required this.showError,
    this.fontSize = 40.0,
  });

  static const Color _codeColor = Colors.white;
  static const Color _errorColor = Color(0xFFEF4444);
  static const Color _cursorColor = Color(0xFF22C55E);

  @override
  Widget build(BuildContext context) {
    return Column(
      mainAxisSize: MainAxisSize.min,
      mainAxisAlignment: MainAxisAlignment.center,
      children: [
        // Código digitado con FittedBox para evitar overflow
        AnimatedSwitcher(
          duration: const Duration(milliseconds: 150),
          transitionBuilder: (child, animation) => FadeTransition(
            opacity: animation,
            child: child,
          ),
          child: SizedBox(
            key: ValueKey(displayedCode),
            height: 52,
            child: Row(
              mainAxisAlignment: MainAxisAlignment.center,
              crossAxisAlignment: CrossAxisAlignment.center,
              children: [
                Flexible(
                  child: FittedBox(
                    fit: BoxFit.scaleDown,
                    child: Text(
                      displayedCode.isEmpty ? '' : displayedCode,
                      style: TextStyle(
                        fontSize: fontSize,
                        fontWeight: FontWeight.w300,
                        color: _codeColor,
                        letterSpacing: 6,
                      ),
                    ),
                  ),
                ),
                if (displayedCode.isNotEmpty)
                  _BlinkingCursor(color: _cursorColor),
              ],
            ),
          ),
        ),

        const SizedBox(height: 6),

        // Mensaje de error animado
        AnimatedOpacity(
          opacity: showError ? 1.0 : 0.0,
          duration: const Duration(milliseconds: 250),
          child: Row(
            mainAxisAlignment: MainAxisAlignment.center,
            children: [
              const Icon(
                Icons.error_outline_rounded,
                color: _errorColor,
                size: 13,
              ),
              const SizedBox(width: 5),
              const Text(
                'Código inválido',
                style: TextStyle(
                  fontSize: 12,
                  color: _errorColor,
                  fontWeight: FontWeight.w500,
                ),
              ),
            ],
          ),
        ),
      ],
    );
  }
}

/// Cursor parpadeante simple.
class _BlinkingCursor extends StatefulWidget {
  final Color color;
  const _BlinkingCursor({required this.color});

  @override
  State<_BlinkingCursor> createState() => _BlinkingCursorState();
}

class _BlinkingCursorState extends State<_BlinkingCursor>
    with SingleTickerProviderStateMixin {
  late final AnimationController _controller;

  @override
  void initState() {
    super.initState();
    _controller = AnimationController(
      vsync: this,
      duration: const Duration(milliseconds: 600),
    )..repeat(reverse: true);
  }

  @override
  void dispose() {
    _controller.dispose();
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    return FadeTransition(
      opacity: _controller,
      child: Container(
        width: 2,
        height: 30,
        margin: const EdgeInsets.only(left: 4),
        decoration: BoxDecoration(
          color: widget.color,
          borderRadius: BorderRadius.circular(1),
        ),
      ),
    );
  }
}
