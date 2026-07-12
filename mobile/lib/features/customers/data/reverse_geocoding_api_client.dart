// features/customers/data/reverse_geocoding_api_client.dart
import 'dart:convert';
import 'package:http/http.dart' as http;
import '../../../core/config/app_config.dart';

class ReverseGeocodingApiClient {
  final String _baseUrl;

  ReverseGeocodingApiClient({String? baseUrl}) : _baseUrl = baseUrl ?? AppConfig.apiUrl;

  Future<String> getAddressPreview({
    required double latitude,
    required double longitude,
    required String accessToken,
  }) async {
    final uri = Uri.parse('$_baseUrl/api/v1/tenant/customers/address-preview')
        .replace(queryParameters: {
      'latitude': latitude.toString(),
      'longitude': longitude.toString(),
    });

    final response = await http.get(
      uri,
      headers: {
        'Authorization': 'Bearer $accessToken',
        'Content-Type': 'application/json',
      },
    ).timeout(const Duration(seconds: 10));

    if (response.statusCode == 200) {
      final data = jsonDecode(response.body);
      return data['address'] ?? '';
    } else {
      throw Exception('Error al resolver la dirección: ${response.statusCode}');
    }
  }

  Future<GeocodingSearchResult> searchAddress({
    required String address,
    required String accessToken,
  }) async {
    final uri = Uri.parse('$_baseUrl/api/v1/geocoding/search').replace(queryParameters: {
      'address': address,
    });

    final response = await http.get(
      uri,
      headers: {
        'Authorization': 'Bearer $accessToken',
        'Content-Type': 'application/json',
      },
    ).timeout(const Duration(seconds: 10));

    if (response.statusCode == 200) {
      final data = jsonDecode(response.body);
      return GeocodingSearchResult.fromJson(data);
    } else {
      final errorData = jsonDecode(response.body);
      final message = errorData['message'] ?? 'No se pudo encontrar la dirección';
      throw Exception(message);
    }
  }
}

class GeocodingSearchResult {
  final double latitude;
  final double longitude;
  final String displayName;

  GeocodingSearchResult({
    required this.latitude,
    required this.longitude,
    required this.displayName,
  });

  factory GeocodingSearchResult.fromJson(Map<String, dynamic> json) {
    return GeocodingSearchResult(
      latitude: (json['latitude'] as num?)?.toDouble() ?? 0.0,
      longitude: (json['longitude'] as num?)?.toDouble() ?? 0.0,
      displayName: json['displayName'] as String? ?? '',
    );
  }
}
