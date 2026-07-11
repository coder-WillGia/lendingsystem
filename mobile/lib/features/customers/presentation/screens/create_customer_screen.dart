// features/customers/presentation/screens/create_customer_screen.dart
import 'dart:convert';
import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:geolocator/geolocator.dart';
import 'package:http/http.dart' as http;
import '../../../../core/config/app_config.dart';
import '../../../../core/storage/secure_storage_service.dart';

class CreateCustomerScreen extends ConsumerStatefulWidget {
  const CreateCustomerScreen({super.key});

  @override
  ConsumerState<CreateCustomerScreen> createState() => _CreateCustomerScreenState();
}

class _CreateCustomerScreenState extends ConsumerState<CreateCustomerScreen> {
  final _formKey = GlobalKey<FormState>();
  final _nameController = TextEditingController();
  final _phoneController = TextEditingController();
  final _businessNameController = TextEditingController();
  final _nationalIdController = TextEditingController();

  double? _latitude;
  double? _longitude;
  bool _isLoadingGps = false;
  bool _isSubmitting = false;
  String? _gpsError;

  static const Color _bgColor = Color(0xFF0F172A);
  static const Color _cardColor = Color(0xFF1E293B);
  static const Color _borderColor = Color(0xFF334155);
  static const Color _accentColor = Color(0xFF10B981);
  static const Color _textPrimary = Colors.white;
  static const Color _textSecondary = Color(0xFF94A3B8);

  @override
  void initState() {
    super.initState();
    _fetchGpsLocation();
  }

  @override
  void dispose() {
    _nameController.dispose();
    _phoneController.dispose();
    _businessNameController.dispose();
    _nationalIdController.dispose();
    super.dispose();
  }

  Future<void> _fetchGpsLocation() async {
    setState(() {
      _isLoadingGps = true;
      _gpsError = null;
    });

    try {
      bool serviceEnabled = await Geolocator.isLocationServiceEnabled();
      if (!serviceEnabled) {
        setState(() {
          _gpsError = 'Servicio de GPS desactivado.';
          _isLoadingGps = false;
        });
        return;
      }

      LocationPermission permission = await Geolocator.checkPermission();
      if (permission == LocationPermission.denied) {
        permission = await Geolocator.requestPermission();
        if (permission == LocationPermission.denied) {
          setState(() {
            _gpsError = 'Permiso de ubicación denegado.';
            _isLoadingGps = false;
          });
          return;
        }
      }

      if (permission == LocationPermission.deniedForever) {
        setState(() {
          _gpsError = 'Permiso denegado permanentemente.';
          _isLoadingGps = false;
        });
        return;
      }

      Position position = await Geolocator.getCurrentPosition(
        locationSettings: const LocationSettings(
          accuracy: LocationAccuracy.high,
        ),
      );

      setState(() {
        _latitude = position.latitude;
        _longitude = position.longitude;
        _isLoadingGps = false;
      });
    } catch (e) {
      setState(() {
        _gpsError = 'Error al obtener GPS: ${e.toString()}';
        _isLoadingGps = false;
      });
    }
  }

  Future<void> _submitForm() async {
    if (!_formKey.currentState!.validate()) return;
    if (_latitude == null || _longitude == null) {
      ScaffoldMessenger.of(context).showSnackBar(
        const SnackBar(
          content: Text('Es obligatorio contar con ubicación GPS para registrar un cliente.'),
          backgroundColor: Colors.redAccent,
        ),
      );
      return;
    }

    setState(() => _isSubmitting = true);

    try {
      final secureStorage = ref.read(secureStorageProvider);
      final token = await secureStorage.getAccessToken();

      final response = await http.post(
        Uri.parse('${AppConfig.apiUrl}/api/v1/tenant/customers'),
        headers: {
          'Content-Type': 'application/json',
          'Authorization': 'Bearer $token',
        },
        body: jsonEncode({
          'name': _nameController.text.trim(),
          'phoneNumber': _phoneController.text.trim(),
          'businessName': _businessNameController.text.trim().isNotEmpty 
              ? _businessNameController.text.trim() 
              : null,
          'nationalId': _nationalIdController.text.trim(),
          'latitude': _latitude,
          'longitude': _longitude,
        }),
      ).timeout(const Duration(seconds: 15));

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
          icon: const Icon(Icons.arrow_back_ios_new_rounded, color: _textPrimary),
          onPressed: () => Navigator.of(context).pop(),
        ),
        title: const Text(
          'Nuevo Cliente',
          style: TextStyle(color: _textPrimary, fontWeight: FontWeight.bold, fontSize: 20),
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
                        validator: (value) => value == null || value.trim().isEmpty 
                            ? 'El nombre es obligatorio' 
                            : null,
                      ),
                      const SizedBox(height: 16),

                      // Campo Documento / Cédula
                      _buildTextField(
                        controller: _nationalIdController,
                        label: 'Documento Nacional / Cédula',
                        icon: Icons.badge_outlined,
                        validator: (value) => value == null || value.trim().isEmpty 
                            ? 'El documento es obligatorio' 
                            : null,
                      ),
                      const SizedBox(height: 16),

                      // Campo Teléfono
                      _buildTextField(
                        controller: _phoneController,
                        label: 'Número de Teléfono',
                        icon: Icons.phone_outlined,
                        keyboardType: TextInputType.phone,
                        validator: (value) => value == null || value.trim().isEmpty 
                            ? 'El teléfono es obligatorio' 
                            : null,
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

                // Card de Ubicación GPS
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
                      Row(
                        mainAxisAlignment: MainAxisAlignment.spaceBetween,
                        children: [
                          const Text(
                            'Geolocalización (Obligatorio)',
                            style: TextStyle(
                              fontSize: 16,
                              fontWeight: FontWeight.bold,
                              color: _accentColor,
                            ),
                          ),
                          if (_isLoadingGps)
                            const SizedBox(
                              width: 18,
                              height: 18,
                              child: CircularProgressIndicator(
                                strokeWidth: 2,
                                color: _accentColor,
                              ),
                            )
                          else
                            IconButton(
                              constraints: const BoxConstraints(),
                              padding: EdgeInsets.zero,
                              icon: const Icon(Icons.refresh_rounded, color: _accentColor, size: 20),
                              onPressed: _fetchGpsLocation,
                            ),
                        ],
                      ),
                      const SizedBox(height: 16),

                      if (_gpsError != null)
                        Text(
                          _gpsError!,
                          style: const TextStyle(color: Colors.redAccent, fontSize: 14),
                        )
                      else if (_latitude != null && _longitude != null)
                        Column(
                          children: [
                            _buildLocationRow(Icons.location_on_outlined, 'Latitud', _latitude!.toStringAsFixed(6)),
                            const SizedBox(height: 10),
                            _buildLocationRow(Icons.location_on_outlined, 'Longitud', _longitude!.toStringAsFixed(6)),
                          ],
                        )
                      else
                        const Text(
                          'Obteniendo ubicación del GPS...',
                          style: TextStyle(color: _textSecondary, fontSize: 14),
                        ),
                    ],
                  ),
                ),
                const SizedBox(height: 40),

                // Botón registrar
                SizedBox(
                  width: double.infinity,
                  height: 56,
                  child: ElevatedButton(
                    onPressed: _isSubmitting || _isLoadingGps ? null : _submitForm,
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
                    child: _isSubmitting
                        ? const CircularProgressIndicator(color: Colors.white)
                        : const Text(
                            'Registrar Cliente',
                            style: TextStyle(fontSize: 16, fontWeight: FontWeight.bold),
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
    String? Function(String?)? validator,
  }) {
    return TextFormField(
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

  Widget _buildLocationRow(IconData icon, String label, String value) {
    return Row(
      children: [
        Icon(icon, color: _textSecondary, size: 18),
        const SizedBox(width: 12),
        Text(
          '$label: ',
          style: const TextStyle(color: _textSecondary, fontWeight: FontWeight.bold, fontSize: 14),
        ),
        Text(
          value,
          style: const TextStyle(color: _textPrimary, fontWeight: FontWeight.w500, fontSize: 14),
        ),
      ],
    );
  }
}
