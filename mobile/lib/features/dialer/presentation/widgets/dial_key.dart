import 'package:flutter/material.dart';
import 'package:flutter/services.dart';

class DialKey extends StatefulWidget {
  final String digit;
  final String subLabel;
  final VoidCallback onPressed;
  final double digitFontSize;
  final double subFontSize;
  final double keyBorderRadius;

  const DialKey({
    super.key,
    required this.digit,
    required this.subLabel,
    required this.onPressed,
    this.digitFontSize = 24.0,
    this.subFontSize = 8.5,
    this.keyBorderRadius = 22.0,
  });

  @override
  State<DialKey> createState() => _DialKeyState();
}

class _DialKeyState extends State<DialKey> with SingleTickerProviderStateMixin {
  late final AnimationController _controller;
  late final Animation<Color?> _colorAnimation;

  // Colores: normal = blanco, presionado = gris oscuro como el original
  static const Color _normalColor  = Color(0xFFFBFBFE);
  static const Color _pressedColor = Color(0xFFD8D8DE);
  static const Color _digitColor   = Color(0xFF1C1B1F);
  static const Color _subColor     = Color(0xFF8A8A8F);

  bool _isPressed = false;

  @override
  void initState() {
    super.initState();
    // Animación de color: va al color presionado y vuelve
    _controller = AnimationController(
      vsync: this,
      duration: const Duration(milliseconds: 60),   // rápido al presionar
      reverseDuration: const Duration(milliseconds: 200), // suave al soltar
    );
    _colorAnimation = ColorTween(
      begin: _normalColor,
      end: _pressedColor,
    ).animate(CurvedAnimation(parent: _controller, curve: Curves.easeOut));
  }

  @override
  void dispose() {
    _controller.dispose();
    super.dispose();
  }

  Future<void> _onTapDown(TapDownDetails _) async {
    setState(() => _isPressed = true);
    _controller.forward();
  }

  Future<void> _onTapUp(TapUpDetails _) async {
    widget.onPressed();
    // Sonido del sistema (click de teclado)
    SystemSound.play(SystemSoundType.click);
    // La tecla permanece sombreada ~120ms antes de volver (efecto del original)
    await Future.delayed(const Duration(milliseconds: 120));
    if (mounted) {
      _controller.reverse();
      setState(() => _isPressed = false);
    }
  }

  void _onTapCancel() {
    _controller.reverse();
    if (mounted) setState(() => _isPressed = false);
  }

  @override
  Widget build(BuildContext context) {
    return GestureDetector(
      onTapDown: _onTapDown,
      onTapUp: _onTapUp,
      onTapCancel: _onTapCancel,
      child: AnimatedBuilder(
        animation: _colorAnimation,
        builder: (context, child) => Container(
          margin: const EdgeInsets.symmetric(horizontal: 5, vertical: 3),
          decoration: BoxDecoration(
            color: _colorAnimation.value,
            borderRadius: BorderRadius.circular(widget.keyBorderRadius),
            boxShadow: _isPressed
                ? const []  // sin sombra al presionar (efecto flatten)
                : const [
                    BoxShadow(
                      color: Color(0x18000000),
                      blurRadius: 4,
                      offset: Offset(0, 1.5),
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
                  fontWeight: FontWeight.w500, // bolder como el original
                  color: _digitColor,
                  height: 1.0,
                ),
              ),
              if (widget.subLabel.isNotEmpty) ...[
                SizedBox(height: widget.digitFontSize * 0.06),
                Text(
                  widget.subLabel,
                  style: TextStyle(
                    fontSize: widget.subFontSize,
                    fontWeight: FontWeight.w500,
                    color: _subColor,
                    letterSpacing: 1.2,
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
