import 'package:flutter/material.dart';

class CallButton extends StatefulWidget {
  final VoidCallback onPressed;
  final bool isLoading;
  final double width;
  final double height;
  final double labelFontSize;

  const CallButton({
    super.key,
    required this.onPressed,
    this.isLoading = false,
    this.width = 150.0,
    this.height = 56.0,
    this.labelFontSize = 15.0,
  });

  @override
  State<CallButton> createState() => _CallButtonState();
}

class _CallButtonState extends State<CallButton>
    with SingleTickerProviderStateMixin {
  late final AnimationController _controller;
  late final Animation<double> _scaleAnimation;

  static const Color _btnColor        = Color(0xFF1EA446);
  static const Color _btnPressedColor = Color(0xFF178038);

  @override
  void initState() {
    super.initState();
    _controller = AnimationController(
      vsync: this,
      duration: const Duration(milliseconds: 100),
      reverseDuration: const Duration(milliseconds: 100),
    );
    _scaleAnimation = Tween<double>(begin: 1.0, end: 0.94).animate(
      CurvedAnimation(parent: _controller, curve: Curves.easeInOut),
    );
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
    final iconSz = widget.height * 0.44;

    return GestureDetector(
      onTapDown: _onTapDown,
      onTapUp: _onTapUp,
      onTapCancel: _onTapCancel,
      child: AnimatedBuilder(
        animation: _scaleAnimation,
        builder: (context, child) =>
            Transform.scale(scale: _scaleAnimation.value, child: child),
        child: AnimatedContainer(
          duration: const Duration(milliseconds: 100),
          width: widget.width,
          height: widget.height,
          decoration: BoxDecoration(
            color: _controller.isAnimating ? _btnPressedColor : _btnColor,
            borderRadius: BorderRadius.circular(widget.height / 2),
          ),
          child: widget.isLoading
              ? Center(
                  child: SizedBox(
                    width: iconSz,
                    height: iconSz,
                    child: const CircularProgressIndicator(
                      color: Colors.white,
                      strokeWidth: 2.5,
                    ),
                  ),
                )
              : Row(
                  mainAxisAlignment: MainAxisAlignment.center,
                  children: [
                    Icon(Icons.call_rounded, color: Colors.white, size: iconSz),
                    SizedBox(width: widget.height * 0.18),
                    Text(
                      'Call',
                      style: TextStyle(
                        color: Colors.white,
                        fontSize: widget.labelFontSize,
                        fontWeight: FontWeight.w500,
                        letterSpacing: 0.2,
                      ),
                    ),
                  ],
                ),
        ),
      ),
    );
  }
}
