// features/auth/presentation/screens/block_screen.dart
import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:lendingsystem_mobile/features/auth/application/auth_controller.dart';
import 'package:lendingsystem_mobile/features/auth/application/auth_state.dart';

class BlockScreen extends ConsumerWidget {
  const BlockScreen({super.key});

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final authState = ref.watch(authControllerProvider);
    String errorMessage = 'Acceso denegado.\nComuníquese con el administrador.';

    if (authState is AuthBlocked) {
      errorMessage = authState.errorMessage;
    }

    return Scaffold(
      backgroundColor: const Color(0xFF110707), // Rojo oscuro opaco
      body: SafeArea(
        child: Center(
          child: Padding(
            padding: const EdgeInsets.symmetric(horizontal: 32.0),
            child: Column(
              mainAxisAlignment: MainAxisAlignment.center,
              children: [
                // Ícono de Bloqueo / Peligro
                Container(
                  padding: const EdgeInsets.all(20),
                  decoration: BoxDecoration(
                    color: Colors.redAccent.withAlpha(26),
                    shape: BoxShape.circle,
                    border: Border.all(
                      color: Colors.redAccent.withAlpha(76),
                      width: 2,
                    ),
                  ),
                  child: const Icon(
                    Icons.gpp_bad_rounded,
                    color: Colors.redAccent,
                    size: 64,
                  ),
                ),
                const SizedBox(height: 32),

                // Título de Bloqueo
                const Text(
                  'ACCESO DENEGADO',
                  textAlign: TextAlign.center,
                  style: TextStyle(
                    fontSize: 22,
                    fontWeight: FontWeight.bold,
                    letterSpacing: 1.2,
                    color: Colors.white,
                  ),
                ),
                const SizedBox(height: 16),

                // Mensaje detallado
                Text(
                  errorMessage,
                  textAlign: TextAlign.center,
                  style: const TextStyle(
                    fontSize: 15,
                    color: Color(0xFFE2E8F0),
                    height: 1.5,
                  ),
                ),
                const SizedBox(height: 48),

                // Botón de reintento simple para pruebas del MVP
                TextButton.icon(
                  onPressed: () {
                    ref.read(authControllerProvider.notifier).loginWithEmbeddedCredential();
                  },
                  icon: const Icon(Icons.refresh_rounded, color: Colors.redAccent),
                  label: const Text(
                    'Reintentar Conexión',
                    style: TextStyle(color: Colors.redAccent, fontWeight: FontWeight.bold),
                  ),
                ),
              ],
            ),
          ),
        ),
      ),
    );
  }
}
