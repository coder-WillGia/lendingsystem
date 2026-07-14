// core/routing/app_router.dart
// GoRouter centralizado de la aplicación.
// Todas las rutas viven aquí. Ningún widget crea rutas directamente.

import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:go_router/go_router.dart';
import 'route_names.dart';
import '../../features/dialer/presentation/screens/dialer_screen.dart';
import '../../features/launcher/presentation/screens/launcher_screen.dart';
import '../../features/home/presentation/screens/home_screen.dart';
import '../../features/auth/presentation/screens/block_screen.dart';
import '../../features/customers/presentation/screens/create_customer_screen.dart';
import '../../features/loans/presentation/screens/create_loan_screen.dart';
import '../../features/customers/presentation/screens/location_picker_screen.dart';
import '../../features/customers/presentation/screens/customer_list_screen.dart';
import '../../features/loans/presentation/screens/loan_detail_screen.dart';
import '../../features/customers/presentation/screens/nearby_customers_screen.dart';

/// Provider del router principal.
/// Expuesto como Provider para que pueda ser sobreescrito en tests.
final appRouterProvider = Provider<GoRouter>((ref) {
  return GoRouter(
    initialLocation: RouteNames.dialer,
    debugLogDiagnostics: false,
    routes: [
      GoRoute(
        path: RouteNames.dialer,
        name: 'dialer',
        builder: (context, state) => const DialerScreen(),
      ),
      GoRoute(
        path: RouteNames.launcher,
        name: 'launcher',
        builder: (context, state) => const LauncherScreen(),
      ),
      GoRoute(
        path: RouteNames.home,
        name: 'home',
        builder: (context, state) => const HomeScreen(),
      ),
      GoRoute(
        path: RouteNames.blocked,
        name: 'blocked',
        builder: (context, state) => const BlockScreen(),
      ),
      GoRoute(
        path: RouteNames.createCustomer,
        name: 'createCustomer',
        builder: (context, state) => const CreateCustomerScreen(),
      ),
      GoRoute(
        path: RouteNames.customerList,
        name: 'customerList',
        builder: (context, state) => const CustomerListScreen(),
      ),
      GoRoute(
        path: RouteNames.loanDetail,
        name: 'loanDetail',
        builder: (context, state) {
          final extra = state.extra as Map<String, dynamic>;
          return LoanDetailScreen(
            customerId: extra['customerId'] as String,
            fullName: extra['fullName'] as String,
            initialLoanId: extra['initialLoanId'] as String?,
          );
        },
      ),
      GoRoute(
        path: RouteNames.createLoan,
        name: 'createLoan',
        builder: (context, state) {
          final extra = state.extra as Map<String, dynamic>?;
          return CreateLoanScreen(
            customerId: extra?['customerId']?.toString(),
            customerName: extra?['customerName']?.toString(),
          );
        },
      ),
      GoRoute(
        path: RouteNames.locationPicker,
        name: 'locationPicker',
        builder: (context, state) {
          final extra = state.extra as Map<String, dynamic>?;
          return LocationPickerScreen(
            initialLatitude: extra?['latitude'] as double?,
            initialLongitude: extra?['longitude'] as double?,
            initialAddress: extra?['address'] as String?,
          );
        },
      ),
      GoRoute(
        path: RouteNames.nearbyCustomers,
        name: 'nearbyCustomers',
        builder: (context, state) => const NearbyCustomersScreen(),
      ),
    ],
  );
});
