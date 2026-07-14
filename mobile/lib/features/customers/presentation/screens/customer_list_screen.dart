// features/customers/presentation/screens/customer_list_screen.dart
import 'dart:convert';
import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:go_router/go_router.dart';
import 'package:http/http.dart' as http;
import '../../../../core/config/app_config.dart';
import '../../../../core/theme/app_colors.dart';
import '../../../../core/storage/secure_storage_service.dart';

class CustomerListScreen extends ConsumerStatefulWidget {
  const CustomerListScreen({super.key});

  @override
  ConsumerState<CustomerListScreen> createState() => _CustomerListScreenState();
}

class _CustomerListScreenState extends ConsumerState<CustomerListScreen> {
  List<dynamic> _customers = [];
  bool _isLoading = false;
  String? _errorMessage;
  String _searchQuery = '';

  static const Color _bgColor = AppColors.bgColor;
  static const Color _cardColor = AppColors.cardColor;
  static const Color _borderColor = AppColors.borderColor;
  static const Color _accentColor = AppColors.accentColor;
  static const Color _textPrimary = AppColors.textPrimary;
  static const Color _textSecondary = AppColors.textSecondary;

  @override
  void initState() {
    super.initState();
    _loadCustomers();
  }

  Future<void> _loadCustomers() async {
    setState(() {
      _isLoading = true;
      _errorMessage = null;
    });

    try {
      final secureStorage = ref.read(secureStorageProvider);
      final token = await secureStorage.getAccessToken();

      final response = await http.get(
        Uri.parse('${AppConfig.apiUrl}/api/v1/tenant/customers?page=1&pageSize=100'),
        headers: {
          'Content-Type': 'application/json',
          'Authorization': 'Bearer $token',
        },
      ).timeout(const Duration(seconds: 10));

      if (response.statusCode == 200) {
        final data = jsonDecode(response.body);
        setState(() {
          _customers = data['items'] ?? [];
        });
      } else {
        setState(() {
          _errorMessage = 'Error del servidor: ${response.statusCode}';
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

  Future<void> _handleCustomerTap(Map<String, dynamic> customer) async {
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
    // Filtrar clientes localmente
    final filteredCustomers = _customers.where((c) {
      final name = (c['fullName'] ?? '').toString().toLowerCase();
      final nationalId = (c['nationalId'] ?? '').toString().toLowerCase();
      final query = _searchQuery.toLowerCase();
      return name.contains(query) || nationalId.contains(query);
    }).toList();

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
          'Lista de Clientes',
          style: TextStyle(color: _textPrimary, fontWeight: FontWeight.bold, fontSize: 18),
        ),
        centerTitle: true,
      ),
      body: SafeArea(
        child: Column(
          children: [
            // --- BUSCADOR ---
            Padding(
              padding: const EdgeInsets.symmetric(horizontal: 24.0, vertical: 12.0),
              child: TextField(
                style: const TextStyle(color: _textPrimary, fontSize: 15),
                decoration: InputDecoration(
                  hintText: 'Buscar cliente por nombre o DNI...',
                  hintStyle: const TextStyle(color: _textSecondary, fontSize: 14),
                  prefixIcon: const Icon(Icons.search_rounded, color: _accentColor, size: 20),
                  suffixIcon: _searchQuery.isNotEmpty
                      ? IconButton(
                          icon: const Icon(Icons.clear, color: _textSecondary, size: 18),
                          onPressed: () {
                            setState(() {
                              _searchQuery = '';
                            });
                          },
                        )
                      : null,
                  enabledBorder: OutlineInputBorder(
                    borderRadius: BorderRadius.circular(16),
                    borderSide: const BorderSide(color: _borderColor),
                  ),
                  focusedBorder: OutlineInputBorder(
                    borderRadius: BorderRadius.circular(16),
                    borderSide: const BorderSide(color: _accentColor),
                  ),
                  filled: true,
                  fillColor: _cardColor,
                  contentPadding: const EdgeInsets.symmetric(horizontal: 16, vertical: 12),
                ),
                onChanged: (val) {
                  setState(() {
                    _searchQuery = val;
                  });
                },
              ),
            ),

            // --- CONTENIDO ---
            Expanded(
              child: _isLoading
                  ? const Center(
                      child: CircularProgressIndicator(color: _accentColor),
                    )
                  : _errorMessage != null
                      ? Padding(
                          padding: const EdgeInsets.all(24.0),
                          child: Center(
                            child: Column(
                              mainAxisAlignment: MainAxisAlignment.center,
                              children: [
                                const Icon(Icons.error_outline_rounded, color: Colors.redAccent, size: 48),
                                const SizedBox(height: 16),
                                Text(
                                  _errorMessage!,
                                  textAlign: TextAlign.center,
                                  style: const TextStyle(color: _textSecondary, fontSize: 14),
                                ),
                                const SizedBox(height: 24),
                                ElevatedButton(
                                  onPressed: _loadCustomers,
                                  style: ElevatedButton.styleFrom(
                                    backgroundColor: _accentColor,
                                    shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(16)),
                                    padding: const EdgeInsets.symmetric(horizontal: 24, vertical: 12),
                                  ),
                                  child: const Text('Reintentar', style: TextStyle(color: Colors.white, fontWeight: FontWeight.bold)),
                                ),
                              ],
                            ),
                          ),
                        )
                      : RefreshIndicator(
                          color: _accentColor,
                          backgroundColor: _cardColor,
                          onRefresh: _loadCustomers,
                          child: filteredCustomers.isEmpty
                              ? ListView(
                                  physics: const AlwaysScrollableScrollPhysics(),
                                  children: [
                                    SizedBox(height: MediaQuery.of(context).size.height * 0.25),
                                    const Center(
                                      child: Icon(Icons.people_outline_rounded, color: _textSecondary, size: 48),
                                    ),
                                    const SizedBox(height: 16),
                                    const Center(
                                      child: Text(
                                        'No se encontraron clientes',
                                        style: TextStyle(color: _textSecondary, fontSize: 15),
                                      ),
                                    ),
                                  ],
                                )
                              : ListView.separated(
                                  padding: const EdgeInsets.symmetric(horizontal: 24.0, vertical: 8.0),
                                  itemCount: filteredCustomers.length,
                                  separatorBuilder: (context, index) => const SizedBox(height: 12),
                                  itemBuilder: (context, index) {
                                    final customer = filteredCustomers[index];
                                    final fullName = customer['fullName'] ?? 'Sin Nombre';
                                    final nationalId = customer['nationalId'] ?? '—';
                                    final phoneNumber = customer['phoneNumber'] ?? '—';
                                    final isActive = customer['isActive'] ?? true;

                                    // Obtener las iniciales del nombre
                                    final words = fullName.trim().split(' ');
                                    final initials = words.length >= 2
                                        ? '${words[0][0]}${words[1][0]}'.toUpperCase()
                                        : words.isNotEmpty && words[0].isNotEmpty
                                            ? words[0][0].toUpperCase()
                                            : '?';

                                    return Container(
                                      decoration: BoxDecoration(
                                        color: _cardColor,
                                        borderRadius: BorderRadius.circular(16),
                                        border: Border.all(color: _borderColor),
                                      ),
                                      child: ListTile(
                                        contentPadding: const EdgeInsets.symmetric(horizontal: 16, vertical: 8),
                                        leading: CircleAvatar(
                                          radius: 20,
                                          backgroundColor: _accentColor.withAlpha(30),
                                          foregroundColor: _accentColor,
                                          child: Text(
                                            initials,
                                            style: const TextStyle(fontWeight: FontWeight.bold, fontSize: 14),
                                          ),
                                        ),
                                        title: Row(
                                          children: [
                                            Expanded(
                                              child: Text(
                                                fullName,
                                                style: const TextStyle(
                                                  color: _textPrimary,
                                                  fontWeight: FontWeight.bold,
                                                  fontSize: 15,
                                                ),
                                              ),
                                            ),
                                            const SizedBox(width: 8),
                                            // Estado activo/inactivo
                                            Container(
                                              width: 8,
                                              height: 8,
                                              decoration: BoxDecoration(
                                                shape: BoxShape.circle,
                                                color: isActive ? Colors.green : Colors.redAccent,
                                              ),
                                            ),
                                          ],
                                        ),
                                        subtitle: Column(
                                          crossAxisAlignment: CrossAxisAlignment.start,
                                          children: [
                                            const SizedBox(height: 4),
                                            Wrap(
                                              spacing: 16,
                                              runSpacing: 4,
                                              children: [
                                                Row(
                                                  mainAxisSize: MainAxisSize.min,
                                                  children: [
                                                    const Icon(Icons.badge_outlined, color: _textSecondary, size: 13),
                                                    const SizedBox(width: 4),
                                                    Text(
                                                      'DNI: $nationalId',
                                                      style: const TextStyle(color: _textSecondary, fontSize: 12),
                                                    ),
                                                  ],
                                                ),
                                                Row(
                                                  mainAxisSize: MainAxisSize.min,
                                                  children: [
                                                    const Icon(Icons.phone_android_rounded, color: _textSecondary, size: 13),
                                                    const SizedBox(width: 4),
                                                    Text(
                                                      phoneNumber,
                                                      style: const TextStyle(color: _textSecondary, fontSize: 12),
                                                    ),
                                                  ],
                                                ),
                                              ],
                                            ),
                                          ],
                                        ),
                                        trailing: const Icon(
                                          Icons.arrow_forward_ios_rounded,
                                          color: _textSecondary,
                                          size: 14,
                                        ),
                                        onTap: () => _handleCustomerTap(customer),
                                      ),
                                    );
                                  },
                                ),
                        ),
            ),
          ],
        ),
      ),
    );
  }
}
