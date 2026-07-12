// features/home/presentation/screens/home_screen.dart
import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:go_router/go_router.dart';
import 'package:lendingsystem_mobile/features/auth/application/auth_controller.dart';
import 'package:lendingsystem_mobile/features/auth/application/auth_state.dart';
import '../../../../core/routing/route_names.dart';
import '../../../../core/theme/app_colors.dart';

class HomeScreen extends ConsumerWidget {
  const HomeScreen({super.key});

  static const Color _bgColor = AppColors.bgColor; 
  static const Color _cardColor = AppColors.cardColor; 
  static const Color _borderColor = AppColors.borderColor; 
  static const Color _accentColor = AppColors.accentColor;
  static const Color _textPrimary = AppColors.textPrimary;
  static const Color _textSecondary = AppColors.textSecondary;

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final authState = ref.watch(authControllerProvider);

    String collectorName = 'Cobrador';
    String tenantName = 'Empresa';

    if (authState is AuthAuthenticated) {
      collectorName = authState.response.collectorFullName;
      tenantName = authState.response.tenantName;
    }

    // Determinar saludo (Buenos días / Buenas tardes / Buenas noches)
    final hour = DateTime.now().hour;
    String greeting = 'Buenos días';
    if (hour >= 12 && hour < 19) {
      greeting = 'Buenas tardes';
    } else if (hour >= 19 || hour < 6) {
      greeting = 'Buenas noches';
    }

    return Scaffold(
      backgroundColor: _bgColor,
      body: SafeArea(
        child: Padding(
          padding: const EdgeInsets.symmetric(horizontal: 24.0, vertical: 20.0),
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              // --- HEADER / ENCABEZADO ---
              Row(
                mainAxisAlignment: MainAxisAlignment.spaceBetween,
                children: [
                  Expanded(
                    child: Column(
                      crossAxisAlignment: CrossAxisAlignment.start,
                      children: [
                        Text(
                          '$greeting,',
                          style: const TextStyle(
                            fontSize: 16,
                            color: _textSecondary,
                            fontWeight: FontWeight.w500,
                          ),
                        ),
                        const SizedBox(height: 4),
                        Text(
                          '$collectorName 👋',
                          style: const TextStyle(
                            fontSize: 26,
                            fontWeight: FontWeight.bold,
                            color: _textPrimary,
                            letterSpacing: -0.5,
                          ),
                        ),
                      ],
                    ),
                  ),
                  // Avatar de perfil decorativo premium
                  Container(
                    width: 48,
                    height: 48,
                    decoration: BoxDecoration(
                      color: _accentColor.withAlpha(30),
                      shape: BoxShape.circle,
                      border: Border.all(
                        color: _accentColor.withAlpha(120),
                        width: 2,
                      ),
                    ),
                    child: const Center(
                      child: Text(
                        '👤',
                        style: TextStyle(fontSize: 22),
                      ),
                    ),
                  ),
                ],
              ),
              const SizedBox(height: 16),
              
              // Badge de Empresa (Tenant)
              Container(
                padding: const EdgeInsets.symmetric(horizontal: 12, vertical: 6),
                decoration: BoxDecoration(
                  color: _cardColor,
                  borderRadius: BorderRadius.circular(12),
                  border: Border.all(color: _borderColor),
                ),
                child: Row(
                  mainAxisSize: MainAxisSize.min,
                  children: [
                    const Icon(
                      Icons.business_rounded,
                      color: _accentColor,
                      size: 16,
                    ),
                    const SizedBox(width: 8),
                    Text(
                      tenantName,
                      style: const TextStyle(
                        fontSize: 13,
                        color: _textSecondary,
                        fontWeight: FontWeight.w600,
                      ),
                    ),
                  ],
                ),
              ),
              const SizedBox(height: 40),

              // --- GRID DE 2X2 DE BOTONES ---
              Expanded(
                child: GridView.count(
                  crossAxisCount: 2,
                  crossAxisSpacing: 16,
                  mainAxisSpacing: 16,
                  childAspectRatio: 1.0,
                  physics: const NeverScrollableScrollPhysics(),
                  children: [
                    _MenuCard(
                      icon: '📍',
                      title: 'Clientes\ncercanos',
                      bgColor: Colors.blue.withAlpha(20),
                      borderColor: Colors.blue.withAlpha(60),
                      onTap: () {
                        _showFeatureSnackbar(context, 'Clientes cercanos');
                      },
                    ),
                    _MenuCard(
                      icon: '👥',
                      title: 'Lista de\nclientes',
                      bgColor: Colors.teal.withAlpha(20),
                      borderColor: Colors.teal.withAlpha(60),
                      onTap: () {
                        _showFeatureSnackbar(context, 'Lista de clientes');
                      },
                    ),
                    _MenuCard(
                      icon: '➕',
                      title: 'Nuevo\ncliente',
                      bgColor: Colors.orange.withAlpha(20),
                      borderColor: Colors.orange.withAlpha(60),
                      onTap: () {
                        context.push(RouteNames.createCustomer);
                      },
                    ),
                    _MenuCard(
                      icon: '💰',
                      title: 'Crear\npréstamo',
                      bgColor: Colors.green.withAlpha(20),
                      borderColor: Colors.green.withAlpha(60),
                      onTap: () {
                        context.push(RouteNames.createLoan);
                      },
                    ),
                  ],
                ),
              ),
            ],
          ),
        ),
      ),
    );
  }

  void _showFeatureSnackbar(BuildContext context, String featureName) {
    ScaffoldMessenger.of(context).clearSnackBars();
    ScaffoldMessenger.of(context).showSnackBar(
      SnackBar(
        content: Text(
          '$featureName estará disponible próximamente.',
          style: const TextStyle(fontWeight: FontWeight.w500, color: _textPrimary),
        ),
        backgroundColor: _cardColor,
        behavior: SnackBarBehavior.floating,
        duration: const Duration(seconds: 2),
      ),
    );
  }
}

class _MenuCard extends StatelessWidget {
  final String icon;
  final String title;
  final Color bgColor;
  final Color borderColor;
  final VoidCallback onTap;

  const _MenuCard({
    required this.icon,
    required this.title,
    required this.bgColor,
    required this.borderColor,
    required this.onTap,
  });

  @override
  Widget build(BuildContext context) {
    return Material(
      color: HomeScreen._cardColor,
      borderRadius: BorderRadius.circular(24),
      clipBehavior: Clip.antiAlias,
      child: InkWell(
        onTap: onTap,
        splashColor: borderColor.withAlpha(30),
        highlightColor: borderColor.withAlpha(15),
        child: Container(
          decoration: BoxDecoration(
            borderRadius: BorderRadius.circular(24),
            border: Border.all(
              color: HomeScreen._borderColor,
              width: 1,
            ),
          ),
          padding: const EdgeInsets.all(20.0),
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.start,
            mainAxisAlignment: MainAxisAlignment.spaceBetween,
            children: [
              // Icon Container
              Container(
                width: 52,
                height: 52,
                decoration: BoxDecoration(
                  color: bgColor,
                  borderRadius: BorderRadius.circular(16),
                  border: Border.all(color: borderColor, width: 1.5),
                ),
                child: Center(
                  child: Text(
                    icon,
                    style: const TextStyle(fontSize: 26),
                  ),
                ),
              ),
              // Title
              Text(
                title,
                style: const TextStyle(
                  color: HomeScreen._textPrimary,
                  fontSize: 16,
                  fontWeight: FontWeight.bold,
                  height: 1.25,
                  letterSpacing: -0.2,
                ),
              ),
            ],
          ),
        ),
      ),
    );
  }
}
