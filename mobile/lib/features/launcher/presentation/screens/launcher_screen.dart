// features/launcher/presentation/screens/launcher_screen.dart
// Pantalla puente post-dialer. El árbitro de navegación.
// Muestra un splash breve mientras LauncherController decide el destino.
// El usuario la ve como una transición, no como una pantalla.

import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:go_router/go_router.dart';

import '../../../../core/routing/route_names.dart';
import '../../application/launcher_controller.dart';

/// Pantalla de transición entre el Dialer y la aplicación real.
///
/// Responsabilidades:
///   - Mostrar un splash/loader mientras el LauncherController evalúa
///   - Navegar al destino que el LauncherController decide
///   - NO valida códigos
///   - NO conoce el Dialer
///   - ES el único punto de decisión post-autenticación
class LauncherScreen extends ConsumerStatefulWidget {
  const LauncherScreen({super.key});

  @override
  ConsumerState<LauncherScreen> createState() => _LauncherScreenState();
}

class _LauncherScreenState extends ConsumerState<LauncherScreen>
    with SingleTickerProviderStateMixin {
  late final AnimationController _fadeController;
  late final Animation<double> _fadeAnimation;

  @override
  void initState() {
    super.initState();
    _fadeController = AnimationController(
      vsync: this,
      duration: const Duration(milliseconds: 400),
    )..forward();

    _fadeAnimation = CurvedAnimation(
      parent: _fadeController,
      curve: Curves.easeIn,
    );

    // Solicita la decisión al LauncherController al montar la pantalla.
    WidgetsBinding.instance.addPostFrameCallback((_) {
      _evaluate();
    });
  }

  Future<void> _evaluate() async {
    final controller = ref.read(launcherControllerProvider.notifier);
    final decision = await controller.decideDestination();

    if (!mounted) return;

    switch (decision) {
      case LauncherDecision.navigateToHome:
        context.go(RouteNames.home);
    }
  }

  @override
  void dispose() {
    _fadeController.dispose();
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    return FadeTransition(
      opacity: _fadeAnimation,
      child: const Scaffold(
        backgroundColor: Color(0xFF0D1117),
        body: Center(
          child: Column(
            mainAxisAlignment: MainAxisAlignment.center,
            children: [
              SizedBox(
                width: 36,
                height: 36,
                child: CircularProgressIndicator(
                  color: Color(0xFF22C55E),
                  strokeWidth: 2.5,
                ),
              ),
            ],
          ),
        ),
      ),
    );
  }
}
