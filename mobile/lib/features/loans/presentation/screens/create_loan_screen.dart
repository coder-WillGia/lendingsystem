// features/loans/presentation/screens/create_loan_screen.dart
import 'dart:convert';
import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:http/http.dart' as http;
import 'package:intl/intl.dart';
import '../../../../core/config/app_config.dart';
import '../../../../core/storage/secure_storage_service.dart';
import '../../../../core/theme/app_colors.dart';

class CreateLoanScreen extends ConsumerStatefulWidget {
  final String? customerId;
  final String? customerName;

  const CreateLoanScreen({
    super.key,
    this.customerId,
    this.customerName,
  });

  @override
  ConsumerState<CreateLoanScreen> createState() => _CreateLoanScreenState();
}

class _CreateLoanScreenState extends ConsumerState<CreateLoanScreen> {
  final _formKey = GlobalKey<FormState>();
  final _amountController = TextEditingController();

  List<dynamic> _customers = [];
  List<dynamic> _loanConfigs = [];
  
  String? _selectedCustomerId;
  String? _selectedLoanConfigId;
  static DateTime get _todayLima {
    final nowLima = DateTime.now().toUtc().subtract(const Duration(hours: 5));
    return DateTime(nowLima.year, nowLima.month, nowLima.day);
  }
  late DateTime _firstPaymentDate = _todayLima;
  String _adjustmentPosition = 'last';
  final bool _excludeSundays = true;

  bool _isLoadingDropdowns = true;
  bool _isAjusteDropdownOpen = false;
  bool _isSimulating = false;
  bool _isSubmitting = false;
  
  dynamic _simulationResult;
  String? _lastSimulationKey;
  String? _simulationError;

  static const Color _bgColor = AppColors.bgColor;
  static const Color _cardColor = AppColors.cardColor;
  static const Color _borderColor = AppColors.borderColor;
  static const Color _accentColor = AppColors.accentColor;
  static const Color _textPrimary = AppColors.textPrimary;
  static const Color _textSecondary = AppColors.textSecondary;

  @override
  void initState() {
    super.initState();
    if (widget.customerId != null) {
      _selectedCustomerId = widget.customerId;
    }
    _fetchMetadata();
  }

  @override
  void dispose() {
    _amountController.dispose();
    super.dispose();
  }

  String get _currentSimulationKey =>
      '$_selectedCustomerId|${_amountController.text}|$_selectedLoanConfigId|${DateFormat('yyyy-MM-dd').format(_firstPaymentDate)}|$_excludeSundays|$_adjustmentPosition';

  bool get _canCreate =>
      _simulationResult != null && _lastSimulationKey == _currentSimulationKey && !_isSubmitting;

  Future<void> _fetchMetadata() async {
    setState(() => _isLoadingDropdowns = true);

    try {
      final secureStorage = ref.read(secureStorageProvider);
      final token = await secureStorage.getAccessToken();

      // 1. Fetch Customers
      final customersRes = await http.get(
        Uri.parse('${AppConfig.apiUrl}/api/v1/tenant/customers?page=1&pageSize=100'),
        headers: {
          'Authorization': 'Bearer $token',
        },
      );

      // 2. Fetch Configurations
      final configsRes = await http.get(
        Uri.parse('${AppConfig.apiUrl}/api/v1/loan-configurations?page=1&pageSize=100'),
        headers: {
          'Authorization': 'Bearer $token',
        },
      );

      if (customersRes.statusCode == 200 && configsRes.statusCode == 200) {
        final customersData = jsonDecode(customersRes.body);
        final configsData = jsonDecode(configsRes.body);

        setState(() {
          _customers = customersData['items'] ?? [];
          _loanConfigs = (configsData['items'] ?? [])
              .where((c) => c['isActive'] == true)
              .toList();
          _isLoadingDropdowns = false;
        });
      } else {
        _showErrorSnackBar('Error cargando catálogos de base de datos.');
        setState(() => _isLoadingDropdowns = false);
      }
    } catch (e) {
      _showErrorSnackBar('Error de red: ${e.toString()}');
      setState(() => _isLoadingDropdowns = false);
    }
  }

  Future<void> _simulateLoan() async {
    if (!_formKey.currentState!.validate()) return;
    if (_selectedCustomerId == null) {
      _showErrorSnackBar('Por favor, selecciona un cliente.');
      return;
    }
    if (_selectedLoanConfigId == null) {
      _showErrorSnackBar('Por favor, selecciona una configuración de préstamo.');
      return;
    }

    setState(() {
      _isSimulating = true;
      _simulationError = null;
      _simulationResult = null;
    });

    try {
      final secureStorage = ref.read(secureStorageProvider);
      final token = await secureStorage.getAccessToken();

      final response = await http.post(
        Uri.parse('${AppConfig.apiUrl}/api/v1/loans/simulate'),
        headers: {
          'Content-Type': 'application/json',
          'Authorization': 'Bearer $token',
        },
        body: jsonEncode({
          'amount': double.parse(_amountController.text),
          'loanConfigId': _selectedLoanConfigId,
          'firstPaymentDate': DateFormat('yyyy-MM-dd').format(_firstPaymentDate),
          'excludeSundays': _excludeSundays,
          'adjustmentPosition': _adjustmentPosition,
          'page': 1,
          'pageSize': 100,
        }),
      );

      if (response.statusCode == 200) {
        final data = jsonDecode(response.body);
        setState(() {
          _simulationResult = data;
          _lastSimulationKey = _currentSimulationKey;
          _isSimulating = false;
        });
      } else {
        final error = jsonDecode(response.body);
        setState(() {
          _simulationError = error['message'] ?? 'Error al simular el préstamo.';
          _isSimulating = false;
        });
      }
    } catch (e) {
      setState(() {
        _simulationError = 'Error de red: ${e.toString()}';
        _isSimulating = false;
      });
    }
  }

  Future<bool> _showDuplicateConfirmDialog(String message) async {
    return await showDialog<bool>(
      context: context,
      barrierDismissible: false,
      builder: (context) => AlertDialog(
        backgroundColor: _cardColor,
        title: const Text('Advertencia', style: TextStyle(color: Colors.orangeAccent, fontWeight: FontWeight.bold)),
        content: Text(message, style: const TextStyle(color: _textPrimary)),
        actions: [
          TextButton(
            onPressed: () => Navigator.of(context).pop(false),
            child: const Text('Cancelar', style: TextStyle(color: _textSecondary)),
          ),
          TextButton(
            onPressed: () => Navigator.of(context).pop(true),
            child: const Text('Aceptar', style: TextStyle(color: _accentColor)),
          ),
        ],
      ),
    ) ?? false;
  }

  Future<void> _createLoan({bool force = false}) async {
    if (!_canCreate) return;

    setState(() => _isSubmitting = true);

    try {
      final secureStorage = ref.read(secureStorageProvider);
      final token = await secureStorage.getAccessToken();

      final response = await http.post(
        Uri.parse('${AppConfig.apiUrl}/api/v1/loans'),
        headers: {
          'Content-Type': 'application/json',
          'Authorization': 'Bearer $token',
        },
        body: jsonEncode({
          'customerId': _selectedCustomerId,
          'amount': double.parse(_amountController.text),
          'loanConfigId': _selectedLoanConfigId,
          'firstPaymentDate': DateFormat('yyyy-MM-dd').format(_firstPaymentDate),
          'excludeSundays': true,
          'adjustmentPosition': _adjustmentPosition,
          'forceDuplicate': force,
        }),
      );

      if (response.statusCode == 201) {
        if (mounted) {
          ScaffoldMessenger.of(context).showSnackBar(
            const SnackBar(
              content: Text('Préstamo creado con éxito'),
              backgroundColor: _accentColor,
              behavior: SnackBarBehavior.floating,
            ),
          );
          Navigator.of(context).pop();
        }
      } else if (response.statusCode == 409) {
        final data = jsonDecode(response.body);
        if (data['isWarning'] == true) {
          setState(() => _isSubmitting = false);
          final confirmed = await _showDuplicateConfirmDialog(data['message']);
          if (confirmed) {
            await _createLoan(force: true);
            return;
          } else {
            _showErrorSnackBar('Operación cancelada por el cobrador.');
          }
        } else {
          _showErrorSnackBar(data['message'] ?? 'Conflicto al crear el préstamo.');
        }
      } else {
        final error = jsonDecode(response.body);
        _showErrorSnackBar(error['message'] ?? 'No se pudo crear el préstamo.');
      }
    } catch (e) {
      _showErrorSnackBar('Error de red: ${e.toString()}');
    } finally {
      if (mounted) {
        setState(() => _isSubmitting = false);
      }
    }
  }

  void _showErrorSnackBar(String message) {
    if (!mounted) return;
    ScaffoldMessenger.of(context).showSnackBar(
      SnackBar(
        content: Text(message),
        backgroundColor: Colors.redAccent,
        behavior: SnackBarBehavior.floating,
      ),
    );
  }



  Future<void> _selectFirstPaymentDate(BuildContext context) async {
    final today = _todayLima;
    final DateTime? picked = await showDatePicker(
      context: context,
      initialDate: _firstPaymentDate.isBefore(today) ? today : _firstPaymentDate,
      firstDate: today,
      lastDate: today.add(const Duration(days: 365)),
      builder: (context, child) {
        return Theme(
          data: Theme.of(context).copyWith(
            colorScheme: const ColorScheme.dark(
              primary: _accentColor,
              onPrimary: Colors.white,
              surface: _cardColor,
              onSurface: _textPrimary,
            ),
          ),
          child: child!,
        );
      },
    );
    if (picked != null && picked != _firstPaymentDate) {
      setState(() {
        _firstPaymentDate = picked;
        _simulationResult = null; // Invalidate simulation on date change
      });
    }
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
          'Crear Préstamo',
          style: TextStyle(color: _textPrimary, fontWeight: FontWeight.bold, fontSize: 20),
        ),
        centerTitle: true,
      ),
      body: SafeArea(
        child: _isLoadingDropdowns
            ? const Center(
                child: CircularProgressIndicator(color: _accentColor),
              )
            : SingleChildScrollView(
                padding: const EdgeInsets.all(24.0),
                child: Form(
                  key: _formKey,
                  child: Column(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [
                      // --- FORMULARIO DE ORIGINACIÓN ---
                      Container(
                        padding: const EdgeInsets.all(24.0),
                        decoration: BoxDecoration(
                          color: _cardColor,
                          borderRadius: BorderRadius.circular(24.0),
                          border: Border.all(color: _borderColor),
                        ),
                        child: Column(
                          crossAxisAlignment: CrossAxisAlignment.start,
                          children: [
                            const Text(
                              'Parámetros de Préstamo',
                              style: TextStyle(
                                fontSize: 16,
                                fontWeight: FontWeight.bold,
                                color: _accentColor,
                              ),
                            ),
                            const SizedBox(height: 20),

                            // Selección de Cliente
                            _buildLabel('Cliente'),
                            Autocomplete<Map<String, dynamic>>(
                              optionsBuilder: (TextEditingValue textEditingValue) {
                                if (_customers.isEmpty) return const Iterable<Map<String, dynamic>>.empty();
                                return _customers.where((c) {
                                  final name = (c['fullName'] ?? '').toString().toLowerCase();
                                  return name.contains(textEditingValue.text.toLowerCase());
                                }).cast<Map<String, dynamic>>();
                              },
                              displayStringForOption: (Map<String, dynamic> option) {
                                return option['fullName'] ?? '';
                              },
                              onSelected: (Map<String, dynamic> selection) {
                                setState(() {
                                  _selectedCustomerId = selection['customerId'].toString();
                                  _simulationResult = null;
                                });
                              },
                              fieldViewBuilder: (BuildContext context, TextEditingController textEditingController, FocusNode focusNode, VoidCallback onFieldSubmitted) {
                                // Pre-fill name if we already have _selectedCustomerId set
                                if (_selectedCustomerId != null && textEditingController.text.isEmpty) {
                                  Map<String, dynamic>? selectedCustomer;
                                  for (final c in _customers) {
                                    if (c is Map && c['customerId'].toString() == _selectedCustomerId) {
                                      selectedCustomer = c.cast<String, dynamic>();
                                      break;
                                    }
                                  }
                                  if (selectedCustomer != null) {
                                    textEditingController.text = selectedCustomer['fullName'] ?? '';
                                  } else if (widget.customerName != null) {
                                    textEditingController.text = widget.customerName!;
                                  }
                                }

                                return TextFormField(
                                  controller: textEditingController,
                                  focusNode: focusNode,
                                  enabled: widget.customerId == null,
                                  onFieldSubmitted: (value) => onFieldSubmitted(),
                                  style: const TextStyle(color: _textPrimary, fontSize: 15),
                                  onChanged: (val) {
                                    if (val.isEmpty) {
                                      setState(() {
                                        _selectedCustomerId = null;
                                        _simulationResult = null;
                                      });
                                    }
                                  },
                                  decoration: InputDecoration(
                                    hintText: 'Buscar cliente...',
                                    hintStyle: const TextStyle(color: _textSecondary, fontSize: 14),
                                    prefixIcon: const Icon(Icons.person_outline_rounded, color: _accentColor, size: 20),
                                    suffixIcon: textEditingController.text.isNotEmpty
                                        ? IconButton(
                                            icon: const Icon(Icons.clear, color: _textSecondary, size: 18),
                                            onPressed: () {
                                              textEditingController.clear();
                                              setState(() {
                                                _selectedCustomerId = null;
                                                _simulationResult = null;
                                              });
                                            },
                                          )
                                        : const Icon(Icons.arrow_drop_down_rounded, color: _textSecondary, size: 24),
                                    enabledBorder: OutlineInputBorder(
                                      borderRadius: BorderRadius.circular(16),
                                      borderSide: const BorderSide(color: _borderColor),
                                    ),
                                    focusedBorder: OutlineInputBorder(
                                      borderRadius: BorderRadius.circular(16),
                                      borderSide: const BorderSide(color: _accentColor),
                                    ),
                                    contentPadding: const EdgeInsets.symmetric(horizontal: 16, vertical: 12),
                                  ),
                                );
                              },
                              optionsViewBuilder: (BuildContext context, AutocompleteOnSelected<Map<String, dynamic>> onSelected, Iterable<Map<String, dynamic>> options) {
                                return Align(
                                  alignment: Alignment.topLeft,
                                  child: Material(
                                    color: Colors.transparent,
                                    child: Container(
                                      width: MediaQuery.of(context).size.width - 96,
                                      margin: const EdgeInsets.only(top: 4.0),
                                      decoration: BoxDecoration(
                                        color: _cardColor,
                                        borderRadius: BorderRadius.circular(16),
                                        border: Border.all(color: _borderColor),
                                        boxShadow: [
                                          BoxShadow(
                                            color: Colors.black.withAlpha(76),
                                            blurRadius: 10,
                                            offset: const Offset(0, 5),
                                          ),
                                        ],
                                      ),
                                      constraints: const BoxConstraints(maxHeight: 200),
                                      child: ClipRRect(
                                        borderRadius: BorderRadius.circular(16),
                                        child: ListView.separated(
                                          padding: EdgeInsets.zero,
                                          shrinkWrap: true,
                                          itemCount: options.length,
                                          separatorBuilder: (context, index) => const Divider(color: _borderColor, height: 1),
                                          itemBuilder: (BuildContext context, int index) {
                                            final option = options.elementAt(index);
                                            return ListTile(
                                              title: Text(
                                                option['fullName'] ?? '',
                                                style: const TextStyle(color: _textPrimary, fontSize: 14),
                                              ),
                                              onTap: () => onSelected(option),
                                            );
                                          },
                                        ),
                                      ),
                                    ),
                                  ),
                                );
                              },
                            ),
                            const SizedBox(height: 16),

                            // Monto
                            _buildLabel('Monto del préstamo'),
                            TextFormField(
                              controller: _amountController,
                              keyboardType: const TextInputType.numberWithOptions(decimal: true),
                              style: const TextStyle(color: _textPrimary, fontSize: 15),
                              validator: (value) {
                                if (value == null || value.trim().isEmpty) return 'Ingresa un monto';
                                if (double.tryParse(value) == null || double.parse(value) <= 0) {
                                  return 'Ingresa un monto válido mayor a 0';
                                }
                                return null;
                              },
                              onChanged: (_) => setState(() => _simulationResult = null),
                              decoration: InputDecoration(
                                hintText: 'Monto a prestar (ej. 1000)',
                                hintStyle: const TextStyle(color: _textSecondary, fontSize: 14),
                                prefixIcon: const Icon(Icons.monetization_on_outlined, color: _accentColor, size: 20),
                                enabledBorder: OutlineInputBorder(
                                  borderRadius: BorderRadius.circular(16),
                                  borderSide: const BorderSide(color: _borderColor),
                                ),
                                focusedBorder: OutlineInputBorder(
                                  borderRadius: BorderRadius.circular(16),
                                  borderSide: const BorderSide(color: _accentColor),
                                ),
                                filled: true,
                                fillColor: _bgColor.withAlpha(120),
                              ),
                            ),
                            const SizedBox(height: 16),

                            // Configuración
                            // Selección de Configuración
                            _buildLabel('Configuración'),
                            Autocomplete<Map<String, dynamic>>(
                              optionsBuilder: (TextEditingValue textEditingValue) {
                                if (_loanConfigs.isEmpty) return const Iterable<Map<String, dynamic>>.empty();
                                return _loanConfigs.where((c) {
                                  final text = '${c['termInDays']} días — ${c['interestRate']}%'.toLowerCase();
                                  return text.contains(textEditingValue.text.toLowerCase());
                                }).cast<Map<String, dynamic>>();
                              },
                              displayStringForOption: (Map<String, dynamic> option) {
                                return '${option['termInDays']} días — ${option['interestRate']}%';
                              },
                              onSelected: (Map<String, dynamic> selection) {
                                setState(() {
                                  _selectedLoanConfigId = selection['id'].toString();
                                  _simulationResult = null;
                                });
                              },
                              fieldViewBuilder: (BuildContext context, TextEditingController textEditingController, FocusNode focusNode, VoidCallback onFieldSubmitted) {
                                // Pre-fill name if we already have _selectedLoanConfigId set
                                if (_selectedLoanConfigId != null && textEditingController.text.isEmpty) {
                                  Map<String, dynamic>? selectedConfig;
                                  for (final c in _loanConfigs) {
                                    if (c is Map && c['id'].toString() == _selectedLoanConfigId) {
                                      selectedConfig = c.cast<String, dynamic>();
                                      break;
                                    }
                                  }
                                  if (selectedConfig != null) {
                                    textEditingController.text = '${selectedConfig['termInDays']} días — ${selectedConfig['interestRate']}%';
                                  }
                                }

                                return TextFormField(
                                  controller: textEditingController,
                                  focusNode: focusNode,
                                  onFieldSubmitted: (value) => onFieldSubmitted(),
                                  style: const TextStyle(color: _textPrimary, fontSize: 15),
                                  onChanged: (val) {
                                    if (val.isEmpty) {
                                      setState(() {
                                        _selectedLoanConfigId = null;
                                        _simulationResult = null;
                                      });
                                    }
                                  },
                                  decoration: InputDecoration(
                                    hintText: 'Buscar configuración...',
                                    hintStyle: const TextStyle(color: _textSecondary, fontSize: 14),
                                    prefixIcon: const Icon(Icons.settings_outlined, color: _accentColor, size: 20),
                                    suffixIcon: textEditingController.text.isNotEmpty
                                        ? IconButton(
                                            icon: const Icon(Icons.clear, color: _textSecondary, size: 18),
                                            onPressed: () {
                                              textEditingController.clear();
                                              setState(() {
                                                _selectedLoanConfigId = null;
                                                _simulationResult = null;
                                              });
                                            },
                                          )
                                        : const Icon(Icons.arrow_drop_down_rounded, color: _textSecondary, size: 24),
                                    enabledBorder: OutlineInputBorder(
                                      borderRadius: BorderRadius.circular(16),
                                      borderSide: const BorderSide(color: _borderColor),
                                    ),
                                    focusedBorder: OutlineInputBorder(
                                      borderRadius: BorderRadius.circular(16),
                                      borderSide: const BorderSide(color: _accentColor),
                                    ),
                                    contentPadding: const EdgeInsets.symmetric(horizontal: 16, vertical: 12),
                                  ),
                                );
                              },
                              optionsViewBuilder: (BuildContext context, AutocompleteOnSelected<Map<String, dynamic>> onSelected, Iterable<Map<String, dynamic>> options) {
                                return Align(
                                  alignment: Alignment.topLeft,
                                  child: Material(
                                    color: Colors.transparent,
                                    child: Container(
                                      width: MediaQuery.of(context).size.width - 96,
                                      margin: const EdgeInsets.only(top: 4.0),
                                      decoration: BoxDecoration(
                                        color: _cardColor,
                                        borderRadius: BorderRadius.circular(16),
                                        border: Border.all(color: _borderColor),
                                        boxShadow: [
                                          BoxShadow(
                                            color: Colors.black.withAlpha(76),
                                            blurRadius: 10,
                                            offset: const Offset(0, 5),
                                          ),
                                        ],
                                      ),
                                      constraints: const BoxConstraints(maxHeight: 200),
                                      child: ClipRRect(
                                        borderRadius: BorderRadius.circular(16),
                                        child: ListView.separated(
                                          padding: EdgeInsets.zero,
                                          shrinkWrap: true,
                                          itemCount: options.length,
                                          separatorBuilder: (context, index) => const Divider(color: _borderColor, height: 1),
                                          itemBuilder: (BuildContext context, int index) {
                                            final option = options.elementAt(index);
                                            return ListTile(
                                              title: Text(
                                                '${option['termInDays']} días — ${option['interestRate']}%',
                                                style: const TextStyle(color: _textPrimary, fontSize: 14),
                                              ),
                                              onTap: () => onSelected(option),
                                            );
                                          },
                                        ),
                                      ),
                                    ),
                                  ),
                                );
                              },
                            ),
                            const SizedBox(height: 16),

                            // Fecha del Primer Pago
                            _buildLabel('Fecha del primer pago'),
                            InkWell(
                              onTap: () => _selectFirstPaymentDate(context),
                              child: Container(
                                height: 56,
                                padding: const EdgeInsets.symmetric(horizontal: 16),
                                decoration: BoxDecoration(
                                  color: _bgColor.withAlpha(120),
                                  borderRadius: BorderRadius.circular(16),
                                  border: Border.all(color: _borderColor),
                                ),
                                child: Row(
                                  mainAxisAlignment: MainAxisAlignment.spaceBetween,
                                  children: [
                                    Text(
                                      DateFormat('yyyy-MM-dd').format(_firstPaymentDate),
                                      style: const TextStyle(color: _textPrimary, fontSize: 15),
                                    ),
                                    const Icon(Icons.calendar_today_rounded, color: _accentColor, size: 20),
                                  ],
                                ),
                              ),
                            ),
                            const SizedBox(height: 16),

                            _buildLabel('Ajuste'),
                            InkWell(
                              onTap: () {
                                setState(() {
                                  _isAjusteDropdownOpen = !_isAjusteDropdownOpen;
                                });
                              },
                              child: Container(
                                height: 50,
                                padding: const EdgeInsets.symmetric(horizontal: 16),
                                decoration: BoxDecoration(
                                  color: _cardColor,
                                  borderRadius: BorderRadius.circular(16),
                                  border: Border.all(color: _borderColor),
                                ),
                                child: Row(
                                  mainAxisAlignment: MainAxisAlignment.spaceBetween,
                                  children: [
                                    Text(
                                      _adjustmentPosition == 'first' ? 'Primera cuota' : 'Última cuota',
                                      style: const TextStyle(color: _textPrimary, fontSize: 15),
                                    ),
                                    Icon(
                                      _isAjusteDropdownOpen ? Icons.keyboard_arrow_up_rounded : Icons.keyboard_arrow_down_rounded,
                                      color: _accentColor,
                                    ),
                                  ],
                                ),
                              ),
                            ),
                            if (_isAjusteDropdownOpen) ...[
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
                                  children: [
                                    // Opción 'first'
                                    InkWell(
                                      onTap: () {
                                        setState(() {
                                          _adjustmentPosition = 'first';
                                          _isAjusteDropdownOpen = false;
                                          _simulationResult = null;
                                        });
                                      },
                                      child: Container(
                                        padding: const EdgeInsets.symmetric(horizontal: 16, vertical: 14),
                                        decoration: BoxDecoration(
                                          color: _adjustmentPosition == 'first' ? _accentColor.withAlpha(20) : Colors.transparent,
                                          borderRadius: const BorderRadius.vertical(top: Radius.circular(16)),
                                        ),
                                        child: Row(
                                          mainAxisAlignment: MainAxisAlignment.spaceBetween,
                                          children: [
                                            Text(
                                              'Primera cuota',
                                              style: TextStyle(
                                                color: _adjustmentPosition == 'first' ? _accentColor : _textPrimary,
                                                fontWeight: _adjustmentPosition == 'first' ? FontWeight.bold : FontWeight.normal,
                                                fontSize: 14,
                                              ),
                                            ),
                                            if (_adjustmentPosition == 'first')
                                              const Icon(Icons.check_rounded, color: _accentColor, size: 18),
                                          ],
                                        ),
                                      ),
                                    ),
                                    const Divider(color: _borderColor, height: 1),
                                    // Opción 'last'
                                    InkWell(
                                      onTap: () {
                                        setState(() {
                                          _adjustmentPosition = 'last';
                                          _isAjusteDropdownOpen = false;
                                          _simulationResult = null;
                                        });
                                      },
                                      child: Container(
                                        padding: const EdgeInsets.symmetric(horizontal: 16, vertical: 14),
                                        decoration: BoxDecoration(
                                          color: _adjustmentPosition == 'last' ? _accentColor.withAlpha(20) : Colors.transparent,
                                          borderRadius: const BorderRadius.vertical(bottom: Radius.circular(16)),
                                        ),
                                        child: Row(
                                          mainAxisAlignment: MainAxisAlignment.spaceBetween,
                                          children: [
                                            Text(
                                              'Última cuota',
                                              style: TextStyle(
                                                color: _adjustmentPosition == 'last' ? _accentColor : _textPrimary,
                                                fontWeight: _adjustmentPosition == 'last' ? FontWeight.bold : FontWeight.normal,
                                                fontSize: 14,
                                              ),
                                            ),
                                            if (_adjustmentPosition == 'last')
                                              const Icon(Icons.check_rounded, color: _accentColor, size: 18),
                                          ],
                                        ),
                                      ),
                                    ),
                                  ],
                                ),
                              ),
                            ],
                          ],
                        ),
                      ),
                      const SizedBox(height: 24),

                      // --- FORMULARIO ACCIONES ---
                      Row(
                        children: [
                          Expanded(
                            child: SizedBox(
                              height: 50,
                              child: OutlinedButton(
                                onPressed: _isSimulating ? null : _simulateLoan,
                                style: OutlinedButton.styleFrom(
                                  side: const BorderSide(color: _accentColor, width: 2),
                                  shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(16)),
                                  foregroundColor: _accentColor,
                                ),
                                child: _isSimulating
                                    ? const SizedBox(
                                        width: 20,
                                        height: 20,
                                        child: CircularProgressIndicator(strokeWidth: 2, color: _accentColor),
                                      )
                                    : const Text('Ver simulación', style: TextStyle(fontWeight: FontWeight.bold)),
                              ),
                            ),
                          ),
                          const SizedBox(width: 16),
                          Expanded(
                            child: SizedBox(
                              height: 50,
                              child: ElevatedButton(
                                onPressed: _canCreate ? _createLoan : null,
                                style: ElevatedButton.styleFrom(
                                  backgroundColor: _accentColor,
                                  disabledBackgroundColor: _accentColor.withAlpha(80),
                                  foregroundColor: Colors.white,
                                  shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(16)),
                                ),
                                child: _isSubmitting
                                    ? const SizedBox(
                                        width: 20,
                                        height: 20,
                                        child: CircularProgressIndicator(strokeWidth: 2, color: Colors.white),
                                      )
                                    : const Text('Crear préstamo', style: TextStyle(fontWeight: FontWeight.bold)),
                              ),
                            ),
                          ),
                        ],
                      ),
                      const SizedBox(height: 24),

                      // --- PANEL DE SIMULACIÓN ---
                      if (_simulationError != null)
                        Container(
                          width: double.infinity,
                          padding: const EdgeInsets.all(16),
                          decoration: BoxDecoration(
                            color: Colors.redAccent.withAlpha(20),
                            borderRadius: BorderRadius.circular(16),
                            border: Border.all(color: Colors.redAccent.withAlpha(60)),
                          ),
                          child: Text(
                            _simulationError!,
                            style: const TextStyle(color: Colors.redAccent, fontSize: 14),
                          ),
                        )
                      else if (_simulationResult == null)
                        Container(
                          width: double.infinity,
                          padding: const EdgeInsets.all(24),
                          decoration: BoxDecoration(
                            color: _cardColor,
                            borderRadius: BorderRadius.circular(24),
                            border: Border.all(color: _borderColor),
                          ),
                          child: const Column(
                            children: [
                              Text(
                                'La simulación aparecerá aquí.',
                                style: TextStyle(color: _textPrimary, fontWeight: FontWeight.bold, fontSize: 15),
                              ),
                              SizedBox(height: 8),
                              Text(
                                'Completa los parámetros y presiona "Ver simulación".',
                                textAlign: TextAlign.center,
                                style: TextStyle(color: _textSecondary, fontSize: 13),
                              ),
                            ],
                          ),
                        )
                      else ...[
                        const Text(
                          'Detalles de Simulación',
                          style: TextStyle(fontSize: 16, fontWeight: FontWeight.bold, color: _accentColor),
                        ),
                        const SizedBox(height: 12),
                        Container(
                          padding: const EdgeInsets.all(20),
                          decoration: BoxDecoration(
                            color: _cardColor,
                            borderRadius: BorderRadius.circular(24),
                            border: Border.all(color: _borderColor),
                          ),
                          child: Column(
                            children: [
                              _buildMetricRow('Monto Principal:', 'S/ ${_simulationResult['principalAmount']?.toStringAsFixed(2)}'),
                              const Divider(color: _borderColor, height: 24),
                              _buildMetricRow('Interés Total:', 'S/ ${_simulationResult['interestAmount']?.toStringAsFixed(2)}'),
                              const Divider(color: _borderColor, height: 24),
                              _buildMetricRow('Monto Total a Pagar:', 'S/ ${_simulationResult['totalDue']?.toStringAsFixed(2)}'),
                              const Divider(color: _borderColor, height: 24),
                              _buildMetricRow('Monto de Cuota:', 'S/ ${_simulationResult['installmentBaseAmount']?.toStringAsFixed(2)}'),
                              const Divider(color: _borderColor, height: 24),
                              _buildMetricRow('Cantidad de Cuotas:', _simulationResult['totalInstallments']?.toString() ?? '0'),
                            ],
                          ),
                        ),
                        const SizedBox(height: 16),
                        const Text(
                          'Cronograma de Cuotas',
                          style: TextStyle(fontSize: 15, fontWeight: FontWeight.bold, color: _textPrimary),
                        ),
                        const SizedBox(height: 10),
                        ListView.builder(
                          shrinkWrap: true,
                          physics: const NeverScrollableScrollPhysics(),
                          itemCount: (_simulationResult['installments']?['items'] as List?)?.length ?? 0,
                          itemBuilder: (context, index) {
                            final inst = _simulationResult['installments']['items'][index];
                            return Container(
                              margin: const EdgeInsets.only(bottom: 10),
                              padding: const EdgeInsets.symmetric(horizontal: 16, vertical: 12),
                              decoration: BoxDecoration(
                                color: _cardColor,
                                borderRadius: BorderRadius.circular(16),
                                border: Border.all(color: _borderColor),
                              ),
                              child: Row(
                                mainAxisAlignment: MainAxisAlignment.spaceBetween,
                                children: [
                                  Text(
                                    'Cuota ${inst['installmentNumber']}',
                                    style: const TextStyle(color: _textPrimary, fontWeight: FontWeight.bold, fontSize: 14),
                                  ),
                                  Text(
                                    inst['dueDate'] ?? '',
                                    style: const TextStyle(color: _textSecondary, fontSize: 13),
                                  ),
                                  Text(
                                    'S/ ${inst['amount']?.toStringAsFixed(2)}',
                                    style: const TextStyle(color: _accentColor, fontWeight: FontWeight.bold, fontSize: 14),
                                  ),
                                ],
                              ),
                            );
                          },
                        ),
                      ],
                    ],
                  ),
                ),
              ),
      ),
    );
  }

  Widget _buildLabel(String text) {
    return Padding(
      padding: const EdgeInsets.only(bottom: 8.0, left: 4),
      child: Text(
        text,
        style: const TextStyle(color: _textSecondary, fontSize: 13, fontWeight: FontWeight.bold),
      ),
    );
  }


  Widget _buildMetricRow(String label, String value) {
    return Row(
      mainAxisAlignment: MainAxisAlignment.spaceBetween,
      children: [
        Text(label, style: const TextStyle(color: _textSecondary, fontSize: 14)),
        Text(value, style: const TextStyle(color: _textPrimary, fontWeight: FontWeight.bold, fontSize: 15)),
      ],
    );
  }
}
