// features/home/presentation/screens/home_screen.dart
// Pantalla principal del cobrador. Destino final de Fase 1.
// No conoce el Dialer ni el Launcher.

import 'package:flutter/material.dart';

/// Pantalla operativa principal del cobrador.
/// Es el destino final del flujo Dialer → Launcher → Home.
/// No conoce ningún componente anterior en el flujo.
class HomeScreen extends StatelessWidget {
  const HomeScreen({super.key});

  static const Color _bgColor = Color(0xFF0F172A);
  static const Color _cardColor = Color(0xFF1E293B);
  static const Color _borderColor = Color(0xFF334155);
  static const Color _accentColor = Color(0xFF10B981);
  static const Color _textPrimary = Colors.white;
  static const Color _textSecondary = Color(0xFF94A3B8);
  static const Color _textBody = Color(0xFFE2E8F0);

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      backgroundColor: _bgColor,
      body: SafeArea(
        child: Center(
          child: Padding(
            padding: const EdgeInsets.symmetric(horizontal: 24.0),
            child: Container(
              padding: const EdgeInsets.all(32.0),
              decoration: BoxDecoration(
                color: _cardColor,
                borderRadius: BorderRadius.circular(24.0),
                boxShadow: [
                  BoxShadow(
                    color: Colors.black.withAlpha(102),
                    blurRadius: 16,
                    offset: const Offset(0, 8),
                  ),
                ],
                border: Border.all(color: _borderColor, width: 1),
              ),
              child: Column(
                mainAxisSize: MainAxisSize.min,
                children: [
                  // Ícono de verificación
                  Container(
                    padding: const EdgeInsets.all(16),
                    decoration: BoxDecoration(
                      color: _accentColor.withAlpha(26),
                      shape: BoxShape.circle,
                    ),
                    child: const Icon(
                      Icons.verified_user_rounded,
                      color: _accentColor,
                      size: 64,
                    ),
                  ),
                  const SizedBox(height: 24),

                  // Título
                  const Text(
                    'Lending System',
                    style: TextStyle(
                      fontSize: 24,
                      fontWeight: FontWeight.bold,
                      letterSpacing: 0.5,
                      color: _textPrimary,
                    ),
                  ),
                  const SizedBox(height: 8),
                  const Text(
                    'Control Operativo de Campo',
                    style: TextStyle(
                      fontSize: 14,
                      color: _textSecondary,
                      fontWeight: FontWeight.w500,
                    ),
                  ),

                  const SizedBox(height: 32),
                  const Divider(color: _borderColor, height: 1),
                  const SizedBox(height: 24),

                  // Estados de validación
                  _StatusItem(
                    icon: Icons.check_circle_outline_rounded,
                    text: 'Sesión iniciada correctamente',
                    textColor: _textBody,
                    iconColor: _accentColor,
                  ),
                  const SizedBox(height: 16),
                  _StatusItem(
                    icon: Icons.phonelink_setup_rounded,
                    text: 'Dispositivo validado',
                    textColor: _textBody,
                    iconColor: _accentColor,
                  ),
                  const SizedBox(height: 16),
                  _StatusItem(
                    icon: Icons.admin_panel_settings_outlined,
                    text: 'Cobrador autenticado',
                    textColor: _textBody,
                    iconColor: _accentColor,
                  ),
                ],
              ),
            ),
          ),
        ),
      ),
    );
  }
}

class _StatusItem extends StatelessWidget {
  final IconData icon;
  final String text;
  final Color iconColor;
  final Color textColor;

  const _StatusItem({
    required this.icon,
    required this.text,
    required this.iconColor,
    required this.textColor,
  });

  @override
  Widget build(BuildContext context) {
    return Row(
      children: [
        Icon(icon, color: iconColor, size: 24),
        const SizedBox(width: 16),
        Expanded(
          child: Text(
            text,
            style: TextStyle(
              fontSize: 16,
              color: textColor,
              fontWeight: FontWeight.w500,
            ),
          ),
        ),
      ],
    );
  }
}
