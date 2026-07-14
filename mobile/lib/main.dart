// main.dart
// Entry point de la aplicación Lending System Mobile.
// Configura ProviderScope (Riverpod) y MaterialApp.router (go_router).

import 'package:flutter/material.dart';
import 'package:flutter/services.dart';
import 'package:flutter_localizations/flutter_localizations.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import 'core/routing/app_router.dart';
import 'core/theme/app_colors.dart';

void main() {
  WidgetsFlutterBinding.ensureInitialized();

  SystemChrome.setSystemUIOverlayStyle(const SystemUiOverlayStyle(
    statusBarColor: Colors.transparent,
    statusBarIconBrightness: Brightness.dark,
    statusBarBrightness: Brightness.light,
    systemNavigationBarColor: AppColors.bgColor,
    systemNavigationBarIconBrightness: Brightness.dark,
    systemNavigationBarDividerColor: Colors.transparent,
  ));

  runApp(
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
      localizationsDelegates: const [
        GlobalMaterialLocalizations.delegate,
        GlobalWidgetsLocalizations.delegate,
        GlobalCupertinoLocalizations.delegate,
      ],
      supportedLocales: const [
        Locale('es', 'PE'),
        Locale('es', ''),
      ],
      locale: const Locale('es', 'PE'),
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
