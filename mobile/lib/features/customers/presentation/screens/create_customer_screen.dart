// features/customers/presentation/screens/create_customer_screen.dart
import 'dart:convert';
import 'package:flutter/material.dart';
import 'package:flutter/services.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:http/http.dart' as http;
import '../../../../core/config/app_config.dart';
import '../../../../core/storage/secure_storage_service.dart';
import 'location_picker_screen.dart';
import '../../../../core/theme/app_colors.dart';

class CreateCustomerScreen extends ConsumerStatefulWidget {
  const CreateCustomerScreen({super.key});

  @override
  ConsumerState<CreateCustomerScreen> createState() =>
      _CreateCustomerScreenState();
}

class _CreateCustomerScreenState extends ConsumerState<CreateCustomerScreen> {
  final _formKey = GlobalKey<FormState>();
  final _nameController = TextEditingController();
  final _phoneController = TextEditingController();
  final _businessNameController = TextEditingController();
  final _nationalIdController = TextEditingController();

  double? _confirmedLatitude;
  double? _confirmedLongitude;
  String? _confirmedAddress;
  bool _hasConfirmedLocation = false;
  bool _isSubmitting = false;

  static const Color _bgColor = AppColors.bgColor;
  static const Color _cardColor = AppColors.cardColor;
  static const Color _borderColor = AppColors.borderColor;
  static const Color _accentColor = AppColors.accentColor;
  static const Color _textPrimary = AppColors.textPrimary;
  static const Color _textSecondary = AppColors.textSecondary;

  @override
  void dispose() {
    _nameController.dispose();
    _phoneController.dispose();
    _businessNameController.dispose();
    _nationalIdController.dispose();
    super.dispose();
  }

  Future<void> _openLocationPicker() async {
    final result = await Navigator.of(context).push<LocationPickerResult>(
      MaterialPageRoute(
        builder:
            (context) => LocationPickerScreen(
              initialLatitude: _confirmedLatitude,
              initialLongitude: _confirmedLongitude,
              initialAddress: _confirmedAddress,
            ),
      ),
    );

    if (result != null) {
      setState(() {
        _confirmedLatitude = result.latitude;
        _confirmedLongitude = result.longitude;
        _confirmedAddress = result.address;
        _hasConfirmedLocation = true;
      });
    }
  }

  Future<void> _submitForm() async {
    if (!_formKey.currentState!.validate()) return;
    if (!_hasConfirmedLocation ||
        _confirmedLatitude == null ||
        _confirmedLongitude == null) {
      ScaffoldMessenger.of(context).showSnackBar(
        const SnackBar(
          content: Text(
            'Es obligatorio contar con ubicación GPS para registrar un cliente.',
          ),
          backgroundColor: Colors.redAccent,
        ),
      );
      return;
    }

    setState(() => _isSubmitting = true);

    try {
      final secureStorage = ref.read(secureStorageProvider);
      final token = await secureStorage.getAccessToken();

      final response = await http
          .post(
            Uri.parse('${AppConfig.apiUrl}/api/v1/tenant/customers'),
            headers: {
              'Content-Type': 'application/json',
              'Authorization': 'Bearer $token',
            },
            body: jsonEncode({
              'name': _nameController.text.trim(),
              'phoneNumber': _phoneController.text.trim(),
              'businessName':
                  _businessNameController.text.trim().isNotEmpty
                      ? _businessNameController.text.trim()
                      : null,
              'nationalId': _nationalIdController.text.trim(),
              'latitude': _confirmedLatitude,
              'longitude': _confirmedLongitude,
            }),
          )
          .timeout(const Duration(seconds: 15));

      if (response.statusCode == 201) {
        if (mounted) {
          ScaffoldMessenger.of(context).showSnackBar(
            const SnackBar(
              content: Text('Cliente registrado con éxito'),
              backgroundColor: _accentColor,
              behavior: SnackBarBehavior.floating,
            ),
          );
          Navigator.of(context).pop();
        }
      } else {
        final errorData = jsonDecode(response.body);
        final message = errorData['message'] ?? 'Error al registrar cliente';
        _showErrorSnackBar(message);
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

  @override
  Widget build(BuildContext context) {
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
          'Nuevo Cliente',
          style: TextStyle(
            color: _textPrimary,
            fontWeight: FontWeight.bold,
            fontSize: 20,
          ),
        ),
        centerTitle: true,
      ),
      body: SafeArea(
        child: SingleChildScrollView(
          padding: const EdgeInsets.all(24.0),
          child: Form(
            key: _formKey,
            child: Column(
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                // Card de formulario principal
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
                        'Datos Personales',
                        style: TextStyle(
                          fontSize: 16,
                          fontWeight: FontWeight.bold,
                          color: _accentColor,
                        ),
                      ),
                      const SizedBox(height: 20),

                      // Campo Nombre
                      _buildTextField(
                        controller: _nameController,
                        label: 'Nombre Completo',
                        icon: Icons.person_outline_rounded,
                        validator:
                            (value) =>
                                value == null || value.trim().isEmpty
                                    ? 'El nombre es obligatorio'
                                    : null,
                      ),
                      const SizedBox(height: 16),

                      // Campo Documento / Cédula (Solo 8 dígitos)
                      _buildTextField(
                        controller: _nationalIdController,
                        label: 'Documento Nacional / Cédula',
                        icon: Icons.badge_outlined,
                        keyboardType: TextInputType.number,
                        inputFormatters: [
                          FilteringTextInputFormatter.digitsOnly,
                          LengthLimitingTextInputFormatter(8),
                        ],
                        validator: (value) {
                          if (value == null || value.trim().isEmpty) {
                            return 'El documento es obligatorio';
                          }
                          if (value.length != 8) {
                            return 'El documento debe tener exactamente 8 dígitos';
                          }
                          return null;
                        },
                      ),
                      const SizedBox(height: 16),

                      // Campo Teléfono (Comienza con 9, solo 9 dígitos)
                      _buildTextField(
                        controller: _phoneController,
                        label: 'Número de Teléfono',
                        icon: Icons.phone_outlined,
                        keyboardType: TextInputType.phone,
                        inputFormatters: [
                          FilteringTextInputFormatter.digitsOnly,
                          LengthLimitingTextInputFormatter(9),
                        ],
                        validator: (value) {
                          if (value == null || value.trim().isEmpty) {
                            return 'El teléfono es obligatorio';
                          }
                          if (!value.startsWith('9') || value.length != 9) {
                            return 'El teléfono debe comenzar con 9 y tener 9 dígitos';
                          }
                          return null;
                        },
                      ),
                      const SizedBox(height: 16),

                      // Campo Negocio
                      _buildTextField(
                        controller: _businessNameController,
                        label: 'Nombre del Negocio (Opcional)',
                        icon: Icons.storefront_outlined,
                      ),
                    ],
                  ),
                ),
                const SizedBox(height: 24),

                // Card de Ubicación GPS (Compacta/Dinámica)
                Container(
                  width: double.infinity,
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
                        'Geolocalización (Obligatorio)',
                        style: TextStyle(
                          fontSize: 16,
                          fontWeight: FontWeight.bold,
                          color: _accentColor,
                        ),
                      ),
                      const SizedBox(height: 16),

                      if (!_hasConfirmedLocation) ...[
                        const Text(
                          'Ubicación no seleccionada',
                          style: TextStyle(
                            color: _textSecondary,
                            fontSize: 14,
                            fontStyle: FontStyle.italic,
                          ),
                        ),
                        const SizedBox(height: 16),
                        SizedBox(
                          width: double.infinity,
                          height: 48,
                          child: OutlinedButton.icon(
                            onPressed: _openLocationPicker,
                            icon: const Icon(
                              Icons.map_outlined,
                              color: _accentColor,
                              size: 18,
                            ),
                            label: const Text('Seleccionar ubicación'),
                            style: OutlinedButton.styleFrom(
                              side: const BorderSide(color: _borderColor),
                              shape: RoundedRectangleBorder(
                                borderRadius: BorderRadius.circular(12),
                              ),
                              foregroundColor: _textPrimary,
                            ),
                          ),
                        ),
                      ] else ...[
                        const Text(
                          'Dirección confirmada',
                          style: TextStyle(
                            color: _textSecondary,
                            fontSize: 12,
                            fontWeight: FontWeight.bold,
                          ),
                        ),
                        const SizedBox(height: 6),
                        Text(
                          _confirmedAddress ?? '',
                          style: const TextStyle(
                            color: _textPrimary,
                            fontSize: 14,
                            fontWeight: FontWeight.w600,
                            height: 1.4,
                          ),
                        ),
                        const SizedBox(height: 12),
                        // Row(
                        //   children: [
                        //     Expanded(
                        //       child: Text(
                        //         'Latitud: ${_confirmedLatitude?.toStringAsFixed(6)}',
                        //         style: const TextStyle(color: _textSecondary, fontSize: 13),
                        //       ),
                        //     ),
                        //     Expanded(
                        //       child: Text(
                        //         'Longitud: ${_confirmedLongitude?.toStringAsFixed(6)}',
                        //         style: const TextStyle(color: _textSecondary, fontSize: 13),
                        //       ),
                        //     ),
                        //   ],
                        // ),
                        const SizedBox(height: 20),
                        SizedBox(
                          width: double.infinity,
                          height: 48,
                          child: OutlinedButton.icon(
                            onPressed: _openLocationPicker,
                            icon: const Icon(
                              Icons.edit_location_alt_outlined,
                              color: _accentColor,
                              size: 18,
                            ),
                            label: const Text('Cambiar ubicación'),
                            style: OutlinedButton.styleFrom(
                              side: const BorderSide(color: _borderColor),
                              shape: RoundedRectangleBorder(
                                borderRadius: BorderRadius.circular(12),
                              ),
                              foregroundColor: _textPrimary,
                            ),
                          ),
                        ),
                      ],
                    ],
                  ),
                ),
                const SizedBox(height: 40),

                // Botón registrar
                SizedBox(
                  width: double.infinity,
                  height: 56,
                  child: ElevatedButton(
                    onPressed:
                        _isSubmitting || !_hasConfirmedLocation
                            ? null
                            : _submitForm,
                    style: ElevatedButton.styleFrom(
                      backgroundColor: _accentColor,
                      disabledBackgroundColor: _accentColor.withAlpha(80),
                      foregroundColor: Colors.white,
                      shape: RoundedRectangleBorder(
                        borderRadius: BorderRadius.circular(16.0),
                      ),
                      elevation: 4,
                      shadowColor: _accentColor.withAlpha(80),
                    ),
                    child:
                        _isSubmitting
                            ? const CircularProgressIndicator(
                              color: Colors.white,
                            )
                            : const Text(
                              'Registrar Cliente',
                              style: TextStyle(
                                fontSize: 16,
                                fontWeight: FontWeight.bold,
                              ),
                            ),
                  ),
                ),
              ],
            ),
          ),
        ),
      ),
    );
  }

  Widget _buildTextField({
    required TextEditingController controller,
    required String label,
    required IconData icon,
    TextInputType keyboardType = TextInputType.text,
    List<TextInputFormatter>? inputFormatters,
    String? Function(String?)? validator,
  }) {
    return TextFormField(
      inputFormatters: inputFormatters,
      controller: controller,
      keyboardType: keyboardType,
      validator: validator,
      style: const TextStyle(color: _textPrimary, fontSize: 15),
      decoration: InputDecoration(
        labelText: label,
        labelStyle: const TextStyle(color: _textSecondary, fontSize: 14),
        prefixIcon: Icon(icon, color: _accentColor, size: 20),
        enabledBorder: OutlineInputBorder(
          borderRadius: BorderRadius.circular(16),
          borderSide: const BorderSide(color: _borderColor),
        ),
        focusedBorder: OutlineInputBorder(
          borderRadius: BorderRadius.circular(16),
          borderSide: const BorderSide(color: _accentColor),
        ),
        errorBorder: OutlineInputBorder(
          borderRadius: BorderRadius.circular(16),
          borderSide: const BorderSide(color: Colors.redAccent),
        ),
        focusedErrorBorder: OutlineInputBorder(
          borderRadius: BorderRadius.circular(16),
          borderSide: const BorderSide(color: Colors.redAccent),
        ),
        filled: true,
        fillColor: _bgColor.withAlpha(120),
      ),
    );
  }
}
