// main.dart
// Entry point de la aplicación Lending System Mobile.
// Configura ProviderScope (Riverpod) y MaterialApp.router (go_router).

import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import 'core/routing/app_router.dart';
import 'core/theme/app_colors.dart';

void main() {
  runApp(
    // ProviderScope es el nodo raíz de Riverpod.
    // Todos los providers son accesibles desde cualquier widget descendiente.
    const ProviderScope(child: LendingSystemApp()),
  );
}

/// Raíz de la aplicación.
/// Lee el router desde el provider para que sea inyectable en tests.
class LendingSystemApp extends ConsumerWidget {
  const LendingSystemApp({super.key});

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final router = ref.watch(appRouterProvider);

    return MaterialApp.router(
      title: 'Lending System',
      debugShowCheckedModeBanner: false,
      routerConfig: router,
      theme: ThemeData.light().copyWith(
        scaffoldBackgroundColor: AppColors.bgColor,
        colorScheme: const ColorScheme.light(
          primary: AppColors.accentColor,
          surface: AppColors.cardColor,
        ),
      ),
    );
  }
}
