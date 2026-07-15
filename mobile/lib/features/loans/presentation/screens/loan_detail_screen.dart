// features/loans/presentation/screens/loan_detail_screen.dart
import 'dart:convert';
import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:go_router/go_router.dart';
import 'package:http/http.dart' as http;
import 'package:url_launcher/url_launcher.dart';
import '../../../../core/config/app_config.dart';
import '../../../../core/theme/app_colors.dart';
import '../../../../core/storage/secure_storage_service.dart';
import '../../../customers/services/location_permission_service.dart';

class LoanDetailScreen extends ConsumerStatefulWidget {
  final String customerId;
  final String fullName;
  final String? initialLoanId;

  const LoanDetailScreen({
    super.key,
    required this.customerId,
    required this.fullName,
    this.initialLoanId,
  });

  @override
  ConsumerState<LoanDetailScreen> createState() => _LoanDetailScreenState();
}

class _LoanDetailScreenState extends ConsumerState<LoanDetailScreen> {
  bool _isLoadingLoans = false;
  bool _isLoadingSchedule = false;
  bool _isLoadingCustomerDetail = false;
  bool _isLoadingActiveRoute = false;
  String? _errorMessage;

  List<dynamic> _customerLoans = [];
  Map<String, dynamic>? _selectedLoan;
  Map<String, dynamic>? _loanSchedule;
  List<dynamic> _installments = [];
  bool _isDropdownOpen = false;

  Map<String, dynamic>? _customerDetail;
  Map<String, dynamic>? _activeRoute;
  late ScrollController _gridScrollController;

  static const Color _bgColor = AppColors.bgColor;
  static const Color _cardColor = AppColors.cardColor;
  static const Color _borderColor = AppColors.borderColor;
  static const Color _accentColor = AppColors.accentColor;
  static const Color _textPrimary = AppColors.textPrimary;
  static const Color _textSecondary = AppColors.textSecondary;

  @override
  void initState() {
    super.initState();
    _gridScrollController = ScrollController();
    _loadInitialData();
  }

  @override
  void dispose() {
    _gridScrollController.dispose();
    super.dispose();
  }

  Future<void> _loadInitialData() async {
    await Future.wait([
      _fetchCustomerDetail(),
      _fetchActiveRoute(silent: false),
      _loadLoans(),
    ]);
  }

  Future<void> _fetchCustomerDetail() async {
    setState(() => _isLoadingCustomerDetail = true);
    try {
      final secureStorage = ref.read(secureStorageProvider);
      final token = await secureStorage.getAccessToken();

      final response = await http.get(
        Uri.parse('${AppConfig.apiUrl}/api/v1/tenant/customers/${widget.customerId}'),
        headers: {
          'Content-Type': 'application/json',
          'Authorization': 'Bearer $token',
        },
      ).timeout(const Duration(seconds: 10));

      if (response.statusCode == 200) {
        final data = jsonDecode(response.body);
        setState(() {
          _customerDetail = data as Map<String, dynamic>;
        });
      }
    } catch (e) {
      debugPrint('Error loading customer details: $e');
    } finally {
      if (mounted) {
        setState(() => _isLoadingCustomerDetail = false);
      }
    }
  }

  Future<void> _fetchActiveRoute({bool silent = true}) async {
    if (!silent) {
      setState(() => _isLoadingActiveRoute = true);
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
          setState(() {
            _activeRoute = null;
          });
        } else {
          final data = jsonDecode(bodyText);
          setState(() {
            _activeRoute = data as Map<String, dynamic>;
          });
        }
      } else {
        setState(() {
          _activeRoute = null;
        });
      }
    } catch (e) {
      debugPrint('Error loading active route: $e');
    } finally {
      if (mounted && !silent) {
        setState(() => _isLoadingActiveRoute = false);
      }
    }
  }

  Future<void> _requestRemotePermission() async {
    setState(() => _isLoadingActiveRoute = true);
    try {
      final secureStorage = ref.read(secureStorageProvider);
      final token = await secureStorage.getAccessToken();

      final response = await http.post(
        Uri.parse('${AppConfig.apiUrl}/api/v1/tenant/customers/${widget.customerId}/allow-remote'),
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
        await _fetchActiveRoute(silent: false);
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
        setState(() => _isLoadingActiveRoute = false);
      }
    }
  }

  Future<void> _makeCall(String phone) async {
    final url = Uri.parse('tel:$phone');
    if (await canLaunchUrl(url)) {
      await launchUrl(url);
    } else {
      if (mounted) {
        ScaffoldMessenger.of(context).showSnackBar(
          const SnackBar(content: Text('No se pudo iniciar la llamada.')),
        );
      }
    }
  }

  Future<Map<String, dynamic>?> _previewReserveCustomer(String customerId, double myLat, double myLon) async {
    try {
      final secureStorage = ref.read(secureStorageProvider);
      final token = await secureStorage.getAccessToken();

      final response = await http.post(
        Uri.parse('${AppConfig.apiUrl}/api/v1/tenant/customers/$customerId/reserve'),
        headers: {
          'Content-Type': 'application/json',
          'Authorization': 'Bearer $token',
        },
        body: jsonEncode({
          'latitude': myLat,
          'longitude': myLon,
          'confirm': false,
        }),
      ).timeout(const Duration(seconds: 10));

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
            SnackBar(content: Text(errorMsg), backgroundColor: Colors.redAccent),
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

  Future<bool> _reserveCustomer(String customerId, double myLat, double myLon) async {
    setState(() => _isLoadingActiveRoute = true);
    try {
      final secureStorage = ref.read(secureStorageProvider);
      final token = await secureStorage.getAccessToken();

      final response = await http.post(
        Uri.parse('${AppConfig.apiUrl}/api/v1/tenant/customers/$customerId/reserve'),
        headers: {
          'Content-Type': 'application/json',
          'Authorization': 'Bearer $token',
        },
        body: jsonEncode({
          'latitude': myLat,
          'longitude': myLon,
          'confirm': true,
        }),
      ).timeout(const Duration(seconds: 10));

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
            SnackBar(content: Text(errorMsg), backgroundColor: Colors.redAccent),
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
        setState(() => _isLoadingActiveRoute = false);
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

  void _showNavigationOptions(double destLat, double destLon) async {
    final isThisCustomerActiveRoute = _activeRoute != null && _activeRoute!['customerId'].toString() == widget.customerId;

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
              widget.fullName,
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
                if (isThisCustomerActiveRoute) {
                  _openGoogleMaps(destLat, destLon);
                } else {
                  // Obtener ubicación actual para confirmar la ruta
                  double myLat = 0.0;
                  double myLon = 0.0;
                  try {
                    final position = await LocationPermissionService.getCurrentLocation();
                    if (position != null) {
                      myLat = position.latitude;
                      myLon = position.longitude;
                    }
                  } catch (_) {}

                  final preview = await _previewReserveCustomer(widget.customerId, myLat, myLon);
                  if (preview != null && mounted) {
                    final confirm = await showDialog<bool>(
                      context: context,
                      builder: (confirmCtx) => AlertDialog(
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
                            onPressed: () => Navigator.of(confirmCtx).pop(false),
                            child: const Text('Cancelar', style: TextStyle(color: _textSecondary)),
                          ),
                          ElevatedButton(
                            onPressed: () => Navigator.of(confirmCtx).pop(true),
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
                      final reserved = await _reserveCustomer(widget.customerId, myLat, myLon);
                      if (reserved && mounted) {
                        _openGoogleMaps(destLat, destLon);
                        _fetchActiveRoute(silent: false);
                      }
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
                if (isThisCustomerActiveRoute) {
                  _openWaze(destLat, destLon);
                } else {
                  // Obtener ubicación actual para confirmar la ruta
                  double myLat = 0.0;
                  double myLon = 0.0;
                  try {
                    final position = await LocationPermissionService.getCurrentLocation();
                    if (position != null) {
                      myLat = position.latitude;
                      myLon = position.longitude;
                    }
                  } catch (_) {}

                  final preview = await _previewReserveCustomer(widget.customerId, myLat, myLon);
                  if (preview != null && mounted) {
                    final confirm = await showDialog<bool>(
                      context: context,
                      builder: (confirmCtx) => AlertDialog(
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
                            onPressed: () => Navigator.of(confirmCtx).pop(false),
                            child: const Text('Cancelar', style: TextStyle(color: _textSecondary)),
                          ),
                          ElevatedButton(
                            onPressed: () => Navigator.of(confirmCtx).pop(true),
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
                      final reserved = await _reserveCustomer(widget.customerId, myLat, myLon);
                      if (reserved && mounted) {
                        _openWaze(destLat, destLon);
                        _fetchActiveRoute(silent: false);
                      }
                    }
                  }
                }
              },
            ),
          ],
        ),
      ),
    );
  }

  Future<void> _loadLoans() async {
    final String? previousSelectedLoanId =
        (_selectedLoan?['id'] ?? _selectedLoan?['loanId'])?.toString();
    setState(() {
      _isLoadingLoans = true;
      _errorMessage = null;
      _customerLoans = [];
      _loanSchedule = null;
      _installments = [];
    });

    try {
      final secureStorage = ref.read(secureStorageProvider);
      final token = await secureStorage.getAccessToken();

      // Cargar todos los préstamos del tenant
      final response = await http
          .get(
            Uri.parse(
              '${AppConfig.apiUrl}/api/v1/tenant/loans?page=1&pageSize=100',
            ),
            headers: {
              'Content-Type': 'application/json',
              'Authorization': 'Bearer $token',
            },
          )
          .timeout(const Duration(seconds: 10));

      if (response.statusCode == 200) {
        final data = jsonDecode(response.body);
        final List<dynamic> allLoans = data['items'] ?? [];

        // Filtrar por este cliente
        final filteredLoans =
            allLoans
                .where((l) => l['customerId'].toString() == widget.customerId)
                .toList();

        setState(() {
          _customerLoans = filteredLoans;
        });

        if (filteredLoans.isNotEmpty) {
          // Determinar cuál seleccionar para mantener la permanencia
          Map<String, dynamic>? toSelect;

          if (previousSelectedLoanId != null) {
            final matched = filteredLoans.firstWhere(
              (l) =>
                  (l['id'] ?? l['loanId'])?.toString() ==
                  previousSelectedLoanId,
              orElse: () => null,
            );
            if (matched != null) {
              toSelect = matched as Map<String, dynamic>;
            }
          }

          if (toSelect == null && widget.initialLoanId != null) {
            final matched = filteredLoans.firstWhere(
              (l) =>
                  (l['id'] ?? l['loanId'])?.toString() == widget.initialLoanId,
              orElse: () => null,
            );
            if (matched != null) {
              toSelect = matched as Map<String, dynamic>;
            }
          }

          toSelect ??= filteredLoans.first as Map<String, dynamic>;
          _selectLoan(toSelect);
        }
      } else {
        setState(() {
          _errorMessage = 'Error al cargar préstamos: ${response.statusCode}';
        });
      }
    } catch (e) {
      setState(() {
        _errorMessage = 'Error de conexión: ${e.toString()}';
      });
    } finally {
      if (mounted) {
        setState(() => _isLoadingLoans = false);
      }
    }
  }

  Future<void> _loadSchedule(String loanId) async {
    setState(() {
      _isLoadingSchedule = true;
      _errorMessage = null;
      _loanSchedule = null;
      _installments = [];
    });

    try {
      final secureStorage = ref.read(secureStorageProvider);
      final token = await secureStorage.getAccessToken();

      final response = await http
          .get(
            Uri.parse(
              '${AppConfig.apiUrl}/api/v1/tenant/loans/$loanId/schedule?page=1&pageSize=100',
            ),
            headers: {
              'Content-Type': 'application/json',
              'Authorization': 'Bearer $token',
            },
          )
          .timeout(const Duration(seconds: 10));

      if (response.statusCode == 200) {
        final data = jsonDecode(response.body);
        setState(() {
          _loanSchedule = data;
          _installments = data['installments']?['items'] ?? [];
        });
        _scrollToFirstUnpaid();
      } else {
        setState(() {
          _errorMessage = 'Error al cargar cronograma: ${response.statusCode}';
        });
      }
    } catch (e) {
      setState(() {
        _errorMessage = 'Error de conexión: ${e.toString()}';
      });
    } finally {
      if (mounted) {
        setState(() => _isLoadingSchedule = false);
      }
    }
  }

  void _scrollToFirstUnpaid() {
    if (_installments.isEmpty) return;
    WidgetsBinding.instance.addPostFrameCallback((_) {
      if (_gridScrollController.hasClients) {
        final firstUnpaidIndex = _installments.indexWhere((inst) => inst['status'] != 'Paid');
        if (firstUnpaidIndex != -1) {
          final row = firstUnpaidIndex ~/ 6;
          const itemHeight = 56.0;
          const spacing = 8.0;
          final targetOffset = row * (itemHeight + spacing);
          
          _gridScrollController.animateTo(
            targetOffset,
            duration: const Duration(milliseconds: 400),
            curve: Curves.easeInOut,
          );
        }
      }
    });
  }

  void _selectLoan(Map<String, dynamic> loan) {
    setState(() {
      _selectedLoan = loan;
    });
    final loanId = loan['id'] ?? loan['loanId'];
    if (loanId != null) {
      _loadSchedule(loanId.toString());
    }
  }

  Future<void> _processPayment(int installmentNumber, double amount) async {
    final loanId = _selectedLoan?['id'] ?? _selectedLoan?['loanId'];
    if (loanId == null) return;

    // Mostrar diálogo de confirmación de pago con loading
    bool? confirmed = await showDialog<bool>(
      context: context,
      builder: (BuildContext dialogContext) {
        bool isPaying = false;
        return StatefulBuilder(
          builder: (context, setDialogState) {
            return AlertDialog(
              backgroundColor: _cardColor,
              shape: RoundedRectangleBorder(
                borderRadius: BorderRadius.circular(20),
                side: const BorderSide(color: _borderColor),
              ),
              title: Text(
                'Registrar Pago - Cuota #$installmentNumber',
                style: const TextStyle(
                  color: _textPrimary,
                  fontWeight: FontWeight.bold,
                  fontSize: 18,
                ),
              ),
              content: Column(
                mainAxisSize: MainAxisSize.min,
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  const Text(
                    '¿Desea registrar el pago de esta cuota?',
                    style: TextStyle(color: _textSecondary, fontSize: 14),
                  ),
                  const SizedBox(height: 16),
                  Text(
                    'Monto a Pagar: S/ ${amount.toStringAsFixed(2)}',
                    style: const TextStyle(
                      color: _accentColor,
                      fontWeight: FontWeight.bold,
                      fontSize: 16,
                    ),
                  ),
                  if (isPaying) ...[
                    const SizedBox(height: 20),
                    const Center(
                      child: CircularProgressIndicator(color: _accentColor),
                    ),
                  ],
                ],
              ),
              actions: [
                TextButton(
                  onPressed:
                      isPaying
                          ? null
                          : () => Navigator.of(dialogContext).pop(false),
                  child: const Text(
                    'Cancelar',
                    style: TextStyle(color: _textSecondary),
                  ),
                ),
                ElevatedButton(
                  onPressed:
                      isPaying
                          ? null
                          : () async {
                            setDialogState(() => isPaying = true);
                            try {
                              final secureStorage = ref.read(
                                secureStorageProvider,
                              );
                              final token =
                                  await secureStorage.getAccessToken();

                              // Obtener coordenadas GPS
                              final position =
                                  await LocationPermissionService.getCurrentLocation();
                              final lat = position?.latitude ?? 0.0;
                              final lng = position?.longitude ?? 0.0;

                              final response = await http.post(
                                Uri.parse(
                                  '${AppConfig.apiUrl}/api/v1/payments',
                                ),
                                headers: {
                                  'Content-Type': 'application/json',
                                  'Authorization': 'Bearer $token',
                                },
                                body: jsonEncode({
                                  'loanId': loanId,
                                  'installmentNumber': installmentNumber,
                                  'latitude': lat,
                                  'longitude': lng,
                                  'notes': 'Pago registrado desde la app móvil',
                                }),
                              );
                              if (!dialogContext.mounted) return;

                              if (response.statusCode == 200 ||
                                  response.statusCode == 201) {
                                Navigator.of(dialogContext).pop(true);
                              } else {
                                String errorMsg =
                                    'Error al procesar: ${response.statusCode}';
                                try {
                                  final responseData = jsonDecode(
                                    response.body,
                                  );
                                  if (responseData is Map &&
                                      responseData.containsKey('message')) {
                                    errorMsg =
                                        responseData['message'].toString();
                                  } else if (responseData is Map &&
                                      responseData.containsKey('Message')) {
                                    errorMsg =
                                        responseData['Message'].toString();
                                  }
                                } catch (_) {}

                                if (context.mounted) {
                                  ScaffoldMessenger.of(context).showSnackBar(
                                    SnackBar(
                                      content: Text(errorMsg),
                                      backgroundColor: Colors.redAccent,
                                    ),
                                  );
                                }
                                Navigator.of(dialogContext).pop(false);
                              }
                            } catch (e) {
                              if (!dialogContext.mounted) return;
                              if (context.mounted) {
                                ScaffoldMessenger.of(context).showSnackBar(
                                  SnackBar(
                                    content: Text('Error: ${e.toString()}'),
                                  ),
                                );
                              }
                              Navigator.of(dialogContext).pop(false);
                            }
                          },
                  style: ElevatedButton.styleFrom(
                    backgroundColor: _accentColor,
                  ),
                  child: const Text(
                    'Confirmar Pago',
                    style: TextStyle(
                      color: Colors.white,
                      fontWeight: FontWeight.bold,
                    ),
                  ),
                ),
              ],
            );
          },
        );
      },
    );

    if (confirmed == true && mounted) {
      ScaffoldMessenger.of(context).showSnackBar(
        const SnackBar(
          content: Text(
            '¡Pago registrado con éxito!',
            style: TextStyle(color: _textPrimary),
          ),
          backgroundColor: Colors.green,
          behavior: SnackBarBehavior.floating,
        ),
      );
      // Recargar préstamos y cronograma
      _loadLoans();
    }
  }

  String _formatDueDate(String dueDateStr) {
    try {
      final date = DateTime.parse(dueDateStr);
      return '${date.day}/${date.month}';
    } catch (_) {
      return dueDateStr;
    }
  }

  @override
  Widget build(BuildContext context) {
    final outstandingBalance =
        double.tryParse(
          _loanSchedule?['outstandingBalance']?.toString() ?? '0',
        ) ??
        0.0;
    final principalAmount =
        double.tryParse(_loanSchedule?['principalAmount']?.toString() ?? '0') ??
        0.0;
    final amountPaid =
        double.tryParse(_loanSchedule?['amountPaid']?.toString() ?? '0') ?? 0.0;
    final paymentPercentage =
        double.tryParse(
          _loanSchedule?['paymentPercentage']?.toString() ?? '0',
        ) ??
        0.0;
    final progress = paymentPercentage / 100.0;

    return Scaffold(
      backgroundColor: _bgColor,
      appBar: AppBar(
        backgroundColor: _bgColor,
        elevation: 0,
        leading: IconButton(
          icon: const Icon(
            Icons.arrow_back_ios_new_rounded,
            color: _textPrimary,
          ),
          onPressed: () => Navigator.of(context).pop(),
        ),
        title: const Text(
          'Detalle de Préstamo',
          style: TextStyle(
            color: _textPrimary,
            fontWeight: FontWeight.bold,
            fontSize: 18,
          ),
        ),
        centerTitle: true,
      ),
      body: SafeArea(
        child:
            _isLoadingLoans
                ? const Center(
                  child: CircularProgressIndicator(color: _accentColor),
                )
                : _errorMessage != null
                ? Center(
                  child: Padding(
                    padding: const EdgeInsets.all(24.0),
                    child: Column(
                      mainAxisAlignment: MainAxisAlignment.center,
                      children: [
                        const Icon(
                          Icons.error_outline_rounded,
                          color: Colors.redAccent,
                          size: 48,
                        ),
                        const SizedBox(height: 16),
                        Text(
                          _errorMessage!,
                          style: const TextStyle(color: _textSecondary),
                        ),
                        const SizedBox(height: 16),
                        ElevatedButton(
                          onPressed: _loadLoans,
                          style: ElevatedButton.styleFrom(
                            backgroundColor: _accentColor,
                          ),
                          child: const Text(
                            'Reintentar',
                            style: TextStyle(color: Colors.white),
                          ),
                        ),
                      ],
                    ),
                  ),
                )
                : _customerLoans.isEmpty
                ? Center(
                  child: Padding(
                    padding: const EdgeInsets.all(24.0),
                    child: Column(
                      mainAxisAlignment: MainAxisAlignment.center,
                      children: [
                        const Icon(
                          Icons.info_outline_rounded,
                          color: _textSecondary,
                          size: 50,
                        ),
                        const SizedBox(height: 16),
                        Text(
                          'El cliente ${widget.fullName} no tiene ningún préstamo registrado.',
                          textAlign: TextAlign.center,
                          style: const TextStyle(
                            color: _textSecondary,
                            fontSize: 15,
                          ),
                        ),
                        ElevatedButton.icon(
                          onPressed: () {
                            context.push(
                              '/create-loan',
                              extra: {
                                'customerId': widget.customerId,
                                'customerName': widget.fullName,
                              },
                            );
                          },
                          style: ElevatedButton.styleFrom(
                            backgroundColor: _accentColor,
                            shape: RoundedRectangleBorder(
                              borderRadius: BorderRadius.circular(16),
                            ),
                            padding: const EdgeInsets.symmetric(
                              horizontal: 24,
                              vertical: 12,
                            ),
                          ),
                          icon: const Icon(
                            Icons.add_rounded,
                            color: Colors.white,
                          ),
                          label: const Text(
                            'Crear Préstamo',
                            style: TextStyle(
                              color: Colors.white,
                              fontWeight: FontWeight.bold,
                            ),
                          ),
                        ),
                        const SizedBox(height: 12),
                        TextButton(
                          onPressed: () => Navigator.of(context).pop(),
                          child: const Text(
                            'Volver',
                            style: TextStyle(color: _textSecondary),
                          ),
                        ),
                      ],
                    ),
                  ),
                )
                : SingleChildScrollView(
                  child: Padding(
                    padding: const EdgeInsets.symmetric(
                      horizontal: 24.0,
                      vertical: 12.0,
                    ),
                    child: Column(
                      crossAxisAlignment: CrossAxisAlignment.start,
                      children: [
                        // --- SELECTOR DE CRÉDITO (SI HAY N CRÉDITOS) ---
                        if (_customerLoans.length > 1) ...[
                          const Text(
                            'Seleccionar Préstamo Activo:',
                            style: TextStyle(
                              color: _textSecondary,
                              fontSize: 13,
                              fontWeight: FontWeight.bold,
                            ),
                          ),
                          const SizedBox(height: 8),
                          InkWell(
                            onTap: () {
                              setState(() {
                                _isDropdownOpen = !_isDropdownOpen;
                              });
                            },
                            child: Container(
                              height: 50,
                              padding: const EdgeInsets.symmetric(
                                horizontal: 16,
                              ),
                              decoration: BoxDecoration(
                                color: _cardColor,
                                borderRadius: BorderRadius.circular(16),
                                border: Border.all(color: _borderColor),
                              ),
                              child: Row(
                                mainAxisAlignment:
                                    MainAxisAlignment.spaceBetween,
                                children: [
                                  Text(
                                    _selectedLoan != null
                                        ? 'Préstamo S/ ${(_selectedLoan?['amount'] ?? _selectedLoan?['principalAmount'] ?? 0.0).toStringAsFixed(2)} (${_selectedLoan?['startDate'] != null ? DateTime.parse(_selectedLoan!['startDate'].toString()).toLocal().toString().substring(0, 10) : '—'})'
                                        : 'Seleccionar préstamo...',
                                    style: const TextStyle(
                                      color: _textPrimary,
                                      fontSize: 15,
                                    ),
                                  ),
                                  Icon(
                                    _isDropdownOpen
                                        ? Icons.keyboard_arrow_up_rounded
                                        : Icons.keyboard_arrow_down_rounded,
                                    color: _accentColor,
                                  ),
                                ],
                              ),
                            ),
                          ),
                          if (_isDropdownOpen) ...[
                            const SizedBox(height: 4),
                            Container(
                              decoration: BoxDecoration(
                                color: _cardColor,
                                borderRadius: BorderRadius.circular(16),
                                border: Border.all(color: _borderColor),
                                boxShadow: [
                                  BoxShadow(
                                    color: Colors.black.withAlpha(25),
                                    blurRadius: 10,
                                    offset: const Offset(0, 5),
                                  ),
                                ],
                              ),
                              child: Column(
                                children:
                                    _customerLoans.map((l) {
                                      final amount =
                                          l['amount'] ??
                                          l['principalAmount'] ??
                                          0.0;
                                      final dateStr =
                                          l['startDate'] != null
                                              ? DateTime.parse(
                                                l['startDate'].toString(),
                                              ).toLocal().toString().substring(
                                                0,
                                                10,
                                              )
                                              : '—';
                                      final isSelected = l == _selectedLoan;
                                      return InkWell(
                                        onTap: () {
                                          setState(() {
                                            _isDropdownOpen = false;
                                          });
                                          _selectLoan(l);
                                        },
                                        child: Container(
                                          padding: const EdgeInsets.symmetric(
                                            horizontal: 16,
                                            vertical: 14,
                                          ),
                                          decoration: BoxDecoration(
                                            color:
                                                isSelected
                                                    ? _accentColor.withAlpha(20)
                                                    : Colors.transparent,
                                            border: Border(
                                              bottom: BorderSide(
                                                color:
                                                    l == _customerLoans.last
                                                        ? Colors.transparent
                                                        : _borderColor,
                                              ),
                                            ),
                                          ),
                                          child: Row(
                                            mainAxisAlignment:
                                                MainAxisAlignment.spaceBetween,
                                            children: [
                                              Text(
                                                'Préstamo S/ ${amount.toStringAsFixed(2)} ($dateStr)',
                                                style: TextStyle(
                                                  color:
                                                      isSelected
                                                          ? _accentColor
                                                          : _textPrimary,
                                                  fontWeight:
                                                      isSelected
                                                          ? FontWeight.bold
                                                          : FontWeight.normal,
                                                  fontSize: 14,
                                                ),
                                              ),
                                              if (isSelected)
                                                const Icon(
                                                  Icons.check_rounded,
                                                  color: _accentColor,
                                                  size: 18,
                                                ),
                                            ],
                                          ),
                                        ),
                                      );
                                    }).toList(),
                              ),
                            ),
                          ],
                          const SizedBox(height: 20),
                        ],

                        // --- CABECERA DE DATOS DEL CLIENTE Y PRÉSTAMO ---
                        Container(
                          decoration: BoxDecoration(
                            color: _cardColor,
                            borderRadius: BorderRadius.circular(20),
                            border: Border.all(color: _borderColor),
                          ),
                          padding: const EdgeInsets.all(20),
                          child: Column(
                            crossAxisAlignment: CrossAxisAlignment.start,
                            children: [
                              Row(
                                mainAxisAlignment:
                                    MainAxisAlignment.spaceBetween,
                                children: [
                                  Expanded(
                                    child: Text(
                                      widget.fullName,
                                      style: const TextStyle(
                                        color: _textPrimary,
                                        fontSize: 20,
                                        fontWeight: FontWeight.bold,
                                      ),
                                    ),
                                  ),
                                  Container(
                                    padding: const EdgeInsets.symmetric(
                                      horizontal: 10,
                                      vertical: 4,
                                    ),
                                    decoration: BoxDecoration(
                                      color: Colors.green.withAlpha(30),
                                      borderRadius: BorderRadius.circular(12),
                                      border: Border.all(
                                        color: Colors.green.withAlpha(120),
                                      ),
                                    ),
                                    child: Text(
                                      (_selectedLoan?['status'] ?? 'Active')
                                          .toString()
                                          .toUpperCase(),
                                      style: const TextStyle(
                                        color: Colors.green,
                                        fontSize: 11,
                                        fontWeight: FontWeight.bold,
                                      ),
                                    ),
                                  ),
                                ],
                              ),
                              const SizedBox(height: 16),
                              const Divider(color: _borderColor),
                              const SizedBox(height: 8),
                              Row(
                                mainAxisAlignment:
                                    MainAxisAlignment.spaceBetween,
                                children: [
                                  _buildMetric(
                                    'Prestado',
                                    'S/ ${principalAmount.toStringAsFixed(2)}',
                                  ),
                                  _buildMetric(
                                    'Pagado',
                                    'S/ ${amountPaid.toStringAsFixed(2)}',
                                  ),
                                  _buildMetric(
                                    'Saldo',
                                    'S/ ${outstandingBalance.toStringAsFixed(2)}',
                                  ),
                                ],
                              ),
                              const SizedBox(height: 16),
                              Row(
                                children: [
                                  Expanded(
                                    child: ClipRRect(
                                      borderRadius: BorderRadius.circular(4),
                                      child: LinearProgressIndicator(
                                        value: progress.clamp(0.0, 1.0),
                                        backgroundColor: _bgColor,
                                        color: _accentColor,
                                        minHeight: 8,
                                      ),
                                    ),
                                  ),
                                  const SizedBox(width: 12),
                                  Text(
                                    '${paymentPercentage.toStringAsFixed(0)}%',
                                    style: const TextStyle(
                                      color: _textSecondary,
                                      fontSize: 12,
                                      fontWeight: FontWeight.bold,
                                    ),
                                  ),
                                ],
                              ),
                              const Divider(color: _borderColor, height: 24),
                              Row(
                                children: [
                                  // Botón Llamar
                                  Expanded(
                                    child: OutlinedButton.icon(
                                      onPressed: (!_isLoadingCustomerDetail && _customerDetail != null && _customerDetail!['phoneNumber'] != null && _customerDetail!['phoneNumber'].toString().isNotEmpty)
                                          ? () => _makeCall(_customerDetail!['phoneNumber'].toString())
                                          : null,
                                      style: OutlinedButton.styleFrom(
                                        foregroundColor: _accentColor,
                                        side: const BorderSide(color: _borderColor, width: 1),
                                        shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(12)),
                                        padding: const EdgeInsets.symmetric(vertical: 8),
                                      ),
                                      icon: const Icon(Icons.phone_rounded, size: 14),
                                      label: const Text('Llamar', style: TextStyle(fontSize: 11, fontWeight: FontWeight.bold)),
                                    ),
                                  ),
                                  const SizedBox(width: 8),
                                  // Botón Navegar
                                  Expanded(
                                    child: OutlinedButton.icon(
                                      onPressed: (!_isLoadingCustomerDetail && _customerDetail != null && _customerDetail!['latitude'] != null && _customerDetail!['longitude'] != null)
                                          ? () => _showNavigationOptions(
                                                _customerDetail!['latitude'] as double,
                                                _customerDetail!['longitude'] as double,
                                              )
                                          : null,
                                      style: OutlinedButton.styleFrom(
                                        foregroundColor: _accentColor,
                                        side: const BorderSide(color: _borderColor, width: 1),
                                        shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(12)),
                                        padding: const EdgeInsets.symmetric(vertical: 8),
                                      ),
                                      icon: const Icon(Icons.navigation_rounded, size: 14),
                                      label: const Text('Navegar', style: TextStyle(fontSize: 11, fontWeight: FontWeight.bold)),
                                    ),
                                  ),
                                  const SizedBox(width: 8),
                                  // Botón Refinanciar (Placeholder)
                                  Expanded(
                                    child: OutlinedButton.icon(
                                      onPressed: () {
                                        ScaffoldMessenger.of(context).showSnackBar(
                                          const SnackBar(
                                            content: Text('Funcionalidad en desarrollo: Refinanciación de cuotas próximamente.'),
                                            backgroundColor: Colors.orange,
                                          ),
                                        );
                                      },
                                      style: OutlinedButton.styleFrom(
                                        foregroundColor: Colors.orange,
                                        side: BorderSide(color: Colors.orange.withAlpha(60), width: 1),
                                        shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(12)),
                                        padding: const EdgeInsets.symmetric(vertical: 8),
                                      ),
                                      icon: const Icon(Icons.autorenew_rounded, size: 14),
                                      label: const Text('Refinanciar', style: TextStyle(fontSize: 11, fontWeight: FontWeight.bold)),
                                    ),
                                  ),
                                ],
                              ),
                            ],
                          ),
                        ),
                        const SizedBox(height: 24),

                        // --- BANNER DE ADVERTENCIA DE RUTA Y PROXIMIDAD ---
                        (() {
                          final isThisCustomerActiveRoute = _activeRoute != null && _activeRoute!['customerId'].toString() == widget.customerId;
                          final canCollect = isThisCustomerActiveRoute && _activeRoute!['canCollectPayment'] == true;
                          final requiresOverride = isThisCustomerActiveRoute && _activeRoute!['requiresRemotePaymentOverride'] == true;

                          if (canCollect) {
                            return const SizedBox.shrink();
                          }

                          return Container(
                            margin: const EdgeInsets.only(bottom: 20),
                            padding: const EdgeInsets.all(16),
                            decoration: BoxDecoration(
                              color: requiresOverride ? Colors.orange.withAlpha(20) : Colors.redAccent.withAlpha(15),
                              borderRadius: BorderRadius.circular(16),
                              border: Border.all(
                                color: requiresOverride ? Colors.orange.withAlpha(80) : Colors.redAccent.withAlpha(60),
                                width: 1.5,
                              ),
                            ),
                            child: Column(
                              crossAxisAlignment: CrossAxisAlignment.start,
                              children: [
                                Row(
                                  children: [
                                    Icon(
                                      requiresOverride ? Icons.warning_amber_rounded : Icons.lock_outline_rounded,
                                      color: requiresOverride ? Colors.orange : Colors.redAccent,
                                      size: 20,
                                    ),
                                    const SizedBox(width: 8),
                                    Text(
                                      requiresOverride ? 'Cobro fuera de rango' : 'Cobro bloqueado',
                                      style: TextStyle(
                                        color: requiresOverride ? Colors.orange.shade700 : Colors.redAccent,
                                        fontWeight: FontWeight.bold,
                                        fontSize: 14,
                                      ),
                                    ),
                                  ],
                                ),
                                const SizedBox(height: 8),
                                Text(
                                  requiresOverride
                                      ? 'Estás a más de 100 metros del domicilio del cliente. Para habilitar los cobros, solicita un permiso de cobro remoto temporal.'
                                      : 'No tienes una ruta activa vigente iniciada hacia este cliente. Para registrar pagos, debes iniciar la ruta desde "Clientes Cercanos".',
                                  style: const TextStyle(
                                    color: _textPrimary,
                                    fontSize: 12,
                                    height: 1.4,
                                  ),
                                ),
                                if (requiresOverride) ...[
                                  const SizedBox(height: 12),
                                  SizedBox(
                                    width: double.infinity,
                                    height: 36,
                                    child: ElevatedButton.icon(
                                      onPressed: _isLoadingActiveRoute ? null : () => _requestRemotePermission(),
                                      style: ElevatedButton.styleFrom(
                                        backgroundColor: Colors.orange,
                                        foregroundColor: Colors.white,
                                        shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(10)),
                                        elevation: 0,
                                      ),
                                      icon: _isLoadingActiveRoute
                                          ? const SizedBox(
                                              width: 14,
                                              height: 14,
                                              child: CircularProgressIndicator(color: Colors.white, strokeWidth: 2),
                                            )
                                          : const Icon(Icons.vpn_key_rounded, size: 14),
                                      label: const Text(
                                        'Solicitar Permiso Remoto',
                                        style: TextStyle(fontSize: 12, fontWeight: FontWeight.bold),
                                      ),
                                    ),
                                  ),
                                ],
                              ],
                            ),
                          );
                        }()),

                        // --- CUADRÍCULA EN FILAS DE SEIS ---
                        const Text(
                          'Progreso de Pagos',
                          style: TextStyle(
                            color: _textPrimary,
                            fontSize: 16,
                            fontWeight: FontWeight.bold,
                          ),
                        ),
                        const SizedBox(height: 12),

                        _isLoadingSchedule
                            ? const Center(
                              child: Padding(
                                padding: EdgeInsets.all(24.0),
                                child: CircularProgressIndicator(
                                  color: _accentColor,
                                ),
                              ),
                            )
                            : _installments.isEmpty
                            ? const Center(
                              child: Padding(
                                padding: EdgeInsets.all(24.0),
                                child: Text(
                                  'No hay cuotas programadas para este préstamo.',
                                  style: TextStyle(color: _textSecondary),
                                ),
                              ),
                            )
                            : ConstrainedBox(
                                constraints: const BoxConstraints(
                                  maxHeight: 280,
                                ),
                                child: GridView.builder(
                                  controller: _gridScrollController,
                                  shrinkWrap: true,
                                  physics: const BouncingScrollPhysics(),
                                  gridDelegate:
                                      const SliverGridDelegateWithFixedCrossAxisCount(
                                        crossAxisCount: 6,
                                        crossAxisSpacing: 8,
                                        mainAxisSpacing: 8,
                                        childAspectRatio: 1.0,
                                      ),
                                  itemCount: _installments.length,
                                  itemBuilder: (context, idx) {
                                    final inst = _installments[idx];
                                    final isPaid = inst['status'] == 'Paid';

                                    // Comprobar si está vencido
                                    bool isOverdue = false;
                                    try {
                                      final dueDate = DateTime.parse(
                                        inst['dueDate'],
                                      );
                                      final now = DateTime.now();
                                      final today = DateTime(
                                        now.year,
                                        now.month,
                                        now.day,
                                      );
                                      if (!isPaid && dueDate.isBefore(today)) {
                                        isOverdue = true;
                                      }
                                    } catch (_) {}

                                    final isThisCustomerActiveRoute = _activeRoute != null && _activeRoute!['customerId'].toString() == widget.customerId;
                                    final canCollect = isThisCustomerActiveRoute && _activeRoute!['canCollectPayment'] == true;

                                    return GestureDetector(
                                      onTap: isPaid
                                          ? null
                                          : () {
                                              if (!canCollect) {
                                                ScaffoldMessenger.of(context).showSnackBar(
                                                  const SnackBar(
                                                    content: Text('⚠️ Cobro Bloqueado: Debes iniciar la ruta y estar a menos de 100 metros del domicilio.'),
                                                    backgroundColor: Colors.redAccent,
                                                  ),
                                                );
                                                return;
                                              }
                                              _processPayment(
                                                inst['installmentNumber'] ?? (idx + 1),
                                                double.tryParse(inst['amount'].toString()) ?? 0.0,
                                              );
                                            },
                                      child: Container(
                                        alignment: Alignment.center,
                                        decoration: BoxDecoration(
                                          color: isPaid
                                              ? Colors.green.withAlpha(200)
                                              : isOverdue
                                                  ? Colors.redAccent.withAlpha(40)
                                                  : (canCollect ? _cardColor : Colors.grey.withAlpha(20)),
                                          borderRadius: BorderRadius.circular(8),
                                          border: Border.all(
                                            color: isPaid
                                                ? Colors.green
                                                : isOverdue
                                                    ? Colors.redAccent
                                                    : (canCollect ? _borderColor : _borderColor.withAlpha(60)),
                                            width: 1.5,
                                          ),
                                        ),
                                        child: Column(
                                          mainAxisAlignment: MainAxisAlignment.center,
                                          children: [
                                            Text(
                                              _formatDueDate(inst['dueDate'] ?? ''),
                                              style: TextStyle(
                                                color: isPaid
                                                    ? Colors.white
                                                    : (canCollect ? _textSecondary : _textSecondary.withAlpha(80)),
                                                fontSize: 10,
                                                fontWeight: FontWeight.bold,
                                              ),
                                            ),
                                            const SizedBox(height: 2),
                                            Text(
                                              '#${inst['installmentNumber']}',
                                              style: TextStyle(
                                                color: isPaid
                                                    ? Colors.white
                                                    : (canCollect ? _textPrimary : _textPrimary.withAlpha(80)),
                                                fontSize: 12,
                                                fontWeight: FontWeight.bold,
                                              ),
                                            ),
                                          ],
                                        ),
                                      ),
                                    );
                                  },
                                ),
                              ),
                      ],
                    ),
                  ),
                ),
      ),
    );
  }

  Widget _buildMetric(String label, String value) {
    return Column(
      crossAxisAlignment: CrossAxisAlignment.start,
      children: [
        Text(
          label,
          style: const TextStyle(
            color: _textSecondary,
            fontSize: 12,
            fontWeight: FontWeight.w500,
          ),
        ),
        const SizedBox(height: 4),
        Text(
          value,
          style: const TextStyle(
            color: _textPrimary,
            fontSize: 15,
            fontWeight: FontWeight.bold,
          ),
        ),
      ],
    );
  }
}
