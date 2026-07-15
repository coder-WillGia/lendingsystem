// features/customers/presentation/screens/nearby_customers_screen.dart
import 'dart:convert';
import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:go_router/go_router.dart';
import 'package:http/http.dart' as http;
import 'package:url_launcher/url_launcher.dart';
import '../../../../core/config/app_config.dart';
import '../../../../core/theme/app_colors.dart';
import '../../../../core/storage/secure_storage_service.dart';
import '../../services/location_permission_service.dart';

class NearbyCustomersScreen extends ConsumerStatefulWidget {
  const NearbyCustomersScreen({super.key});

  @override
  ConsumerState<NearbyCustomersScreen> createState() => _NearbyCustomersScreenState();
}

class _NearbyCustomersScreenState extends ConsumerState<NearbyCustomersScreen> {
  bool _isLoading = false;
  String? _errorMessage;
  List<dynamic> _nearbyCustomers = [];
  double? _myLatitude;
  double? _myLongitude;

  static const Color _bgColor = AppColors.bgColor;
  static const Color _cardColor = AppColors.cardColor;
  static const Color _borderColor = AppColors.borderColor;
  static const Color _accentColor = AppColors.accentColor;
  static const Color _textPrimary = AppColors.textPrimary;
  static const Color _textSecondary = AppColors.textSecondary;

  @override
  void initState() {
    super.initState();
    _fetchLocationAndCustomers();
  }

  Future<void> _fetchLocationAndCustomers() async {
    setState(() {
      _isLoading = true;
      _errorMessage = null;
      _nearbyCustomers = [];
    });

    try {
      final position = await LocationPermissionService.getCurrentLocation();
      if (position == null) {
        setState(() {
          _isLoading = false;
          _errorMessage = 'No se pudo obtener tu ubicación GPS. Activa el GPS de tu celular y concede los permisos.';
        });
        return;
      }

      _myLatitude = position.latitude;
      _myLongitude = position.longitude;

      final secureStorage = ref.read(secureStorageProvider);
      final token = await secureStorage.getAccessToken();

      final url = Uri.parse('${AppConfig.apiUrl}/api/v1/tenant/customers/nearby');

      final response = await http.post(
        url,
        headers: {
          'Content-Type': 'application/json',
          'Authorization': 'Bearer $token',
        },
        body: jsonEncode({
          'latitude': _myLatitude,
          'longitude': _myLongitude,
          'radiusInMeters': 15000,
          'page': 1,
          'pageSize': 100,
        }),
      ).timeout(const Duration(seconds: 10));

      if (response.statusCode == 200) {
        final data = jsonDecode(response.body);
        setState(() {
          _nearbyCustomers = data['items'] ?? [];
        });
      } else {
        setState(() {
          _errorMessage = 'Error al cargar clientes cercanos: ${response.statusCode}';
        });
      }
    } catch (e) {
      setState(() {
        _errorMessage = 'Error de conexión: ${e.toString()}';
      });
    } finally {
      if (mounted) {
        setState(() => _isLoading = false);
      }
    }
  }

  String _formatDistance(double meters) {
    if (meters < 1000) {
      return 'a ${meters.toStringAsFixed(0)} m';
    } else {
      final km = meters / 1000.0;
      return 'a ${km.toStringAsFixed(1)} Km';
    }
  }

  Future<void> _makeCall(String phoneNumber) async {
    final url = Uri.parse('tel:$phoneNumber');
    try {
      await launchUrl(url);
    } catch (_) {
      if (mounted) {
        ScaffoldMessenger.of(context).showSnackBar(
          const SnackBar(content: Text('No se pudo iniciar la llamada. Verifique los permisos.')),
        );
      }
    }
  }

  Future<void> _openGoogleMaps(double lat, double lon) async {
    final url = Uri.parse('https://www.google.com/maps/search/?api=1&query=$lat,$lon');
    try {
      await launchUrl(url, mode: LaunchMode.externalApplication);
    } catch (_) {
      if (mounted) {
        ScaffoldMessenger.of(context).showSnackBar(
          const SnackBar(content: Text('No se pudo abrir Google Maps.')),
        );
      }
    }
  }

  Future<void> _openWaze(double lat, double lon) async {
    final url = Uri.parse('https://waze.com/ul?ll=$lat,$lon&navigate=yes');
    try {
      await launchUrl(url, mode: LaunchMode.externalApplication);
    } catch (_) {
      if (mounted) {
        ScaffoldMessenger.of(context).showSnackBar(
          const SnackBar(content: Text('No se pudo abrir Waze.')),
        );
      }
    }
  }

  Future<Map<String, dynamic>?> _previewReserveCustomer(String customerId) async {
    try {
      final secureStorage = ref.read(secureStorageProvider);
      final token = await secureStorage.getAccessToken();

      debugPrint('--- PREVIEW RESERVE ---');
      debugPrint('URL: ${AppConfig.apiUrl}/api/v1/tenant/customers/$customerId/reserve');
      debugPrint('Body coordinates: lat=$_myLatitude, lon=$_myLongitude');
      final response = await http.post(
        Uri.parse('${AppConfig.apiUrl}/api/v1/tenant/customers/$customerId/reserve'),
        headers: {
          'Content-Type': 'application/json',
          'Authorization': 'Bearer $token',
        },
        body: jsonEncode({
          'latitude': _myLatitude,
          'longitude': _myLongitude,
          'confirm': false,
        }),
      ).timeout(const Duration(seconds: 10));

      debugPrint('Preview Response Status: ${response.statusCode}');
      debugPrint('Preview Response Body: ${response.body}');

      if (response.statusCode == 200) {
        return jsonDecode(response.body) as Map<String, dynamic>;
      } else {
        String errorMsg = 'No se pudo obtener la previsualización de la ruta.';
        try {
          final data = jsonDecode(response.body);
          if (data is Map && data.containsKey('message')) {
            errorMsg = data['message'].toString();
          } else if (data is Map && data.containsKey('Message')) {
            errorMsg = data['Message'].toString();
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
        return null;
      }
    } catch (e) {
      if (mounted) {
        ScaffoldMessenger.of(context).showSnackBar(
          SnackBar(content: Text('Error de conexión: $e')),
        );
      }
      return null;
    }
  }

  Future<bool> _reserveCustomer(String customerId) async {
    setState(() => _isLoading = true);
    try {
      final secureStorage = ref.read(secureStorageProvider);
      final token = await secureStorage.getAccessToken();

      debugPrint('--- CONFIRM RESERVE ---');
      debugPrint('URL: ${AppConfig.apiUrl}/api/v1/tenant/customers/$customerId/reserve');
      debugPrint('Body coordinates: lat=$_myLatitude, lon=$_myLongitude');
      final response = await http.post(
        Uri.parse('${AppConfig.apiUrl}/api/v1/tenant/customers/$customerId/reserve'),
        headers: {
          'Content-Type': 'application/json',
          'Authorization': 'Bearer $token',
        },
        body: jsonEncode({
          'latitude': _myLatitude,
          'longitude': _myLongitude,
          'confirm': true,
        }),
      ).timeout(const Duration(seconds: 10));

      debugPrint('Confirm Response Status: ${response.statusCode}');
      debugPrint('Confirm Response Body: ${response.body}');

      if (response.statusCode == 200) {
        return true;
      } else {
        String errorMsg = 'No se pudo reservar el cliente.';
        try {
          final data = jsonDecode(response.body);
          if (data is Map && data.containsKey('message')) {
            errorMsg = data['message'].toString();
          } else if (data is Map && data.containsKey('Message')) {
            errorMsg = data['Message'].toString();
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
        return false;
      }
    } catch (e) {
      if (mounted) {
        ScaffoldMessenger.of(context).showSnackBar(
          SnackBar(content: Text('Error de conexión: $e')),
        );
      }
      return false;
    } finally {
      if (mounted) {
        setState(() => _isLoading = false);
      }
    }
  }

  Future<void> _releaseCustomer(String customerId) async {
    setState(() => _isLoading = true);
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
              content: Text('Reserva de ruta cancelada. El cliente ahora está visible para otros cobradores.'),
              backgroundColor: Colors.green,
            ),
          );
        }
        _fetchLocationAndCustomers();
      } else {
        String errorMsg = 'No se pudo liberar el cliente.';
        try {
          final data = jsonDecode(response.body);
          if (data is Map && data.containsKey('message')) {
            errorMsg = data['message'].toString();
          } else if (data is Map && data.containsKey('Message')) {
            errorMsg = data['Message'].toString();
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
        setState(() => _isLoading = false);
      }
    }
  }

  void _showNavigationOptions(BuildContext context, String customerId, String fullName, double lat, double lon) {
    showDialog(
      context: context,
      builder: (dialogContext) => AlertDialog(
        backgroundColor: _cardColor,
        shape: RoundedRectangleBorder(
          borderRadius: BorderRadius.circular(20),
          side: const BorderSide(color: _borderColor),
        ),
        title: Column(
          mainAxisSize: MainAxisSize.min,
          children: [
            const Text(
              'Navegar al Cliente',
              style: TextStyle(color: _textPrimary, fontWeight: FontWeight.bold, fontSize: 16),
            ),
            const SizedBox(height: 4),
            Text(
              fullName,
              style: const TextStyle(color: _accentColor, fontWeight: FontWeight.w600, fontSize: 13),
            ),
          ],
        ),
        content: Column(
          mainAxisSize: MainAxisSize.min,
          children: [
            ListTile(
              leading: const Icon(Icons.map_rounded, color: Colors.green),
              title: const Text('Google Maps', style: TextStyle(color: _textPrimary, fontSize: 15)),
              onTap: () async {
                Navigator.of(dialogContext).pop();
                final preview = await _previewReserveCustomer(customerId);
                if (preview != null && mounted) {
                  final confirm = await showDialog<bool>(
                    context: this.context,
                    builder: (confirmDialogContext) => AlertDialog(
                      backgroundColor: _cardColor,
                      shape: RoundedRectangleBorder(
                        borderRadius: BorderRadius.circular(20),
                        side: const BorderSide(color: _borderColor),
                      ),
                      title: const Text(
                        'Confirmar Ruta',
                        style: TextStyle(color: _textPrimary, fontWeight: FontWeight.bold, fontSize: 16),
                      ),
                      content: Text(
                        preview['message'] ?? '¿Deseas iniciar la ruta a este cliente?',
                        style: const TextStyle(color: _textPrimary, fontSize: 14),
                      ),
                      actions: [
                        TextButton(
                          onPressed: () => Navigator.of(confirmDialogContext).pop(false),
                          child: const Text('Cancelar', style: TextStyle(color: _textSecondary)),
                        ),
                        ElevatedButton(
                          onPressed: () => Navigator.of(confirmDialogContext).pop(true),
                          style: ElevatedButton.styleFrom(
                            backgroundColor: _accentColor,
                            foregroundColor: Colors.white,
                            shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(12)),
                          ),
                          child: const Text('Aceptar'),
                        ),
                      ],
                    ),
                  );

                  if (confirm == true && mounted) {
                    final reserved = await _reserveCustomer(customerId);
                    if (reserved && mounted) {
                      _openGoogleMaps(lat, lon);
                      _fetchLocationAndCustomers();
                    }
                  }
                }
              },
            ),
            const Divider(color: _borderColor, height: 1),
            ListTile(
              leading: const Icon(Icons.navigation_rounded, color: Colors.blueAccent),
              title: const Text('Waze', style: TextStyle(color: _textPrimary, fontSize: 15)),
              onTap: () async {
                Navigator.of(dialogContext).pop();
                final preview = await _previewReserveCustomer(customerId);
                if (preview != null && mounted) {
                  final confirm = await showDialog<bool>(
                    context: this.context,
                    builder: (confirmDialogContext) => AlertDialog(
                      backgroundColor: _cardColor,
                      shape: RoundedRectangleBorder(
                        borderRadius: BorderRadius.circular(20),
                        side: const BorderSide(color: _borderColor),
                      ),
                      title: const Text(
                        'Confirmar Ruta',
                        style: TextStyle(color: _textPrimary, fontWeight: FontWeight.bold, fontSize: 16),
                      ),
                      content: Text(
                        preview['message'] ?? '¿Deseas iniciar la ruta a este cliente?',
                        style: const TextStyle(color: _textPrimary, fontSize: 14),
                      ),
                      actions: [
                        TextButton(
                          onPressed: () => Navigator.of(confirmDialogContext).pop(false),
                          child: const Text('Cancelar', style: TextStyle(color: _textSecondary)),
                        ),
                        ElevatedButton(
                          onPressed: () => Navigator.of(confirmDialogContext).pop(true),
                          style: ElevatedButton.styleFrom(
                            backgroundColor: _accentColor,
                            foregroundColor: Colors.white,
                            shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(12)),
                          ),
                          child: const Text('Aceptar'),
                        ),
                      ],
                    ),
                  );

                  if (confirm == true && mounted) {
                    final reserved = await _reserveCustomer(customerId);
                    if (reserved && mounted) {
                      _openWaze(lat, lon);
                      _fetchLocationAndCustomers();
                    }
                  }
                }
              },
            ),
          ],
        ),
        actions: [
          TextButton(
            onPressed: () => Navigator.of(context).pop(),
            child: const Text('Cancelar', style: TextStyle(color: _textSecondary)),
          ),
        ],
      ),
    );
  }

  Future<void> _handleCobrarAction(Map<String, dynamic> customer) async {
    final customerId = customer['customerId'].toString();
    final fullName = customer['fullName'] ?? 'Sin Nombre';

    setState(() => _isLoading = true);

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

      setState(() => _isLoading = false);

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
        setState(() => _isLoading = false);
        ScaffoldMessenger.of(context).showSnackBar(
          SnackBar(content: Text('Error de conexión: $e')),
        );
      }
    }
  }

  Future<void> _requestRemotePermission(String customerId) async {
    setState(() => _isLoading = true);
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
        _fetchLocationAndCustomers();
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
        setState(() => _isLoading = false);
      }
    }
  }

  void _showActiveLoansDialog(BuildContext context, String customerId, String fullName, List<dynamic> loans) {
    showDialog(
      context: context,
      builder: (BuildContext dialogContext) {
        return AlertDialog(
          backgroundColor: _cardColor,
          shape: RoundedRectangleBorder(
            borderRadius: BorderRadius.circular(20),
            side: const BorderSide(color: _borderColor),
          ),
          title: Column(
            mainAxisSize: MainAxisSize.min,
            children: [
              const Text(
                'Seleccionar Crédito',
                style: TextStyle(color: _textPrimary, fontWeight: FontWeight.bold, fontSize: 18),
              ),
              const SizedBox(height: 4),
              Text(
                fullName,
                style: const TextStyle(color: _accentColor, fontWeight: FontWeight.w600, fontSize: 14),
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
                      color: _bgColor.withAlpha(80),
                      border: Border.all(color: _borderColor),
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
                              style: const TextStyle(color: _textPrimary, fontWeight: FontWeight.bold, fontSize: 14),
                            ),
                            const SizedBox(height: 4),
                            Text(
                              'Otorgado: $date',
                              style: const TextStyle(color: _textSecondary, fontSize: 11),
                            ),
                          ],
                        ),
                        Text(
                          'Saldo: S/ ${balance.toStringAsFixed(2)}',
                          style: const TextStyle(color: _accentColor, fontWeight: FontWeight.w600, fontSize: 13),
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
              child: const Text('Cancelar', style: TextStyle(color: _textSecondary)),
            ),
          ],
        );
      },
    );
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      backgroundColor: _bgColor,
      appBar: AppBar(
        backgroundColor: _bgColor,
        elevation: 0,
        leading: IconButton(
          icon: const Icon(Icons.arrow_back_ios_new_rounded, color: _textPrimary),
          onPressed: () => Navigator.of(context).pop(),
        ),
        title: const Text(
          'Clientes Cercanos',
          style: TextStyle(color: _textPrimary, fontWeight: FontWeight.bold, fontSize: 18),
        ),
        centerTitle: true,
        actions: [
          IconButton(
            icon: const Icon(Icons.refresh_rounded, color: _accentColor),
            onPressed: _fetchLocationAndCustomers,
          ),
        ],
      ),
      body: SafeArea(
        child: _isLoading
            ? const Center(child: CircularProgressIndicator(color: _accentColor))
            : _errorMessage != null
                ? Padding(
                    padding: const EdgeInsets.all(24.0),
                    child: Center(
                      child: Column(
                        mainAxisAlignment: MainAxisAlignment.center,
                        children: [
                          const Icon(Icons.gps_off_rounded, color: Colors.redAccent, size: 50),
                          const SizedBox(height: 16),
                          Text(
                            _errorMessage!,
                            textAlign: TextAlign.center,
                            style: const TextStyle(color: _textSecondary, fontSize: 14),
                          ),
                          const SizedBox(height: 24),
                          ElevatedButton(
                            onPressed: _fetchLocationAndCustomers,
                            style: ElevatedButton.styleFrom(backgroundColor: _accentColor),
                            child: const Text('Reintentar', style: TextStyle(color: Colors.white, fontWeight: FontWeight.bold)),
                          )
                        ],
                      ),
                    ),
                  )
                : _nearbyCustomers.isEmpty
                    ? Center(
                        child: Padding(
                          padding: const EdgeInsets.all(32.0),
                          child: Column(
                            mainAxisAlignment: MainAxisAlignment.center,
                            children: [
                              const Icon(Icons.location_searching_rounded, color: _textSecondary, size: 50),
                              const SizedBox(height: 16),
                              const Text(
                                'No se encontraron clientes activos cercanos en un radio de 15 Km.',
                                textAlign: TextAlign.center,
                                style: TextStyle(color: _textSecondary, fontSize: 15),
                              ),
                            ],
                          ),
                        ),
                      )
                    : ListView.separated(
                        padding: const EdgeInsets.symmetric(horizontal: 24.0, vertical: 12.0),
                        itemCount: _nearbyCustomers.length,
                        separatorBuilder: (context, index) => const SizedBox(height: 16),
                        itemBuilder: (context, index) {
                          final customer = _nearbyCustomers[index];
                          final customerId = customer['customerId']?.toString() ?? '';
                          final isReservedByMe = customer['isReservedByMe'] == true;
                          final fullName = customer['fullName'] ?? 'Sin Nombre';
                          final nationalId = customer['nationalId'] ?? '—';
                          final phoneNumber = customer['phoneNumber'] ?? '';
                          final address = customer['address'] ?? 'Sin dirección';
                          final distance = customer['distanceInMeters'] as num? ?? 0.0;
                          final loansCount = customer['activeLoansCount'] as int? ?? 0;
                          final balance = customer['totalOutstandingBalance'] as num? ?? 0.0;
                          final lat = customer['latitude'] as double? ?? 0.0;
                          final lon = customer['longitude'] as double? ?? 0.0;

                          final initials = fullName.isNotEmpty ? fullName.substring(0, 1).toUpperCase() : '?';

                          return Container(
                            decoration: BoxDecoration(
                              color: _cardColor,
                              borderRadius: BorderRadius.circular(20),
                              border: Border.all(color: isReservedByMe ? Colors.redAccent.withAlpha(80) : _borderColor),
                            ),
                            padding: const EdgeInsets.symmetric(horizontal: 14, vertical: 10),
                            child: Column(
                              crossAxisAlignment: CrossAxisAlignment.start,
                              children: [
                                if (isReservedByMe) ...[
                                  Container(
                                    margin: const EdgeInsets.only(bottom: 8),
                                    padding: const EdgeInsets.symmetric(horizontal: 8, vertical: 4),
                                    decoration: BoxDecoration(
                                      color: Colors.redAccent.withAlpha(20),
                                      border: Border.all(color: Colors.redAccent.withAlpha(80)),
                                      borderRadius: BorderRadius.circular(8),
                                    ),
                                    child: const Row(
                                      mainAxisSize: MainAxisSize.min,
                                      children: [
                                        Icon(Icons.directions_car_rounded, color: Colors.redAccent, size: 12),
                                        SizedBox(width: 4),
                                        Text(
                                          'En ruta / Reservado por ti',
                                          style: TextStyle(color: Colors.redAccent, fontSize: 10, fontWeight: FontWeight.bold),
                                        ),
                                      ],
                                    ),
                                  ),
                                ],

                                // Fila 1: Avatar, Nombre y Distancia
                                Row(
                                  children: [
                                    CircleAvatar(
                                      radius: 18,
                                      backgroundColor: isReservedByMe ? Colors.redAccent.withAlpha(30) : _accentColor.withAlpha(30),
                                      foregroundColor: isReservedByMe ? Colors.redAccent : _accentColor,
                                      child: Text(
                                        initials,
                                        style: const TextStyle(fontWeight: FontWeight.bold, fontSize: 13),
                                      ),
                                    ),
                                    const SizedBox(width: 12),
                                    Expanded(
                                      child: Column(
                                        crossAxisAlignment: CrossAxisAlignment.start,
                                        mainAxisSize: MainAxisSize.min,
                                        children: [
                                          Text(
                                            fullName,
                                            style: const TextStyle(
                                              color: _textPrimary,
                                              fontWeight: FontWeight.bold,
                                              fontSize: 16,
                                            ),
                                          ),
                                          const SizedBox(height: 2),
                                          Text(
                                            'DNI: $nationalId',
                                            style: const TextStyle(
                                              color: _textSecondary,
                                              fontSize: 12,
                                            ),
                                          ),
                                        ],
                                      ),
                                    ),
                                    Container(
                                      padding: const EdgeInsets.symmetric(horizontal: 10, vertical: 4),
                                      decoration: BoxDecoration(
                                        color: isReservedByMe ? Colors.redAccent.withAlpha(25) : _accentColor.withAlpha(25),
                                        borderRadius: BorderRadius.circular(12),
                                        border: Border.all(color: isReservedByMe ? Colors.redAccent.withAlpha(80) : _accentColor.withAlpha(80)),
                                      ),
                                      child: Text(
                                        _formatDistance(distance.toDouble()),
                                        style: TextStyle(
                                          color: isReservedByMe ? Colors.redAccent : _accentColor,
                                          fontSize: 11,
                                          fontWeight: FontWeight.bold,
                                        ),
                                      ),
                                    ),
                                  ],
                                ),
                                const SizedBox(height: 8),
                                const Divider(color: _borderColor, height: 1),
                                const SizedBox(height: 8),

                                // Dirección
                                Row(
                                  crossAxisAlignment: CrossAxisAlignment.start,
                                  children: [
                                    const Icon(Icons.location_on_outlined, color: _textSecondary, size: 14),
                                    const SizedBox(width: 6),
                                    Expanded(
                                      child: Text(
                                        address,
                                        style: const TextStyle(color: _textSecondary, fontSize: 13, height: 1.3),
                                      ),
                                    ),
                                  ],
                                ),
                                const SizedBox(height: 10),

                                // Indicadores estadísticos (Créditos y Saldo Pendiente)
                                Row(
                                  children: [
                                    Expanded(
                                      child: Container(
                                        padding: const EdgeInsets.symmetric(horizontal: 8, vertical: 6),
                                        decoration: BoxDecoration(
                                          color: _bgColor.withAlpha(90),
                                          borderRadius: BorderRadius.circular(12),
                                          border: Border.all(color: _borderColor),
                                        ),
                                        child: Column(
                                          crossAxisAlignment: CrossAxisAlignment.start,
                                          children: [
                                            const Text(
                                              'CRÉDITOS ACTIVOS',
                                              style: TextStyle(color: _textSecondary, fontSize: 9, fontWeight: FontWeight.w600),
                                            ),
                                            const SizedBox(height: 2),
                                            Text(
                                              '$loansCount ${loansCount == 1 ? "préstamo" : "préstamos"}',
                                              style: const TextStyle(color: _textPrimary, fontSize: 13, fontWeight: FontWeight.bold),
                                            ),
                                          ],
                                        ),
                                      ),
                                    ),
                                    const SizedBox(width: 12),
                                    Expanded(
                                      child: Container(
                                        padding: const EdgeInsets.symmetric(horizontal: 8, vertical: 6),
                                        decoration: BoxDecoration(
                                          color: _bgColor.withAlpha(90),
                                          borderRadius: BorderRadius.circular(12),
                                          border: Border.all(color: _borderColor),
                                        ),
                                        child: Column(
                                          crossAxisAlignment: CrossAxisAlignment.start,
                                          children: [
                                            const Text(
                                              'SALDO PENDIENTE',
                                              style: TextStyle(color: _textSecondary, fontSize: 9, fontWeight: FontWeight.w600),
                                            ),
                                            const SizedBox(height: 2),
                                            Text(
                                              'S/ ${balance.toStringAsFixed(2)}',
                                              style: const TextStyle(color: _textPrimary, fontSize: 13, fontWeight: FontWeight.bold),
                                            ),
                                          ],
                                        ),
                                      ),
                                    ),
                                  ],
                                ),
                                const SizedBox(height: 10),

                                // Botones de Acción
                                Row(
                                  children: [
                                    // Botón de Llamar
                                    if (phoneNumber.isNotEmpty) ...[
                                      Container(
                                        height: 38,
                                        width: 44,
                                        decoration: BoxDecoration(
                                          color: _bgColor,
                                          borderRadius: BorderRadius.circular(12),
                                          border: Border.all(color: _borderColor),
                                        ),
                                        child: IconButton(
                                          padding: EdgeInsets.zero,
                                          icon: const Icon(Icons.phone_rounded, color: _accentColor, size: 18),
                                          onPressed: () => _makeCall(phoneNumber),
                                        ),
                                      ),
                                      const SizedBox(width: 12),
                                    ],

                                    // Botón de Navegar (Google Maps / Waze) - Siempre visible
                                    Container(
                                      height: 38,
                                      width: 44,
                                      decoration: BoxDecoration(
                                        color: _bgColor,
                                        borderRadius: BorderRadius.circular(12),
                                        border: Border.all(color: _borderColor),
                                      ),
                                      child: IconButton(
                                        padding: EdgeInsets.zero,
                                        icon: const Icon(Icons.navigation_rounded, color: _accentColor, size: 18),
                                        onPressed: () => _showNavigationOptions(context, customerId, fullName, lat, lon),
                                      ),
                                    ),
                                    const SizedBox(width: 12),

                                    // Botón de Cancelar Reserva (Liberar Ruta) - Visible solo si está reservado por mí
                                    if (isReservedByMe) ...[
                                      Container(
                                        height: 38,
                                        width: 44,
                                        decoration: BoxDecoration(
                                          color: Colors.redAccent.withAlpha(20),
                                          borderRadius: BorderRadius.circular(12),
                                          border: Border.all(color: Colors.redAccent.withAlpha(80)),
                                        ),
                                        child: IconButton(
                                          padding: EdgeInsets.zero,
                                          icon: const Icon(Icons.cancel_outlined, color: Colors.redAccent, size: 18),
                                          onPressed: () async {
                                            final confirm = await showDialog<bool>(
                                              context: context,
                                              builder: (confirmCtx) => AlertDialog(
                                                backgroundColor: _cardColor,
                                                shape: RoundedRectangleBorder(
                                                  borderRadius: BorderRadius.circular(20),
                                                  side: const BorderSide(color: _borderColor),
                                                ),
                                                title: const Text(
                                                  'Liberar Ruta',
                                                  style: TextStyle(color: _textPrimary, fontWeight: FontWeight.bold, fontSize: 16),
                                                ),
                                                content: const Text(
                                                  '¿Estás seguro de liberar tu reserva? Otro cobrador la va a poder tomar.',
                                                  style: TextStyle(color: _textPrimary, fontSize: 14),
                                                ),
                                                actions: [
                                                  TextButton(
                                                    onPressed: () => Navigator.of(confirmCtx).pop(false),
                                                    child: const Text('Cancelar', style: TextStyle(color: _textSecondary)),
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
                                              _releaseCustomer(customerId);
                                            }
                                          },
                                        ),
                                      ),
                                      const SizedBox(width: 12),
                                    ],

                                     // Botón principal de Cobrar o Permiso Especial Remoto
                                     Expanded(
                                       child: SizedBox(
                                         height: 38,
                                         child: () {
                                           final canCollect = customer['canCollectPayment'] == true;
                                           final requiresOverride = customer['requiresRemotePaymentOverride'] == true;

                                           if (requiresOverride) {
                                             return ElevatedButton(
                                               onPressed: () async {
                                                 final confirm = await showDialog<bool>(
                                                   context: context,
                                                   builder: (confirmCtx) => AlertDialog(
                                                     backgroundColor: _cardColor,
                                                     shape: RoundedRectangleBorder(
                                                       borderRadius: BorderRadius.circular(20),
                                                       side: const BorderSide(color: _borderColor),
                                                     ),
                                                     title: const Text(
                                                       'Cobro Remoto',
                                                       style: TextStyle(color: _textPrimary, fontWeight: FontWeight.bold, fontSize: 16),
                                                     ),
                                                     content: const Text(
                                                       '¿Deseas solicitar el permiso especial de cobro remoto y prorrogar la ruta 15 minutos más?',
                                                       style: TextStyle(color: _textPrimary, fontSize: 14),
                                                     ),
                                                     actions: [
                                                       TextButton(
                                                         onPressed: () => Navigator.of(confirmCtx).pop(false),
                                                         child: const Text('Cancelar', style: TextStyle(color: _textSecondary)),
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
                                                 shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(12)),
                                                 elevation: 0,
                                               ),
                                               child: const Text(
                                                 'Permiso Remoto',
                                                 style: TextStyle(color: Colors.white, fontWeight: FontWeight.bold, fontSize: 13),
                                               ),
                                             );
                                           }

                                           // Caso de Cobrar estándar (activo si canCollect es true, deshabilitado en caso contrario)
                                           return ElevatedButton(
                                             onPressed: canCollect ? () => _handleCobrarAction(customer) : null,
                                             style: ElevatedButton.styleFrom(
                                               backgroundColor: canCollect ? Colors.green : Colors.grey.withAlpha(80),
                                               disabledBackgroundColor: Colors.grey.withAlpha(40),
                                               shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(12)),
                                               elevation: 0,
                                             ),
                                             child: Text(
                                               'Cobrar',
                                               style: TextStyle(
                                                 color: canCollect ? Colors.white : _textSecondary.withAlpha(120),
                                                 fontWeight: FontWeight.bold,
                                                 fontSize: 14,
                                               ),
                                             ),
                                           );
                                         }(),
                                       ),
                                     ),
                                  ],
                                ),
                              ],
                            ),
                          );
                        },
                      ),
      ),
    );
  }
}
