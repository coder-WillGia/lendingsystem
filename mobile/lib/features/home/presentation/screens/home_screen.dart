// features/home/presentation/screens/home_screen.dart
import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:lendingsystem_mobile/features/auth/application/auth_controller.dart';
import 'package:lendingsystem_mobile/features/auth/application/auth_state.dart';

class HomeScreen extends ConsumerWidget {
  const HomeScreen({super.key});

  static const Color _bgColor = Color(0xFF0F172A);
  static const Color _cardColor = Color(0xFF1E293B);
  static const Color _borderColor = Color(0xFF334155);
  static const Color _accentColor = Color(0xFF10B981);
  static const Color _textPrimary = Colors.white;
  static const Color _textSecondary = Color(0xFF94A3B8);
  static const Color _textBody = Color(0xFFE2E8F0);

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final authState = ref.watch(authControllerProvider);
    
    String collectorName = 'Cargando...';
    String tenantName = 'Cargando...';
    String appVersion = '1.0.0';

    if (authState is AuthAuthenticated) {
      collectorName = authState.response.collectorFullName;
      tenantName = authState.response.tenantName;
      appVersion = authState.appVersion;
    }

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
                  // Ícono de Verificado / Autenticado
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

                  // Título principal
                  const Text(
                    'Aplicación Autenticada',
                    textAlign: TextAlign.center,
                    style: TextStyle(
                      fontSize: 22,
                      fontWeight: FontWeight.bold,
                      letterSpacing: 0.5,
                      color: _textPrimary,
                    ),
                  ),
                  const SizedBox(height: 8),
                  const Text(
                    'Lending System APK Embebida',
                    style: TextStyle(
                      fontSize: 13,
                      color: _textSecondary,
                      fontWeight: FontWeight.w500,
                    ),
                  ),

                  const SizedBox(height: 24),
                  const Divider(color: _borderColor, height: 1),
                  const SizedBox(height: 24),

                  // Metadatos dinámicos obtenidos del backend
                  _MetadataItem(
                    icon: Icons.person_rounded,
                    label: 'Cobrador:',
                    value: collectorName,
                  ),
                  const SizedBox(height: 16),
                  _MetadataItem(
                    icon: Icons.business_rounded,
                    label: 'Empresa (Tenant):',
                    value: tenantName,
                  ),
                  const SizedBox(height: 16),
                  _MetadataItem(
                    icon: Icons.phonelink_setup_rounded,
                    label: 'Versión del APK:',
                    value: appVersion,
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

class _MetadataItem extends StatelessWidget {
  final IconData icon;
  final String label;
  final String value;

  const _MetadataItem({
    required this.icon,
    required this.label,
    required this.value,
  });

  @override
  Widget build(BuildContext context) {
    return Row(
      crossAxisAlignment: CrossAxisAlignment.start,
      children: [
        Icon(icon, color: HomeScreen._accentColor, size: 24),
        const SizedBox(width: 16),
        Expanded(
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              Text(
                label,
                style: const TextStyle(
                  fontSize: 12,
                  color: HomeScreen._textSecondary,
                  fontWeight: FontWeight.bold,
                ),
              ),
              const SizedBox(height: 4),
              Text(
                value,
                style: const TextStyle(
                  fontSize: 16,
                  color: HomeScreen._textBody,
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
