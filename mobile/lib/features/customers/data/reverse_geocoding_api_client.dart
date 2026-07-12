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
}
