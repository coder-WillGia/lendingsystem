// features/dialer/presentation/widgets/dial_key.dart
// Tecla individual del pad numérico.
// Stateless, reutilizable, testeable en aislamiento.

import 'package:flutter/material.dart';

/// Una tecla individual del marcador telefónico.
/// Muestra un dígito principal y un sub-label (ej: "ABC") debajo.
class DialKey extends StatefulWidget {
  final String digit;
  final String subLabel;
  final VoidCallback onPressed;
  final double digitFontSize;
  final double subFontSize;

  const DialKey({
    super.key,
    required this.digit,
    required this.subLabel,
    required this.onPressed,
    this.digitFontSize = 26.0,
    this.subFontSize = 9.0,
  });

  @override
  State<DialKey> createState() => _DialKeyState();
}

class _DialKeyState extends State<DialKey> with SingleTickerProviderStateMixin {
  late final AnimationController _animController;
  late final Animation<double> _scaleAnimation;

  static const Color _surfaceColor = Color(0xFFFBFBFE);
  static const Color _pressedColor = Color(0xFFE7EAF3);
  static const Color _digitColor = Color(0xFF1F2937);
  static const Color _subLabelColor = Color(0xFF8A94A6);

  @override
  void initState() {
    super.initState();
    _animController = AnimationController(
      vsync: this,
      duration: const Duration(milliseconds: 80),
      reverseDuration: const Duration(milliseconds: 80),
    );
    _scaleAnimation = Tween<double>(begin: 1.0, end: 0.88).animate(
      CurvedAnimation(parent: _animController, curve: Curves.easeInOut),
    );
  }

  @override
  void dispose() {
    _animController.dispose();
    super.dispose();
  }

  void _onTapDown(TapDownDetails _) => _animController.forward();
  void _onTapUp(TapUpDetails _) {
    _animController.reverse();
    widget.onPressed();
  }

  void _onTapCancel() => _animController.reverse();

  @override
  Widget build(BuildContext context) {
    return GestureDetector(
      onTapDown: _onTapDown,
      onTapUp: _onTapUp,
      onTapCancel: _onTapCancel,
      child: AnimatedBuilder(
        animation: _scaleAnimation,
        builder:
            (context, child) =>
                Transform.scale(scale: _scaleAnimation.value, child: child),
        child: Container(
          margin: const EdgeInsets.symmetric(horizontal: 10, vertical: 8),
          decoration: BoxDecoration(
            color: _animController.isAnimating ? _pressedColor : _surfaceColor,
            shape: BoxShape.circle,
            boxShadow: const [
              BoxShadow(
                color: Color(0x080F172A),
                blurRadius: 8,
                offset: Offset(0, 2),
              ),
            ],
          ),
          child: Column(
            mainAxisAlignment: MainAxisAlignment.center,
            children: [
              Text(
                widget.digit,
                style: TextStyle(
                  fontSize: widget.digitFontSize,
                  fontWeight: FontWeight.w400,
                  color: _digitColor,
                  height: 1.0,
                ),
              ),
              if (widget.subLabel.isNotEmpty) ...[
                const SizedBox(height: 2),
                Text(
                  widget.subLabel,
                  style: TextStyle(
                    fontSize: widget.subFontSize,
                    fontWeight: FontWeight.w600,
                    color: _subLabelColor,
                    letterSpacing: 1.5,
                    height: 1.0,
                  ),
                ),
              ],
            ],
          ),
        ),
      ),
    );
  }
}
