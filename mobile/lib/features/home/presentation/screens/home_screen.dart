// features/home/presentation/screens/home_screen.dart
import 'dart:async';
import 'dart:convert';
import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:go_router/go_router.dart';
import 'package:http/http.dart' as http;
import 'package:url_launcher/url_launcher.dart';
import 'package:lendingsystem_mobile/features/auth/application/auth_controller.dart';
import 'package:lendingsystem_mobile/features/auth/application/auth_state.dart';
import '../../../../core/config/app_config.dart';
import '../../../../core/storage/secure_storage_service.dart';
import '../../../../core/routing/route_names.dart';
import '../../../../core/theme/app_colors.dart';
import '../../../customers/services/location_permission_service.dart';

class HomeScreen extends ConsumerStatefulWidget {
  const HomeScreen({super.key});

  static const Color _bgColor = AppColors.bgColor; 
  static const Color _cardColor = AppColors.cardColor; 
  static const Color _borderColor = AppColors.borderColor; 
  static const Color _accentColor = AppColors.accentColor;
  static const Color _textPrimary = AppColors.textPrimary;
  static const Color _textSecondary = AppColors.textSecondary;

  @override
  ConsumerState<HomeScreen> createState() => _HomeScreenState();
}

class _HomeScreenState extends ConsumerState<HomeScreen> {
  Map<String, dynamic>? _activeRoute;
  bool _loadingRoute = false;
  Timer? _refreshTimer;
  Map<String, dynamic>? _cashBoxData;

  @override
  void initState() {
    super.initState();
    // Carga inicial al entrar al Home
    _fetchActiveRoute();
    _fetchCashBoxBalance();
    // Temporizador de refresco en segundo plano cada 15 segundos para mantener actualizado el tiempo remanente y la caja
    _refreshTimer = Timer.periodic(const Duration(seconds: 15), (_) {
      _fetchActiveRoute(silent: true);
      _fetchCashBoxBalance();
    });
  }

  @override
  void dispose() {
    _refreshTimer?.cancel();
    super.dispose();
  }

  Future<void> _fetchCashBoxBalance() async {
    try {
      final secureStorage = ref.read(secureStorageProvider);
      final token = await secureStorage.getAccessToken();

      final response = await http.get(
        Uri.parse('${AppConfig.apiUrl}/api/v1/tenant/cashbox/current'),
        headers: {
          'Content-Type': 'application/json',
          'Authorization': 'Bearer $token',
        },
      ).timeout(const Duration(seconds: 10));

      if (response.statusCode == 200) {
        final data = jsonDecode(response.body);
        if (data is Map && data['status'] == 'Open') {
          if (mounted) {
            setState(() {
              _cashBoxData = Map<String, dynamic>.from(data);
            });
          }
        } else {
          if (mounted) {
            setState(() {
              _cashBoxData = null;
            });
          }
        }
      }
    } catch (_) {
      // Ignorar errores silenciosamente
    }
  }

  void _showCashBoxDetailsDialog() {
    if (_cashBoxData == null) return;

    final starting = (_cashBoxData!['startingCash'] as num).toDouble();
    final collected = (_cashBoxData!['totalCollected'] as num).toDouble();
    final lent = (_cashBoxData!['totalLent'] as num).toDouble();
    final expenses = (_cashBoxData!['totalExpenses'] as num).toDouble();
    final inflows = (_cashBoxData!['totalInflows'] as num).toDouble();
    final outflows = (_cashBoxData!['totalOutflows'] as num).toDouble();
    final expected = (_cashBoxData!['expectedCash'] as num).toDouble();
    
    String openedAtStr = '';
    if (_cashBoxData!['openedAt'] != null) {
      try {
        final parsedDate = DateTime.parse(_cashBoxData!['openedAt'].toString()).toLocal();
        final day = parsedDate.day.toString().padLeft(2, '0');
        final month = parsedDate.month.toString().padLeft(2, '0');
        final year = parsedDate.year;
        final hour = parsedDate.hour.toString().padLeft(2, '0');
        final minute = parsedDate.minute.toString().padLeft(2, '0');
        openedAtStr = 'Abierta el día $day/$month/$year a las $hour:$minute';
      } catch (_) {}
    }

    showDialog(
      context: context,
      builder: (dialogCtx) => AlertDialog(
        backgroundColor: HomeScreen._cardColor,
        shape: RoundedRectangleBorder(
          borderRadius: BorderRadius.circular(20),
          side: const BorderSide(color: HomeScreen._borderColor),
        ),
        title: const Column(
          children: [
            Icon(Icons.account_balance_wallet_rounded, color: HomeScreen._accentColor, size: 36),
            SizedBox(height: 8),
            Text(
              'Arqueo de Caja Activa',
              style: TextStyle(color: HomeScreen._textPrimary, fontWeight: FontWeight.bold, fontSize: 18),
            ),
          ],
        ),
        content: SingleChildScrollView(
          child: Column(
            mainAxisSize: MainAxisSize.min,
            children: [
              if (openedAtStr.isNotEmpty)
                Padding(
                  padding: const EdgeInsets.only(bottom: 16.0),
                  child: Text(
                    openedAtStr,
                    style: const TextStyle(color: HomeScreen._textSecondary, fontSize: 12),
                    textAlign: TextAlign.center,
                  ),
                ),
              _buildDialogRow('Base Inicial', starting, isPositive: true),
              _buildDialogRow('(+) Cobros en Calle', collected, isPositive: true),
              _buildDialogRow('(+) Entradas Manuales', inflows, isPositive: true),
              _buildDialogRow('(-) Préstamos en Calle', lent, isPositive: false),
              _buildDialogRow('(-) Gastos Autorizados', expenses, isPositive: false),
              _buildDialogRow('(-) Salidas Manuales', outflows, isPositive: false),
              const Divider(color: HomeScreen._borderColor, height: 24, thickness: 1),
              Row(
                mainAxisAlignment: MainAxisAlignment.spaceBetween,
                children: [
                  const Text(
                    'Saldo en Bolsillo',
                    style: TextStyle(color: HomeScreen._textPrimary, fontWeight: FontWeight.bold, fontSize: 14),
                  ),
                  Text(
                    'S/ ${expected.toStringAsFixed(2)}',
                    style: TextStyle(
                      color: expected < 0 ? Colors.redAccent : Colors.greenAccent,
                      fontWeight: FontWeight.bold,
                      fontSize: 15,
                    ),
                  ),
                ],
              ),
            ],
          ),
        ),
        actions: [
          Center(
            child: ElevatedButton(
              onPressed: () => Navigator.of(dialogCtx).pop(),
              style: ElevatedButton.styleFrom(
                backgroundColor: HomeScreen._accentColor,
                foregroundColor: Colors.white,
                shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(12)),
                padding: const EdgeInsets.symmetric(horizontal: 24, vertical: 10),
              ),
              child: const Text('Entendido', style: TextStyle(fontWeight: FontWeight.bold)),
            ),
          ),
        ],
      ),
    );
  }

  Widget _buildDialogRow(String label, double value, {required bool isPositive}) {
    final String sign = value == 0 ? '' : (isPositive ? '+ ' : '- ');
    Color valueColor = HomeScreen._textSecondary;
    if (value != 0) {
      valueColor = isPositive ? Colors.greenAccent.withAlpha(200) : Colors.redAccent.withAlpha(200);
    }

    return Padding(
      padding: const EdgeInsets.symmetric(vertical: 4.0),
      child: Row(
        mainAxisAlignment: MainAxisAlignment.spaceBetween,
        children: [
          Text(label, style: const TextStyle(color: HomeScreen._textSecondary, fontSize: 13)),
          Text(
            '${sign}S/ ${value.toStringAsFixed(2)}',
            style: TextStyle(
              color: valueColor,
              fontSize: 13,
              fontWeight: FontWeight.w500,
            ),
          ),
        ],
      ),
    );
  }

  Future<void> _fetchActiveRoute({bool silent = false}) async {
    if (!silent) {
      setState(() => _loadingRoute = true);
    }
    try {
      double? lat;
      double? lon;
      try {
        final position = await LocationPermissionService.getCurrentLocation();
        if (position != null) {
          lat = position.latitude;
          lon = position.longitude;
        }
      } catch (_) {}

      final secureStorage = ref.read(secureStorageProvider);
      final token = await secureStorage.getAccessToken();

      String urlStr = '${AppConfig.apiUrl}/api/v1/tenant/customers/active-route';
      if (lat != null && lon != null) {
        urlStr += '?latitude=$lat&longitude=$lon';
      }

      final response = await http.get(
        Uri.parse(urlStr),
        headers: {
          'Content-Type': 'application/json',
          'Authorization': 'Bearer $token',
        },
      ).timeout(const Duration(seconds: 10));

      if (response.statusCode == 200) {
        final bodyText = response.body;
        if (bodyText.isEmpty || bodyText == 'null') {
          if (mounted) {
            setState(() {
              _activeRoute = null;
            });
          }
        } else {
          final data = jsonDecode(bodyText);
          if (mounted) {
            setState(() {
              _activeRoute = data as Map<String, dynamic>;
            });
          }
        }
      } else {
        if (mounted) {
          setState(() {
            _activeRoute = null;
          });
        }
      }
    } catch (e) {
      debugPrint('Error al consultar ruta activa: $e');
    } finally {
      if (mounted && !silent) {
        setState(() => _loadingRoute = false);
      }
    }
  }

  /// Abre la marcación telefónica directa del celular
  Future<void> _makePhoneCall(String phoneNumber) async {
    final Uri launchUri = Uri(
      scheme: 'tel',
      path: phoneNumber,
    );
    try {
      if (await canLaunchUrl(launchUri)) {
        await launchUrl(launchUri);
      } else {
        if (mounted) {
          ScaffoldMessenger.of(context).showSnackBar(
            const SnackBar(content: Text('No se pudo iniciar la llamada.')),
          );
        }
      }
    } catch (_) {
      if (mounted) {
        ScaffoldMessenger.of(context).showSnackBar(
          const SnackBar(content: Text('Error al intentar realizar la llamada.')),
        );
      }
    }
  }

  /// Cancela o libera la reserva activa actual en el backend
  Future<void> _releaseActiveRoute(String customerId) async {
    setState(() => _loadingRoute = true);
    try {
      final secureStorage = ref.read(secureStorageProvider);
      final token = await secureStorage.getAccessToken();

      final response = await http.delete(
        Uri.parse('${AppConfig.apiUrl}/api/v1/tenant/customers/$customerId/reserve'),
        headers: {
          'Content-Type': 'application/json',
          'Authorization': 'Bearer $token',
        },
      ).timeout(const Duration(seconds: 10));

      if (response.statusCode == 200) {
        if (mounted) {
          ScaffoldMessenger.of(context).showSnackBar(
            const SnackBar(
              content: Text('Reserva de ruta cancelada. El cliente ahora está libre.'),
              backgroundColor: Colors.green,
            ),
          );
        }
        _fetchActiveRoute();
      } else {
        String errorMsg = 'No se pudo cancelar la ruta.';
        try {
          final data = jsonDecode(response.body);
          if (data is Map && data.containsKey('message')) {
            errorMsg = data['message'].toString();
          }
        } catch (_) {}

        if (mounted) {
          ScaffoldMessenger.of(context).showSnackBar(
            SnackBar(
              content: Text(errorMsg),
              backgroundColor: Colors.redAccent,
            ),
          );
        }
      }
    } catch (e) {
      if (mounted) {
        ScaffoldMessenger.of(context).showSnackBar(
          SnackBar(content: Text('Error de conexión: $e')),
        );
      }
    } finally {
      if (mounted) {
        setState(() => _loadingRoute = false);
      }
    }
  }

  /// Abre las opciones de navegación (Google Maps / Waze) directamente desde la tarjeta del dashboard
  void _openMapNavigation(double lat, double lon) {
    showDialog(
      context: context,
      builder: (dialogContext) => AlertDialog(
        backgroundColor: HomeScreen._cardColor,
        shape: RoundedRectangleBorder(
          borderRadius: BorderRadius.circular(20),
          side: const BorderSide(color: HomeScreen._borderColor),
        ),
        title: const Text(
          'Reabrir Navegación',
          style: TextStyle(color: HomeScreen._textPrimary, fontWeight: FontWeight.bold, fontSize: 16),
          textAlign: TextAlign.center,
        ),
        content: Column(
          mainAxisSize: MainAxisSize.min,
          children: [
            ListTile(
              leading: const Icon(Icons.map_rounded, color: Colors.green),
              title: const Text('Google Maps', style: TextStyle(color: HomeScreen._textPrimary, fontSize: 15)),
              onTap: () async {
                Navigator.of(dialogContext).pop();
                final url = 'https://www.google.com/maps/search/?api=1&query=$lat,$lon';
                final uri = Uri.parse(url);
                if (await canLaunchUrl(uri)) {
                  await launchUrl(uri, mode: LaunchMode.externalApplication);
                }
              },
            ),
            const Divider(color: HomeScreen._borderColor, height: 1),
            ListTile(
              leading: const Icon(Icons.navigation_rounded, color: Colors.blueAccent),
              title: const Text('Waze', style: TextStyle(color: HomeScreen._textPrimary, fontSize: 15)),
              onTap: () async {
                Navigator.of(dialogContext).pop();
                final url = 'waze://?ll=$lat,$lon&navigate=yes';
                final uri = Uri.parse(url);
                try {
                  if (await canLaunchUrl(uri)) {
                    await launchUrl(uri, mode: LaunchMode.externalApplication);
                  } else {
                    final webUrl = 'https://waze.com/ul?ll=$lat,$lon&navigate=yes';
                    await launchUrl(Uri.parse(webUrl), mode: LaunchMode.externalApplication);
                  }
                } catch (_) {
                  final webUrl = 'https://waze.com/ul?ll=$lat,$lon&navigate=yes';
                  await launchUrl(Uri.parse(webUrl), mode: LaunchMode.externalApplication);
                }
              },
            ),
          ],
        ),
        actions: [
          TextButton(
            onPressed: () => Navigator.of(dialogContext).pop(),
            child: const Text('Cerrar', style: TextStyle(color: HomeScreen._textSecondary)),
          ),
        ],
      ),
    );
  }

  Future<void> _handleCobrarAction(String customerId, String fullName) async {
    setState(() => _loadingRoute = true);
    try {
      final secureStorage = ref.read(secureStorageProvider);
      final token = await secureStorage.getAccessToken();

      final response = await http.get(
        Uri.parse('${AppConfig.apiUrl}/api/v1/tenant/customers/$customerId/active-loans?page=1&pageSize=50'),
        headers: {
          'Content-Type': 'application/json',
          'Authorization': 'Bearer $token',
        },
      ).timeout(const Duration(seconds: 10));

      setState(() => _loadingRoute = false);

      if (response.statusCode == 200) {
        final data = jsonDecode(response.body);
        final List<dynamic> activeLoans = data['items'] ?? [];

        if (activeLoans.length <= 1) {
          if (!mounted) return;
          context.push(
            '/loan-detail',
            extra: {
              'customerId': customerId,
              'fullName': fullName,
              'initialLoanId': activeLoans.isNotEmpty ? (activeLoans.first['id'] ?? activeLoans.first['loanId'])?.toString() : null,
            },
          );
        } else {
          if (!mounted) return;
          _showActiveLoansDialog(context, customerId, fullName, activeLoans);
        }
      } else {
        if (!mounted) return;
        ScaffoldMessenger.of(context).showSnackBar(
          SnackBar(content: Text('Error al cargar préstamos: ${response.statusCode}')),
        );
      }
    } catch (e) {
      if (mounted) {
        setState(() => _loadingRoute = false);
        ScaffoldMessenger.of(context).showSnackBar(
          SnackBar(content: Text('Error de conexión: $e')),
        );
      }
    }
  }

  void _showActiveLoansDialog(BuildContext context, String customerId, String fullName, List<dynamic> loans) {
    showDialog(
      context: context,
      builder: (BuildContext dialogContext) {
        return AlertDialog(
          backgroundColor: HomeScreen._cardColor,
          shape: RoundedRectangleBorder(
            borderRadius: BorderRadius.circular(20),
            side: const BorderSide(color: HomeScreen._borderColor),
          ),
          title: Column(
            mainAxisSize: MainAxisSize.min,
            children: [
              const Text(
                'Seleccionar Crédito',
                style: TextStyle(color: HomeScreen._textPrimary, fontWeight: FontWeight.bold, fontSize: 18),
              ),
              const SizedBox(height: 4),
              Text(
                fullName,
                style: const TextStyle(color: HomeScreen._accentColor, fontWeight: FontWeight.w600, fontSize: 14),
              ),
            ],
          ),
          content: SizedBox(
            width: double.maxFinite,
            child: ListView.separated(
              shrinkWrap: true,
              itemCount: loans.length,
              separatorBuilder: (context, index) => const SizedBox(height: 8),
              itemBuilder: (context, index) {
                final loan = loans[index];
                final loanId = (loan['id'] ?? loan['loanId'])?.toString() ?? '';
                final amount = loan['principalAmount'] ?? 0.0;
                final balance = loan['outstandingBalance'] ?? 0.0;
                final date = loan['startDate'] != null
                    ? DateTime.parse(loan['startDate'].toString()).toLocal().toString().substring(0, 10)
                    : '—';

                return InkWell(
                  onTap: () {
                    Navigator.of(dialogContext).pop();
                    context.push(
                      '/loan-detail',
                      extra: {
                        'customerId': customerId,
                        'fullName': fullName,
                        'initialLoanId': loanId,
                      },
                    );
                  },
                  child: Container(
                    padding: const EdgeInsets.all(12),
                    decoration: BoxDecoration(
                      color: HomeScreen._bgColor.withAlpha(80),
                      border: Border.all(color: HomeScreen._borderColor),
                      borderRadius: BorderRadius.circular(12),
                    ),
                    child: Row(
                      mainAxisAlignment: MainAxisAlignment.spaceBetween,
                      children: [
                        Column(
                          crossAxisAlignment: CrossAxisAlignment.start,
                          children: [
                            Text(
                              'S/ ${amount.toStringAsFixed(2)}',
                              style: const TextStyle(color: HomeScreen._textPrimary, fontWeight: FontWeight.bold, fontSize: 14),
                            ),
                            const SizedBox(height: 4),
                            Text(
                              'Otorgado: $date',
                              style: const TextStyle(color: HomeScreen._textSecondary, fontSize: 11),
                            ),
                          ],
                        ),
                        Text(
                          'Saldo: S/ ${balance.toStringAsFixed(2)}',
                          style: const TextStyle(color: HomeScreen._accentColor, fontWeight: FontWeight.w600, fontSize: 13),
                        ),
                      ],
                    ),
                  ),
                );
              },
            ),
          ),
          actions: [
            TextButton(
              onPressed: () => Navigator.of(dialogContext).pop(),
              child: const Text('Cancelar', style: TextStyle(color: HomeScreen._textSecondary)),
            ),
          ],
        );
      },
    );
  }

  Future<void> _requestRemotePermission(String customerId) async {
    setState(() => _loadingRoute = true);
    try {
      final secureStorage = ref.read(secureStorageProvider);
      final token = await secureStorage.getAccessToken();

      final response = await http.post(
        Uri.parse('${AppConfig.apiUrl}/api/v1/tenant/customers/$customerId/allow-remote'),
        headers: {
          'Content-Type': 'application/json',
          'Authorization': 'Bearer $token',
        },
      ).timeout(const Duration(seconds: 10));

      if (response.statusCode == 200) {
        if (mounted) {
          ScaffoldMessenger.of(context).showSnackBar(
            const SnackBar(
              content: Text('Permiso de cobro remoto activado y ruta extendida.'),
              backgroundColor: Colors.green,
            ),
          );
        }
        _fetchActiveRoute();
      } else {
        String errorMsg = 'No se pudo obtener el permiso remoto.';
        try {
          final data = jsonDecode(response.body);
          if (data is Map && data.containsKey('message')) {
            errorMsg = data['message'].toString();
          }
        } catch (_) {}

        if (mounted) {
          ScaffoldMessenger.of(context).showSnackBar(
            SnackBar(
              content: Text(errorMsg),
              backgroundColor: Colors.redAccent,
            ),
          );
        }
      }
    } catch (e) {
      if (mounted) {
        ScaffoldMessenger.of(context).showSnackBar(
          SnackBar(content: Text('Error de conexión: $e')),
        );
      }
    } finally {
      if (mounted) {
        setState(() => _loadingRoute = false);
      }
    }
  }

  @override
  Widget build(BuildContext context) {
    final authState = ref.watch(authControllerProvider);

    String collectorName = 'Cobrador';
    String tenantName = 'Empresa';
    final double? cashBoxBalance = _cashBoxData != null
        ? (_cashBoxData!['expectedCash'] as num).toDouble()
        : null;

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
      backgroundColor: HomeScreen._bgColor,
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
                            color: HomeScreen._textSecondary,
                            fontWeight: FontWeight.w500,
                          ),
                        ),
                        const SizedBox(height: 4),
                        Text(
                          '$collectorName 👋',
                          style: const TextStyle(
                            fontSize: 26,
                            fontWeight: FontWeight.bold,
                            color: HomeScreen._textPrimary,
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
                      color: HomeScreen._accentColor.withAlpha(30),
                      shape: BoxShape.circle,
                      border: Border.all(
                        color: HomeScreen._accentColor.withAlpha(120),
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
              
              // Fila que contiene el Badge de Empresa y el Badge de Caja
              Row(
                mainAxisAlignment: MainAxisAlignment.spaceBetween,
                children: [
                  // Badge de Empresa (Tenant)
                  Container(
                    padding: const EdgeInsets.symmetric(horizontal: 12, vertical: 6),
                    decoration: BoxDecoration(
                      color: HomeScreen._cardColor,
                      borderRadius: BorderRadius.circular(12),
                      border: Border.all(color: HomeScreen._borderColor),
                    ),
                    child: Row(
                      mainAxisSize: MainAxisSize.min,
                      children: [
                        const Icon(
                          Icons.business_rounded,
                          color: HomeScreen._accentColor,
                          size: 16,
                        ),
                        const SizedBox(width: 8),
                        Text(
                          tenantName,
                          style: const TextStyle(
                            fontSize: 13,
                            color: HomeScreen._textSecondary,
                            fontWeight: FontWeight.w600,
                          ),
                        ),
                      ],
                    ),
                  ),

                  // Badge de Caja (Monto) - Solo visible si hay una caja abierta
                  if (cashBoxBalance != null)
                    Material(
                      color: Colors.transparent,
                      child: InkWell(
                        onTap: _showCashBoxDetailsDialog,
                        borderRadius: BorderRadius.circular(12),
                        child: Container(
                          padding: const EdgeInsets.symmetric(horizontal: 12, vertical: 6),
                          decoration: BoxDecoration(
                            color: HomeScreen._cardColor,
                            borderRadius: BorderRadius.circular(12),
                            border: Border.all(
                              color: cashBoxBalance < 0 
                                  ? Colors.redAccent.withAlpha(100) 
                                  : HomeScreen._borderColor
                            ),
                          ),
                          child: Row(
                            mainAxisSize: MainAxisSize.min,
                            children: [
                              Icon(
                                Icons.account_balance_wallet_rounded,
                                color: cashBoxBalance < 0 ? Colors.redAccent : HomeScreen._accentColor,
                                size: 16,
                              ),
                              const SizedBox(width: 8),
                              Text(
                                'Caja: S/ ${cashBoxBalance.toStringAsFixed(2)}',
                                style: TextStyle(
                                  fontSize: 13,
                                  color: cashBoxBalance < 0 ? Colors.redAccent : HomeScreen._textSecondary,
                                  fontWeight: FontWeight.w600,
                                ),
                              ),
                            ],
                          ),
                        ),
                      ),
                    ),
                ],
              ),
              const SizedBox(height: 24),

              // --- SECCIÓN DE RUTA ACTIVA (CARD DINÁMICO) ---
              if (_activeRoute != null) ...[
                Container(
                  width: double.infinity,
                  padding: const EdgeInsets.all(18.0),
                  decoration: BoxDecoration(
                    color: Colors.orange.withAlpha(15),
                    borderRadius: BorderRadius.circular(20),
                    border: Border.all(color: Colors.orange.withAlpha(70), width: 1.5),
                  ),
                  child: Column(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [
                      Row(
                        mainAxisAlignment: MainAxisAlignment.spaceBetween,
                        children: [
                          Row(
                            children: [
                              const Icon(Icons.directions_car_rounded, color: Colors.orange, size: 18),
                              const SizedBox(width: 6),
                              Text(
                                'SERVICIO EN RUTA',
                                style: TextStyle(
                                  fontSize: 11,
                                  fontWeight: FontWeight.bold,
                                  color: Colors.orange.shade700,
                                  letterSpacing: 0.5,
                                ),
                              ),
                            ],
                          ),
                          Container(
                            padding: const EdgeInsets.symmetric(horizontal: 8, vertical: 3),
                            decoration: BoxDecoration(
                              color: Colors.orange.withAlpha(40),
                              borderRadius: BorderRadius.circular(8),
                            ),
                            child: Text(
                              '⏳ ${_activeRoute!['remainingMinutes']} min',
                              style: TextStyle(
                                fontSize: 10,
                                fontWeight: FontWeight.bold,
                                color: Colors.orange.shade700,
                              ),
                            ),
                          ),
                        ],
                      ),
                      const SizedBox(height: 12),
                      Row(
                        mainAxisAlignment: MainAxisAlignment.spaceBetween,
                        children: [
                          Expanded(
                            child: Text(
                              _activeRoute!['fullName'] ?? 'Cliente',
                              maxLines: 1,
                              overflow: TextOverflow.ellipsis,
                              style: const TextStyle(
                                fontSize: 18,
                                fontWeight: FontWeight.bold,
                                color: HomeScreen._textPrimary,
                              ),
                            ),
                          ),
                          const SizedBox(width: 8),
                          // Botón compacto superior de Cobrar o Permiso Remoto
                          (() {
                            final canCollect = _activeRoute!['canCollectPayment'] == true;
                            final requiresOverride = _activeRoute!['requiresRemotePaymentOverride'] == true;
                            final customerId = _activeRoute!['customerId'].toString();
                            final fullName = _activeRoute!['fullName'] ?? 'Cliente';

                            if (requiresOverride) {
                              return SizedBox(
                                height: 32,
                                child: ElevatedButton.icon(
                                  onPressed: () async {
                                    final confirm = await showDialog<bool>(
                                      context: context,
                                      builder: (confirmCtx) => AlertDialog(
                                        backgroundColor: HomeScreen._cardColor,
                                        shape: RoundedRectangleBorder(
                                          borderRadius: BorderRadius.circular(20),
                                          side: const BorderSide(color: HomeScreen._borderColor),
                                        ),
                                        title: const Text(
                                          'Cobro Remoto',
                                          style: TextStyle(color: HomeScreen._textPrimary, fontWeight: FontWeight.bold, fontSize: 16),
                                        ),
                                        content: const Text(
                                          '¿Deseas solicitar el permiso especial de cobro remoto y prorrogar la ruta 15 minutos más?',
                                          style: TextStyle(color: HomeScreen._textPrimary, fontSize: 14),
                                        ),
                                        actions: [
                                          TextButton(
                                            onPressed: () => Navigator.of(confirmCtx).pop(false),
                                            child: const Text('Cancelar', style: TextStyle(color: HomeScreen._textSecondary)),
                                          ),
                                          ElevatedButton(
                                            onPressed: () => Navigator.of(confirmCtx).pop(true),
                                            style: ElevatedButton.styleFrom(
                                              backgroundColor: Colors.orange,
                                              foregroundColor: Colors.white,
                                              shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(12)),
                                            ),
                                            child: const Text('Permitir'),
                                          ),
                                        ],
                                      ),
                                    );

                                    if (confirm == true && mounted) {
                                      _requestRemotePermission(customerId);
                                    }
                                  },
                                  style: ElevatedButton.styleFrom(
                                    backgroundColor: Colors.orange,
                                    foregroundColor: Colors.white,
                                    elevation: 0,
                                    padding: const EdgeInsets.symmetric(horizontal: 10, vertical: 4),
                                    shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(10)),
                                  ),
                                  icon: const Icon(Icons.vpn_key_rounded, size: 12),
                                  label: const Text('Permiso', style: TextStyle(fontSize: 11, fontWeight: FontWeight.bold)),
                                ),
                              );
                            }

                            return SizedBox(
                              height: 32,
                              child: ElevatedButton.icon(
                                onPressed: canCollect ? () => _handleCobrarAction(customerId, fullName) : null,
                                style: ElevatedButton.styleFrom(
                                  backgroundColor: canCollect ? Colors.green : Colors.grey.withAlpha(80),
                                  disabledBackgroundColor: Colors.grey.withAlpha(40),
                                  foregroundColor: Colors.white,
                                  elevation: 0,
                                  padding: const EdgeInsets.symmetric(horizontal: 10, vertical: 4),
                                  shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(10)),
                                ),
                                icon: Icon(
                                  Icons.payment_rounded,
                                  size: 12,
                                  color: canCollect ? Colors.white : HomeScreen._textSecondary.withAlpha(120),
                                ),
                                label: Text(
                                  'Cobrar',
                                  style: TextStyle(
                                    fontSize: 11,
                                    fontWeight: FontWeight.bold,
                                    color: canCollect ? Colors.white : HomeScreen._textSecondary.withAlpha(120),
                                  ),
                                ),
                              ),
                            );
                          }()),
                        ],
                      ),
                      const SizedBox(height: 4),
                      Text(
                        _activeRoute!['address'] ?? 'Sin dirección',
                        maxLines: 2,
                        overflow: TextOverflow.ellipsis,
                        style: const TextStyle(
                          fontSize: 12,
                          color: HomeScreen._textSecondary,
                        ),
                      ),
                      if (_activeRoute!['totalOutstandingBalance'] != null && _activeRoute!['totalOutstandingBalance'] > 0) ...[
                        const SizedBox(height: 8),
                        Text(
                          'Adeuda: S/ ${_activeRoute!['totalOutstandingBalance'].toStringAsFixed(2)} (${_activeRoute!['activeLoansCount']} préstamos)',
                          style: const TextStyle(
                            fontSize: 12,
                            fontWeight: FontWeight.bold,
                            color: Colors.redAccent,
                          ),
                        ),
                      ],
                      const Divider(color: HomeScreen._borderColor, height: 24),
                      Row(
                        children: [
                          // Botón de Cancelar/Liberar
                          Expanded(
                            child: OutlinedButton.icon(
                              onPressed: () async {
                                final confirm = await showDialog<bool>(
                                  context: context,
                                  builder: (confirmCtx) => AlertDialog(
                                    backgroundColor: HomeScreen._cardColor,
                                    shape: RoundedRectangleBorder(
                                      borderRadius: BorderRadius.circular(20),
                                      side: const BorderSide(color: HomeScreen._borderColor),
                                    ),
                                    title: const Text(
                                      'Liberar Ruta',
                                      style: TextStyle(color: HomeScreen._textPrimary, fontWeight: FontWeight.bold, fontSize: 16),
                                    ),
                                    content: const Text(
                                      '¿Estás seguro de liberar tu reserva? Otro cobrador la va a poder tomar.',
                                      style: TextStyle(color: HomeScreen._textPrimary, fontSize: 14),
                                    ),
                                    actions: [
                                      TextButton(
                                        onPressed: () => Navigator.of(confirmCtx).pop(false),
                                        child: const Text('Cancelar', style: TextStyle(color: HomeScreen._textSecondary)),
                                      ),
                                      ElevatedButton(
                                        onPressed: () => Navigator.of(confirmCtx).pop(true),
                                        style: ElevatedButton.styleFrom(
                                          backgroundColor: Colors.redAccent,
                                          foregroundColor: Colors.white,
                                          shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(12)),
                                        ),
                                        child: const Text('Liberar'),
                                      ),
                                    ],
                                  ),
                                );

                                if (confirm == true && mounted) {
                                  _releaseActiveRoute(_activeRoute!['customerId'].toString());
                                }
                              },
                              style: OutlinedButton.styleFrom(
                                foregroundColor: Colors.redAccent,
                                side: const BorderSide(color: Colors.redAccent, width: 1),
                                shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(12)),
                                padding: const EdgeInsets.symmetric(vertical: 10),
                              ),
                              icon: const Icon(Icons.cancel_outlined, size: 14),
                              label: const Text('Liberar', style: TextStyle(fontSize: 11, fontWeight: FontWeight.bold)),
                            ),
                          ),
                          const SizedBox(width: 8),
                          // Botón de Llamar
                          if (_activeRoute!['phoneNumber'] != null && _activeRoute!['phoneNumber'].toString().isNotEmpty) ...[
                            Expanded(
                              child: ElevatedButton.icon(
                                onPressed: () => _makePhoneCall(_activeRoute!['phoneNumber'].toString()),
                                style: ElevatedButton.styleFrom(
                                  backgroundColor: Colors.green,
                                  foregroundColor: Colors.white,
                                  elevation: 0,
                                  shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(12)),
                                  padding: const EdgeInsets.symmetric(vertical: 10),
                                ),
                                icon: const Icon(Icons.phone_rounded, size: 14),
                                label: const Text('Llamar', style: TextStyle(fontSize: 11, fontWeight: FontWeight.bold)),
                              ),
                            ),
                            const SizedBox(width: 8),
                          ],
                          // Botón de Navegar
                          Expanded(
                            child: ElevatedButton.icon(
                              onPressed: () => _openMapNavigation(
                                _activeRoute!['latitude'] as double,
                                _activeRoute!['longitude'] as double,
                              ),
                              style: ElevatedButton.styleFrom(
                                backgroundColor: HomeScreen._accentColor,
                                foregroundColor: Colors.white,
                                elevation: 0,
                                shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(12)),
                                padding: const EdgeInsets.symmetric(vertical: 10),
                              ),
                              icon: const Icon(Icons.navigation_rounded, size: 14),
                              label: const Text('Navegar', style: TextStyle(fontSize: 11, fontWeight: FontWeight.bold)),
                            ),
                          ),
                        ],
                      ),
                    ],
                  ),
                ),
                const SizedBox(height: 24),
              ] else if (_loadingRoute) ...[
                const Center(
                  child: Padding(
                    padding: EdgeInsets.symmetric(vertical: 20.0),
                    child: SizedBox(
                      width: 24,
                      height: 24,
                      child: CircularProgressIndicator(color: HomeScreen._accentColor, strokeWidth: 2),
                    ),
                  ),
                ),
                const SizedBox(height: 24),
              ],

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
                      onTap: () async {
                        // Al volver de la pantalla de cercanos, refrescar ruta activa por si reservó
                        await context.push(RouteNames.nearbyCustomers);
                        _fetchActiveRoute();
                      },
                    ),
                    _MenuCard(
                      icon: '👥',
                      title: 'Lista de\nclientes',
                      bgColor: Colors.teal.withAlpha(20),
                      borderColor: Colors.teal.withAlpha(60),
                      onTap: () {
                        context.push(RouteNames.customerList);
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
