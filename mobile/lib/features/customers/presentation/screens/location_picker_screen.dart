// features/customers/presentation/screens/location_picker_screen.dart
import 'dart:async';
import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:geolocator/geolocator.dart';
import 'package:maplibre_gl/maplibre_gl.dart';
import '../../../../core/storage/secure_storage_service.dart';
import '../../data/reverse_geocoding_api_client.dart';
import '../../services/location_permission_service.dart';
import '../../../../core/theme/app_colors.dart';

class LocationPickerResult {
  final double latitude;
  final double longitude;
  final String address;

  LocationPickerResult({
    required this.latitude,
    required this.longitude,
    required this.address,
  });
}

class LocationPickerScreen extends ConsumerStatefulWidget {
  final double? initialLatitude;
  final double? initialLongitude;
  final String? initialAddress;

  const LocationPickerScreen({
    super.key,
    this.initialLatitude,
    this.initialLongitude,
    this.initialAddress,
  });

  @override
  ConsumerState<LocationPickerScreen> createState() =>
      _LocationPickerScreenState();
}

class _LocationPickerScreenState extends ConsumerState<LocationPickerScreen> {
  MapLibreMapController? _mapController;

  // Coordenadas temporales durante la navegación del mapa
  double _tempLat = -12.046374; // Default: Lima Centro
  double _tempLng = -77.042793;
  String _tempAddress = '';

  bool _isResolvingAddress = false;
  String? _locationResolutionError;
  bool _isLoadingGps = false;
  String? _gpsStatusMessage;

  final _searchController = TextEditingController();
  final _searchFocusNode = FocusNode();
  bool _isSearchingAddress = false;
  bool _isSearchMode = false;

  Timer? _debounceTimer;
  int _requestCounter = 0;
  Widget? _mapWidget;
  bool _skipNextCameraIdleFetch = false;
  double? _lastResolvedLat;
  double? _lastResolvedLng;

  static const Duration _addressDebounce = Duration(milliseconds: 350);
  static const double _minimumCoordinateDelta = 0.00005;

  static const Color _bgColor = AppColors.bgColor;
  static const Color _cardColor = AppColors.cardColor;
  static const Color _borderColor = AppColors.borderColor;
  static const Color _accentColor = AppColors.accentColor;
  static const Color _textPrimary = AppColors.textPrimary;
  static const Color _textSecondary = AppColors.textSecondary;

  @override
  void initState() {
    super.initState();

    if (widget.initialLatitude != null && widget.initialLongitude != null) {
      _tempLat = widget.initialLatitude!;
      _tempLng = widget.initialLongitude!;
      _tempAddress = widget.initialAddress ?? '';
    } else {
      // Si no hay ubicación confirmada previa, intentamos obtener GPS del dispositivo al iniciar
      WidgetsBinding.instance.addPostFrameCallback((_) {
        _goToCurrentLocation(autoFetchAddress: true);
      });
    }
  }

  @override
  void dispose() {
    _debounceTimer?.cancel();
    _searchController.dispose();
    _searchFocusNode.dispose();
    super.dispose();
  }

  Future<void> _goToCurrentLocation({bool autoFetchAddress = true}) async {
    setState(() {
      _isLoadingGps = true;
      _gpsStatusMessage = null;
    });

    try {
      final hasService =
          await LocationPermissionService.isLocationServiceEnabled();
      if (!hasService) {
        setState(() {
          _gpsStatusMessage =
              'El GPS está desactivado. Actívalo en tu dispositivo.';
          _isLoadingGps = false;
        });
        return;
      }

      var permission = await LocationPermissionService.checkPermission();
      if (permission == LocationPermission.denied) {
        permission = await LocationPermissionService.requestPermission();
        if (permission == LocationPermission.denied) {
          setState(() {
            _gpsStatusMessage = 'Permiso de ubicación denegado por el usuario.';
            _isLoadingGps = false;
          });
          return;
        }
      }

      if (permission == LocationPermission.deniedForever) {
        setState(() {
          _gpsStatusMessage =
              'Permiso denegado permanentemente. Actívalo en ajustes.';
          _isLoadingGps = false;
        });
        return;
      }

      final position = await Geolocator.getCurrentPosition(
        locationSettings: const LocationSettings(
          accuracy: LocationAccuracy.high,
        ),
      );

      setState(() {
        _tempLat = position.latitude;
        _tempLng = position.longitude;
        _isLoadingGps = false;
      });

      // Mover cámara
      _skipNextCameraIdleFetch = autoFetchAddress;
      _mapController?.animateCamera(
        CameraUpdate.newCameraPosition(
          CameraPosition(target: LatLng(_tempLat, _tempLng), zoom: 15.0),
        ),
      );

      if (autoFetchAddress) {
        _fetchAddressImmediate();
      }
    } catch (e) {
      setState(() {
        _gpsStatusMessage = 'Error al obtener ubicación: ${e.toString()}';
        _isLoadingGps = false;
      });
    }
  }

  void _enterSearchMode() {
    _debounceTimer?.cancel();
    setState(() {
      _isSearchMode = true;
      _locationResolutionError = null;
      _gpsStatusMessage = null;
      _mapWidget = null;
      _mapController = null;
    });

    WidgetsBinding.instance.addPostFrameCallback((_) {
      if (mounted) {
        _searchFocusNode.requestFocus();
      }
    });
  }

  void _exitSearchMode() {
    _searchFocusNode.unfocus();
    setState(() {
      _isSearchMode = false;
      _mapWidget = null;
      _mapController = null;
    });
  }

  void _onCameraMove(CameraPosition position) {
    _tempLat = position.target.latitude;
    _tempLng = position.target.longitude;
  }

  void _onCameraIdle() {
    if (_skipNextCameraIdleFetch) {
      _skipNextCameraIdleFetch = false;
      return;
    }

    final position = _mapController?.cameraPosition;
    if (position != null) {
      setState(() {
        _tempLat = position.target.latitude;
        _tempLng = position.target.longitude;
      });

      if (_shouldResolveCurrentPosition()) {
        _fetchAddressDebounced();
      }
    }
  }

  void _fetchAddressDebounced() {
    _debounceTimer?.cancel();
    _debounceTimer = Timer(_addressDebounce, () {
      _fetchAddress();
    });
  }

  void _fetchAddressImmediate() {
    _debounceTimer?.cancel();
    _fetchAddress();
  }

  Future<void> _fetchAddress() async {
    final currentRequestId = ++_requestCounter;

    setState(() {
      _isResolvingAddress = true;
      _locationResolutionError = null;
    });

    try {
      final secureStorage = ref.read(secureStorageProvider);
      final token = await secureStorage.getAccessToken();

      final client = ReverseGeocodingApiClient();
      final address = await client.getAddressPreview(
        latitude: _tempLat,
        longitude: _tempLng,
        accessToken: token ?? '',
      );

      if (currentRequestId == _requestCounter) {
        setState(() {
          _tempAddress = address;
          _isResolvingAddress = false;
        });
        _lastResolvedLat = _tempLat;
        _lastResolvedLng = _tempLng;
      }
    } catch (e) {
      if (currentRequestId == _requestCounter) {
        setState(() {
          _tempAddress = '';
          _locationResolutionError = 'No se pudo identificar la dirección.';
          _isResolvingAddress = false;
        });
      }
    }
  }

  bool _shouldResolveCurrentPosition() {
    if (_isSearchingAddress) {
      return false;
    }

    if (_lastResolvedLat == null || _lastResolvedLng == null) {
      return true;
    }

    final latDelta = (_tempLat - _lastResolvedLat!).abs();
    final lngDelta = (_tempLng - _lastResolvedLng!).abs();
    return latDelta > _minimumCoordinateDelta ||
        lngDelta > _minimumCoordinateDelta;
  }

  void _confirmSelection() {
    if (_isResolvingAddress ||
        _tempAddress.isEmpty ||
        _locationResolutionError != null) {
      return;
    }

    Navigator.of(context).pop(
      LocationPickerResult(
        latitude: _tempLat,
        longitude: _tempLng,
        address: _tempAddress,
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
          onPressed: () => Navigator.of(context).pop(), // Cancelar sin guardar
        ),
        title: const Text(
          'Seleccionar ubicación',
          style: TextStyle(
            color: _textPrimary,
            fontWeight: FontWeight.bold,
            fontSize: 18,
          ),
        ),
        centerTitle: true,
      ),
      body: SafeArea(
        child: LayoutBuilder(
          builder: (context, constraints) {
            final orientation = MediaQuery.of(context).orientation;
            final useWideLayout =
                constraints.maxWidth >= 720 &&
                orientation == Orientation.landscape;

            if (_isSearchMode) {
              return _buildSearchModeLayout(isWide: useWideLayout);
            }

            // Solo usamos panel lateral en pantallas realmente anchas.
            // En móvil mantenemos layout vertical para que el teclado no rompa el foco.
            if (useWideLayout) {
              return Row(
                children: [
                  Expanded(
                    flex: 7, // 70% mapa
                    child: Stack(children: [_buildMap(), _buildMapOverlays()]),
                  ),
                  Container(width: 1, color: _borderColor),
                  SizedBox(
                    width: constraints.maxWidth * 0.3, // 30% panel lateral
                    child: _buildRightPanel(),
                  ),
                ],
              );
            } else {
              // Vista vertical (móvil estándar)
              return Column(
                children: [
                  Expanded(
                    child: Stack(children: [_buildMap(), _buildMapOverlays()]),
                  ),
                  _buildBottomPanel(),
                ],
              );
            }
          },
        ),
      ),
    );
  }

  Widget _buildSearchModeLayout({required bool isWide}) {
    final content = Container(
      color: _bgColor,
      padding: EdgeInsets.all(isWide ? 28.0 : 24.0),
      child: Center(
        child: ConstrainedBox(
          constraints: BoxConstraints(maxWidth: isWide ? 560 : 640),
          child: Container(
            width: double.infinity,
            padding: const EdgeInsets.all(24.0),
            decoration: BoxDecoration(
              color: _cardColor,
              borderRadius: BorderRadius.circular(24),
              border: Border.all(color: _borderColor),
            ),
            child: Column(
              mainAxisSize: MainAxisSize.min,
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                const Text(
                  'Buscar dirección',
                  style: TextStyle(
                    color: _textPrimary,
                    fontSize: 20,
                    fontWeight: FontWeight.bold,
                  ),
                ),
                const SizedBox(height: 8),
                const Text(
                  'Escribe la dirección y presiona buscar. El mapa volverá a mostrarse cuando encontremos una ubicación.',
                  style: TextStyle(
                    color: _textSecondary,
                    fontSize: 14,
                    height: 1.4,
                  ),
                ),
                const SizedBox(height: 20),
                _buildSearchField(searchMode: true),
                if (_locationResolutionError != null) ...[
                  const SizedBox(height: 12),
                  Text(
                    _locationResolutionError!,
                    style: const TextStyle(
                      color: Colors.redAccent,
                      fontSize: 14,
                      fontWeight: FontWeight.w500,
                    ),
                  ),
                ],
                const SizedBox(height: 16),
                Row(
                  children: [
                    Expanded(
                      child: OutlinedButton(
                        onPressed: _isSearchingAddress ? null : _exitSearchMode,
                        style: OutlinedButton.styleFrom(
                          foregroundColor: _textSecondary,
                          side: const BorderSide(color: _borderColor),
                          minimumSize: const Size.fromHeight(48),
                          shape: RoundedRectangleBorder(
                            borderRadius: BorderRadius.circular(12),
                          ),
                        ),
                        child: const Text('Cancelar'),
                      ),
                    ),
                    const SizedBox(width: 12),
                    Expanded(
                      child: ElevatedButton(
                        onPressed:
                            _isSearchingAddress ? null : _performAddressSearch,
                        style: ElevatedButton.styleFrom(
                          backgroundColor: _accentColor,
                          foregroundColor: Colors.white,
                          minimumSize: const Size.fromHeight(48),
                          shape: RoundedRectangleBorder(
                            borderRadius: BorderRadius.circular(12),
                          ),
                          elevation: 0,
                        ),
                        child:
                            _isSearchingAddress
                                ? const SizedBox(
                                  width: 18,
                                  height: 18,
                                  child: CircularProgressIndicator(
                                    strokeWidth: 2,
                                    color: Colors.white,
                                  ),
                                )
                                : const Text(
                                  'Buscar',
                                  style: TextStyle(fontWeight: FontWeight.bold),
                                ),
                      ),
                    ),
                  ],
                ),
              ],
            ),
          ),
        ),
      ),
    );

    return isWide ? Row(children: [Expanded(child: content)]) : content;
  }

  Widget _buildMap() {
    _mapWidget ??= MapLibreMap(
      key: const ValueKey('location_picker_map_libre'),
      initialCameraPosition: CameraPosition(
        target: LatLng(_tempLat, _tempLng),
        zoom: 15.0,
      ),
      styleString:
          'https://tiles.basemaps.cartocdn.com/gl/dark-matter-gl-style/style.json',
      trackCameraPosition: true,
      onMapCreated: (controller) {
        _mapController = controller;
      },
      onCameraMove: _onCameraMove,
      onCameraIdle: _onCameraIdle,
      onMapClick: (point, latlng) {
        _mapController?.animateCamera(CameraUpdate.newLatLng(latlng));
      },
    );
    return _mapWidget!;
  }

  Widget _buildMapOverlays() {
    return Stack(
      children: [
        // Marcador (Pin) Estacionario en el centro geométrico de la pantalla del mapa
        Center(
          child: Container(
            margin: const EdgeInsets.only(
              bottom: 38,
            ), // Ajuste por la base del pin
            child: const Icon(
              Icons.location_on_rounded,
              color: _accentColor,
              size: 46,
            ),
          ),
        ),

        // Botón "Usar mi ubicación actual" flotando sobre el mapa
        Positioned(
          right: 16,
          bottom: 16,
          child: FloatingActionButton(
            heroTag: 'gps_fab',
            backgroundColor: _cardColor,
            foregroundColor: _accentColor,
            elevation: 4,
            mini: true,
            shape: RoundedRectangleBorder(
              borderRadius: BorderRadius.circular(12),
              side: const BorderSide(color: _borderColor),
            ),
            onPressed:
                _isLoadingGps
                    ? null
                    : () => _goToCurrentLocation(autoFetchAddress: true),
            child:
                _isLoadingGps
                    ? const SizedBox(
                      width: 18,
                      height: 18,
                      child: CircularProgressIndicator(
                        strokeWidth: 2,
                        color: _accentColor,
                      ),
                    )
                    : const Icon(Icons.my_location_rounded, size: 20),
          ),
        ),

        // Banner informativo en caso de fallos del GPS
        if (_gpsStatusMessage != null)
          Positioned(
            left: 16,
            right: 16,
            top: 16,
            child: Container(
              padding: const EdgeInsets.symmetric(horizontal: 16, vertical: 12),
              decoration: BoxDecoration(
                color: Colors.redAccent.withAlpha(220),
                borderRadius: BorderRadius.circular(12),
              ),
              child: Row(
                children: [
                  const Icon(
                    Icons.warning_amber_rounded,
                    color: Colors.white,
                    size: 20,
                  ),
                  const SizedBox(width: 12),
                  Expanded(
                    child: Text(
                      _gpsStatusMessage!,
                      style: const TextStyle(
                        color: Colors.white,
                        fontSize: 13,
                        fontWeight: FontWeight.w500,
                      ),
                    ),
                  ),
                  IconButton(
                    icon: const Icon(
                      Icons.close,
                      color: Colors.white,
                      size: 18,
                    ),
                    padding: EdgeInsets.zero,
                    constraints: const BoxConstraints(),
                    onPressed: () => setState(() => _gpsStatusMessage = null),
                  ),
                ],
              ),
            ),
          ),
      ],
    );
  }

  // Panel lateral para tablets/horizontal
  Widget _buildRightPanel() {
    return Container(
      color: _bgColor,
      padding: const EdgeInsets.all(24.0),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          _buildSearchField(),
          const Text(
            'Dirección detectada',
            style: TextStyle(
              color: _textSecondary,
              fontSize: 13,
              fontWeight: FontWeight.bold,
            ),
          ),
          const SizedBox(height: 12),
          Expanded(child: SingleChildScrollView(child: _buildAddressContent())),
          const SizedBox(height: 24),
          _buildActionButtons(isWide: true),
        ],
      ),
    );
  }

  // Panel inferior para vertical en móviles
  Widget _buildBottomPanel() {
    return Container(
      width: double.infinity,
      padding: const EdgeInsets.all(24.0),
      decoration: const BoxDecoration(
        color: _cardColor,
        borderRadius: BorderRadius.only(
          topLeft: Radius.circular(24.0),
          topRight: Radius.circular(24.0),
        ),
        border: Border(top: BorderSide(color: _borderColor)),
      ),
      child: Column(
        mainAxisSize: MainAxisSize.min,
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          _buildSearchField(),
          const Text(
            'Dirección detectada',
            style: TextStyle(
              color: _textSecondary,
              fontSize: 13,
              fontWeight: FontWeight.bold,
            ),
          ),
          const SizedBox(height: 12),
          _buildAddressContent(),
          const SizedBox(height: 20),
          _buildActionButtons(isWide: false),
        ],
      ),
    );
  }

  Widget _buildAddressContent() {
    if (_isResolvingAddress) {
      return const Padding(
        padding: EdgeInsets.symmetric(vertical: 8.0),
        child: Row(
          children: [
            SizedBox(
              width: 16,
              height: 16,
              child: CircularProgressIndicator(
                strokeWidth: 2,
                color: _accentColor,
              ),
            ),
            SizedBox(width: 12),
            Text(
              'Buscando dirección...',
              style: TextStyle(color: _textSecondary, fontSize: 14),
            ),
          ],
        ),
      );
    }

    if (_locationResolutionError != null) {
      return Text(
        _locationResolutionError!,
        style: const TextStyle(
          color: Colors.redAccent,
          fontSize: 14,
          fontWeight: FontWeight.w500,
        ),
      );
    }

    if (_tempAddress.isEmpty) {
      return const Text(
        'Mueve el pin para seleccionar otra dirección.',
        style: TextStyle(
          color: _textSecondary,
          fontSize: 14,
          fontStyle: FontStyle.italic,
        ),
      );
    }

    return Column(
      crossAxisAlignment: CrossAxisAlignment.start,
      children: [
        Text(
          _tempAddress,
          style: const TextStyle(
            color: _textPrimary,
            fontSize: 15,
            fontWeight: FontWeight.w600,
            height: 1.4,
          ),
        ),
        const SizedBox(height: 8),
        // Text(
        //   'Lat: ${_tempLat.toStringAsFixed(6)} | Lng: ${_tempLng.toStringAsFixed(6)}',
        //   style: const TextStyle(
        //     color: _textSecondary,
        //     fontSize: 12,
        //     fontFamily: 'monospace',
        //   ),
        // ),
      ],
    );
  }

  Widget _buildActionButtons({required bool isWide}) {
    final bool enableConfirm =
        !_isResolvingAddress &&
        _tempAddress.isNotEmpty &&
        _locationResolutionError == null;

    final confirmButton = SizedBox(
      width: double.infinity,
      height: 50,
      child: ElevatedButton(
        onPressed: enableConfirm ? _confirmSelection : null,
        style: ElevatedButton.styleFrom(
          backgroundColor: _accentColor,
          disabledBackgroundColor: _accentColor.withAlpha(80),
          foregroundColor: Colors.white,
          shape: RoundedRectangleBorder(
            borderRadius: BorderRadius.circular(12),
          ),
          elevation: 0,
        ),
        child: const Text(
          'Usar esta dirección',
          style: TextStyle(fontSize: 15, fontWeight: FontWeight.bold),
        ),
      ),
    );

    if (isWide) {
      return confirmButton;
    } else {
      return confirmButton;
    }
  }

  Widget _buildSearchField({bool searchMode = false}) {
    return Container(
      margin: const EdgeInsets.only(bottom: 16.0),
      decoration: BoxDecoration(
        color: _cardColor,
        borderRadius: BorderRadius.circular(12),
        border: Border.all(color: _borderColor),
      ),
      child:
          searchMode
              ? TextField(
                controller: _searchController,
                focusNode: _searchFocusNode,
                autofocus: true,
                style: const TextStyle(color: _textPrimary, fontSize: 14),
                decoration: InputDecoration(
                  hintText: 'Buscar dirección (ej: Jirón Tacna 463, Surco)',
                  hintStyle: const TextStyle(
                    color: _textSecondary,
                    fontSize: 13,
                  ),
                  contentPadding: const EdgeInsets.symmetric(
                    horizontal: 16,
                    vertical: 14,
                  ),
                  border: InputBorder.none,
                  suffixIcon:
                      _isSearchingAddress
                          ? const Padding(
                            padding: EdgeInsets.all(12.0),
                            child: SizedBox(
                              width: 16,
                              height: 16,
                              child: CircularProgressIndicator(
                                strokeWidth: 2,
                                color: _accentColor,
                              ),
                            ),
                          )
                          : IconButton(
                            icon: const Icon(
                              Icons.search_rounded,
                              color: _accentColor,
                              size: 20,
                            ),
                            onPressed: _performAddressSearch,
                          ),
                ),
                textInputAction: TextInputAction.search,
                onTapOutside: (_) => _searchFocusNode.unfocus(),
                onSubmitted: (_) => _performAddressSearch(),
              )
              : InkWell(
                borderRadius: BorderRadius.circular(12),
                onTap: _enterSearchMode,
                child: Padding(
                  padding: const EdgeInsets.symmetric(
                    horizontal: 16,
                    vertical: 14,
                  ),
                  child: Row(
                    children: [
                      Expanded(
                        child: Text(
                          _searchController.text.trim().isEmpty
                              ? 'Buscar dirección (ej: Jirón Tacna 463, Surco)'
                              : _searchController.text.trim(),
                          style: TextStyle(
                            color:
                                _searchController.text.trim().isEmpty
                                    ? _textSecondary
                                    : _textPrimary,
                            fontSize: 13,
                          ),
                          maxLines: 1,
                          overflow: TextOverflow.ellipsis,
                        ),
                      ),
                      const SizedBox(width: 12),
                      const Icon(
                        Icons.search_rounded,
                        color: _accentColor,
                        size: 20,
                      ),
                    ],
                  ),
                ),
              ),
    );
  }

  Future<void> _performAddressSearch() async {
    final query = _searchController.text.trim();
    if (query.isEmpty) return;

    _searchFocusNode.unfocus();

    setState(() {
      _isSearchingAddress = true;
      _gpsStatusMessage = null;
    });

    try {
      final secureStorage = ref.read(secureStorageProvider);
      final token = await secureStorage.getAccessToken();

      final client = ReverseGeocodingApiClient();
      final result = await client.searchAddress(
        address: query,
        accessToken: token ?? '',
      );

      setState(() {
        _isSearchingAddress = false;
        _locationResolutionError = null;
        _tempLat = result.latitude;
        _tempLng = result.longitude;
        _tempAddress = result.displayName;
      });

      _lastResolvedLat = result.latitude;
      _lastResolvedLng = result.longitude;
      _skipNextCameraIdleFetch = true;

      _exitSearchMode();

      await _mapController?.animateCamera(
        CameraUpdate.newCameraPosition(
          CameraPosition(
            target: LatLng(result.latitude, result.longitude),
            zoom: 15.0,
          ),
        ),
      );
    } catch (e) {
      setState(() {
        _isSearchingAddress = false;
        _locationResolutionError = e.toString().replaceAll('Exception: ', '');
      });
    }
  }
}
