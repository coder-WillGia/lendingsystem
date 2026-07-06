// features/dialer/presentation/widgets/call_button.dart
// Botón circular verde de llamada del Dialer Señuelo.
// No sabe qué pasa cuando se presiona. Solo recibe un callback.

import 'package:flutter/material.dart';

/// Botón verde circular con ícono de teléfono.
/// Agnóstico de la validación. Recibe [onPressed] desde la pantalla.
/// Preparado para mostrar un [CircularProgressIndicator] cuando [isLoading] es true.
class CallButton extends StatefulWidget {
  final VoidCallback onPressed;
  final bool isLoading;
  final double size;

  const CallButton({
    super.key,
    required this.onPressed,
    this.isLoading = false,
    this.size = 72.0,
  });

  @override
  State<CallButton> createState() => _CallButtonState();
}

class _CallButtonState extends State<CallButton>
    with SingleTickerProviderStateMixin {
  late final AnimationController _controller;
  late final Animation<double> _scaleAnimation;

  static const Color _buttonColor = Color(0xFF16A34A);
  static const Color _buttonPressedColor = Color(0xFF15803D);


  @override
  void initState() {
    super.initState();
    _controller = AnimationController(
      vsync: this,
      duration: const Duration(milliseconds: 100),
      reverseDuration: const Duration(milliseconds: 100),
    );
    _scaleAnimation = Tween<double>(
      begin: 1.0,
      end: 0.90,
    ).animate(CurvedAnimation(parent: _controller, curve: Curves.easeInOut));
  }

  @override
  void dispose() {
    _controller.dispose();
    super.dispose();
  }

  void _onTapDown(TapDownDetails _) => _controller.forward();
  void _onTapUp(TapUpDetails _) {
    _controller.reverse();
    widget.onPressed();
  }

  void _onTapCancel() => _controller.reverse();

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
        child: AnimatedContainer(
          duration: const Duration(milliseconds: 100),
          width: widget.size,
          height: widget.size,
          decoration: BoxDecoration(
            color: _controller.isAnimating ? _buttonPressedColor : _buttonColor,
            shape: BoxShape.circle,
            boxShadow: [
              BoxShadow(
                color: _buttonColor.withAlpha(56),
                blurRadius: 20,
                spreadRadius: 2,
                offset: const Offset(0, 8),
              ),
            ],
          ),
          child:
              widget.isLoading
                  ? const Center(
                    child: SizedBox(
                      width: 28,
                      height: 28,
                      child: CircularProgressIndicator(
                        color: Colors.white,
                        strokeWidth: 2.5,
                      ),
                    ),
                  )
                  : const Icon(
                    Icons.call_rounded,
                    color: Colors.white,
                    size: 30,
                  ),
        ),
      ),
    );
  }
}
